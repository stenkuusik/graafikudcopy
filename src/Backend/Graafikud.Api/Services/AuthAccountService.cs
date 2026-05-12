using System.Security.Cryptography;
using System.Text;
using Graafikud.Api.Data;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.Auth;
using Graafikud.Api.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Services
{
    public class AuthAccountService : IAuthAccountService
    {
        private readonly GraafikudDbContext _dbContext;
        private readonly IGoogleTokenVerifier _googleTokenVerifier;
        private readonly IEmailSender _emailSender;
        private readonly IEmailTemplateRenderer _emailTemplateRenderer;
        private readonly ITokenService _tokenService;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthAccountService> _logger;
        private readonly IHostEnvironment _env;

        public AuthAccountService(
            GraafikudDbContext dbContext,
            IGoogleTokenVerifier googleTokenVerifier,
            IEmailSender emailSender,
            IEmailTemplateRenderer emailTemplateRenderer,
            ITokenService tokenService,
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IConfiguration configuration,
            ILogger<AuthAccountService> logger,
            IHostEnvironment env)
        {
            _dbContext = dbContext;
            _googleTokenVerifier = googleTokenVerifier;
            _emailSender = emailSender;
            _emailTemplateRenderer = emailTemplateRenderer;
            _tokenService = tokenService;
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
            _logger = logger;
            _env = env;
        }

        public async Task<AuthResult> RegisterLocalAsync(RegisterLocalDto request, CancellationToken cancellationToken = default)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser is not null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "An account with this email already exists."
                };
            }

            var now = DateTime.UtcNow;
            var user = new AppUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                HasPassword = true,
                EmailConfirmed = false,
                EmailConfirmedAt = null,
                Status = AppUserStatus.PendingVerification,
                CreatedAt = now,
                LastLoginAt = null
            };

            var createResult = await _userManager.CreateAsync(user, request.Password);
            if (!createResult.Succeeded)
            {
                var errorMessage = string.Join("; ", createResult.Errors.Select(e => e.Description));
                return new AuthResult
                {
                    Success = false,
                    Message = string.IsNullOrWhiteSpace(errorMessage) ? "Unable to create account." : errorMessage
                };
            }

            var challenge = await CreateChallengeAsync(
                user,
                user.Email ?? request.Email,
                EmailConfirmationPurpose.SignupEmailConfirm,
                cancellationToken);

            await SendChallengeCodeAsync(user.Email ?? request.Email, challenge.PlainCode, challenge.Challenge.Purpose, cancellationToken);

            return new AuthResult
            {
                Success = true,
                RequiresEmailConfirmation = true,
                Message = "Account created. Verification code sent.",
                AppUserId = user.Id,
                Email = user.Email
            };
        }

        public async Task<AuthResult> LoginLocalAsync(
            LoginLocalDto request,
            string? userAgent,
            string? ipAddress,
            CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            if (!user.HasPassword || string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "This account does not support password login."
                };
            }

            if (user.Status is AppUserStatus.Suspended or AppUserStatus.Disabled)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Account is not available."
                };
            }

            var passwordResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
            if (!passwordResult.Succeeded)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Invalid email or password."
                };
            }

            if (!user.EmailConfirmed || user.Status != AppUserStatus.Active)
            {
                var purpose = user.EmailConfirmed
                    ? EmailConfirmationPurpose.LoginVerification
                    : EmailConfirmationPurpose.SignupEmailConfirm;

                var challenge = await CreateChallengeAsync(
                    user,
                    user.Email ?? request.Email,
                    purpose,
                    cancellationToken);

                await SendChallengeCodeAsync(user.Email ?? request.Email, challenge.PlainCode, challenge.Challenge.Purpose, cancellationToken);

                return new AuthResult
                {
                    Success = true,
                    RequiresEmailConfirmation = true,
                    Message = "Verification code sent.",
                    AppUserId = user.Id,
                    Email = user.Email
                };
            }

            var inactivityDays = int.TryParse(_configuration["Authentication:EmailChallenge:InactivityThresholdDays"], out var days) ? days : 30;
            var isInactive = user.LastLoginAt is null || (DateTime.UtcNow - user.LastLoginAt.Value).TotalDays > inactivityDays;

            // Check trusted device token — if valid for this user, skip OTP
            if (!string.IsNullOrWhiteSpace(request.DeviceToken))
            {
                var trustedUserId = _tokenService.GetUserIdFromDeviceTrustToken(request.DeviceToken);
                if (trustedUserId == user.Id)
                {
                    user.LastLoginAt = DateTime.UtcNow;
                    await _dbContext.SaveChangesAsync(cancellationToken);
                    var trustedTokens = await IssueTokensAsync(user, userAgent, ipAddress, request.RememberMe, cancellationToken);
                    return new AuthResult
                    {
                        Success = true,
                        Message = "Authenticated successfully.",
                        Tokens = trustedTokens,
                        AppUserId = user.Id,
                        Email = user.Email,
                        DeviceToken = _tokenService.CreateDeviceTrustToken(user.Id)
                    };
                }
            }

            if (RequireLoginVerification() || isInactive)
            {
                var challenge = await CreateChallengeAsync(
                    user,
                    user.Email ?? request.Email,
                    EmailConfirmationPurpose.LoginVerification,
                    cancellationToken);

                await SendChallengeCodeAsync(user.Email ?? request.Email, challenge.PlainCode, challenge.Challenge.Purpose, cancellationToken);

                return new AuthResult
                {
                    Success = true,
                    RequiresEmailConfirmation = true,
                    Message = "Login verification code sent.",
                    AppUserId = user.Id,
                    Email = user.Email
                };
            }

            user.LastLoginAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);

            var tokens = await IssueTokensAsync(user, userAgent, ipAddress, request.RememberMe, cancellationToken);
            return new AuthResult
            {
                Success = true,
                Message = "Authenticated successfully.",
                Tokens = tokens,
                AppUserId = user.Id,
                Email = user.Email
            };
        }

        public async Task<AuthResult> AuthenticateWithGoogleAsync(
            GoogleAuthenticateDto request,
            string? userAgent,
            string? ipAddress,
            CancellationToken cancellationToken = default)
        {
            var payload = await _googleTokenVerifier.VerifyAsync(request.IdToken, cancellationToken);
            if (payload is null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Invalid Google token."
                };
            }

            var now = DateTime.UtcNow;

            var externalLogin = await _dbContext.ExternalLogins
                .Include(e => e.AppUser)
                .FirstOrDefaultAsync(
                    e => e.Provider == ExternalLoginProvider.Google && e.ProviderUserId == payload.Subject,
                    cancellationToken);

            if (externalLogin is null)
            {
                var appUser = new AppUser
                {
                    UserName = payload.Email,
                    Email = payload.Email,
                    EmailConfirmed = false,
                    EmailConfirmedAt = null,
                    HasPassword = false,
                    Status = AppUserStatus.PendingVerification,
                    CreatedAt = now,
                    LastLoginAt = null,
                    FirstName = string.Empty,
                    LastName = string.Empty
                };

                externalLogin = new ExternalLogin
                {
                    AppUser = appUser,
                    Provider = ExternalLoginProvider.Google,
                    ProviderUserId = payload.Subject, // Google stable "sub" claim.
                    ProviderEmail = payload.Email,
                    ProviderEmailVerified = payload.EmailVerified,
                    CreatedAt = now
                };

                _dbContext.ExternalLogins.Add(externalLogin);
                await _dbContext.SaveChangesAsync(cancellationToken);

                var challenge = await CreateChallengeAsync(
                    appUser,
                    appUser.Email ?? payload.Email,
                    EmailConfirmationPurpose.SignupEmailConfirm,
                    cancellationToken);

                await SendChallengeCodeAsync(
                    appUser.Email ?? payload.Email,
                    challenge.PlainCode,
                    challenge.Challenge.Purpose,
                    cancellationToken);

                return new AuthResult
                {
                    Success = true,
                    RequiresEmailConfirmation = true,
                    Message = "Email verification code sent.",
                    AppUserId = appUser.Id,
                    Email = appUser.Email
                };
            }

            var user = externalLogin.AppUser;
            if (user is null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "External login is not linked to a valid user."
                };
            }

            externalLogin.ProviderEmail = payload.Email;
            externalLogin.ProviderEmailVerified = payload.EmailVerified;

            if (user.Status is AppUserStatus.Suspended or AppUserStatus.Disabled)
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
                return new AuthResult
                {
                    Success = false,
                    Message = "Account is not available."
                };
            }

            if (!user.EmailConfirmed || user.Status != AppUserStatus.Active)
            {
                var purpose = user.EmailConfirmed
                    ? EmailConfirmationPurpose.LoginVerification
                    : EmailConfirmationPurpose.SignupEmailConfirm;

                var challenge = await CreateChallengeAsync(
                    user,
                    user.Email ?? payload.Email,
                    purpose,
                    cancellationToken);

                await SendChallengeCodeAsync(
                    user.Email ?? payload.Email,
                    challenge.PlainCode,
                    challenge.Challenge.Purpose,
                    cancellationToken);

                await _dbContext.SaveChangesAsync(cancellationToken);

                return new AuthResult
                {
                    Success = true,
                    RequiresEmailConfirmation = true,
                    Message = "Email verification code sent.",
                    AppUserId = user.Id,
                    Email = user.Email
                };
            }

            if (RequireLoginVerification())
            {
                var challenge = await CreateChallengeAsync(
                    user,
                    user.Email ?? payload.Email,
                    EmailConfirmationPurpose.LoginVerification,
                    cancellationToken);

                await SendChallengeCodeAsync(
                    user.Email ?? payload.Email,
                    challenge.PlainCode,
                    challenge.Challenge.Purpose,
                    cancellationToken);

                await _dbContext.SaveChangesAsync(cancellationToken);

                return new AuthResult
                {
                    Success = true,
                    RequiresEmailConfirmation = true,
                    Message = "Login verification code sent.",
                    AppUserId = user.Id,
                    Email = user.Email
                };
            }

            user.LastLoginAt = now;
            await _dbContext.SaveChangesAsync(cancellationToken);

            var tokens = await IssueTokensAsync(user, userAgent, ipAddress, request.RememberMe, cancellationToken);
            return new AuthResult
            {
                Success = true,
                RequiresEmailConfirmation = false,
                Message = "Authenticated successfully.",
                AppUserId = user.Id,
                Email = user.Email,
                Tokens = tokens
            };
        }

        public async Task<AuthResult> VerifyEmailChallengeAsync(
            VerifyEmailChallengeDto request,
            string? userAgent,
            string? ipAddress,
            CancellationToken cancellationToken = default)
        {
            var user = await _dbContext.AppUsers
                .FirstOrDefaultAsync(u => u.Id == request.AppUserId, cancellationToken);

            if (user is null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "User not found."
                };
            }

            var challenge = await _dbContext.EmailConfirmationChallenges
                .Where(c => c.AppUserId == request.AppUserId && c.Purpose == request.Purpose)
                .OrderByDescending(c => c.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (challenge is null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "No challenge found."
                };
            }

            if (challenge.UsedAt is not null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Challenge already used."
                };
            }

            if (challenge.ExpireDate <= DateTime.UtcNow)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Challenge expired."
                };
            }

            if (challenge.AttemptCount >= challenge.MaxAttempts)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Maximum verification attempts exceeded.",
                    RemainingAttempts = 0
                };
            }

            var providedHash = HashCode(request.Code);
            if (!FixedTimeEquals(challenge.CodeHash, providedHash))
            {
                challenge.AttemptCount += 1;
                await _dbContext.SaveChangesAsync(cancellationToken);

                return new AuthResult
                {
                    Success = false,
                    Message = "Invalid verification code.",
                    RemainingAttempts = Math.Max(0, challenge.MaxAttempts - challenge.AttemptCount)
                };
            }

            var now = DateTime.UtcNow;
            challenge.UsedAt = now;

            if (request.Purpose == EmailConfirmationPurpose.SignupEmailConfirm)
            {
                user.EmailConfirmed = true;
                user.EmailConfirmedAt = now;
                if (user.Status == AppUserStatus.PendingVerification)
                {
                    user.Status = AppUserStatus.Active;
                }
            }

            string? deviceToken = null;
            if (request.Purpose == EmailConfirmationPurpose.LoginVerification)
            {
                user.LastLoginAt = now;
                deviceToken = _tokenService.CreateDeviceTrustToken(user.Id);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            var tokens = await IssueTokensAsync(user, userAgent, ipAddress, request.RememberMe, cancellationToken);

            return new AuthResult
            {
                Success = true,
                RequiresEmailConfirmation = false,
                Message = "Email verified successfully.",
                AppUserId = user.Id,
                Email = user.Email,
                Tokens = tokens,
                DeviceToken = deviceToken
            };
        }

        public async Task<AuthResult> ForgotPasswordAsync(
            ForgotPasswordDto request,
            CancellationToken cancellationToken = default)
        {
            const string genericMessage = "If an account exists for this email, a password reset link has been sent.";

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null || string.IsNullOrWhiteSpace(user.Email))
            {
                return new AuthResult
                {
                    Success = true,
                    Message = genericMessage
                };
            }

            if (user.Status is AppUserStatus.Suspended or AppUserStatus.Disabled)
            {
                return new AuthResult
                {
                    Success = true,
                    Message = genericMessage
                };
            }

            var challenge = await CreateChallengeAsync(
                user,
                user.Email,
                EmailConfirmationPurpose.PasswordReset,
                cancellationToken,
                GenerateUrlSafeToken);

            await SendPasswordResetLinkAsync(user, challenge.PlainCode, cancellationToken);

            return new AuthResult
            {
                Success = true,
                Message = genericMessage
            };
        }

        public async Task<AuthResult> ResetPasswordAsync(
            ResetPasswordDto request,
            CancellationToken cancellationToken = default)
        {
            if (!string.Equals(request.NewPassword, request.ConfirmPassword, StringComparison.Ordinal))
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "New password and confirmation do not match."
                };
            }

            var user = await _dbContext.AppUsers.FirstOrDefaultAsync(u => u.Id == request.AppUserId, cancellationToken);
            if (user is null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Invalid password reset request."
                };
            }

            var challenge = await _dbContext.EmailConfirmationChallenges
                .Where(c => c.AppUserId == request.AppUserId && c.Purpose == EmailConfirmationPurpose.PasswordReset)
                .OrderByDescending(c => c.CreatedAt)
                .FirstOrDefaultAsync(cancellationToken);

            if (challenge is null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Password reset link is invalid."
                };
            }

            if (challenge.UsedAt is not null)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Password reset link has already been used."
                };
            }

            if (challenge.ExpireDate <= DateTime.UtcNow)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Password reset link has expired."
                };
            }

            if (challenge.AttemptCount >= challenge.MaxAttempts)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Maximum reset attempts exceeded.",
                    RemainingAttempts = 0
                };
            }

            var providedHash = HashCode(request.ResetToken);
            if (!FixedTimeEquals(challenge.CodeHash, providedHash))
            {
                challenge.AttemptCount += 1;
                await _dbContext.SaveChangesAsync(cancellationToken);

                return new AuthResult
                {
                    Success = false,
                    Message = "Password reset link is invalid.",
                    RemainingAttempts = Math.Max(0, challenge.MaxAttempts - challenge.AttemptCount)
                };
            }

            IdentityResult resetResult;
            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                var identityResetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                resetResult = await _userManager.ResetPasswordAsync(user, identityResetToken, request.NewPassword);
            }
            else
            {
                resetResult = await _userManager.AddPasswordAsync(user, request.NewPassword);
            }

            if (!resetResult.Succeeded)
            {
                var errorMessage = string.Join("; ", resetResult.Errors.Select(e => e.Description));
                return new AuthResult
                {
                    Success = false,
                    Message = string.IsNullOrWhiteSpace(errorMessage) ? "Unable to reset password." : errorMessage
                };
            }

            user.HasPassword = true;
            challenge.UsedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new AuthResult
            {
                Success = true,
                Message = "Password has been reset successfully."
            };
        }

        public async Task<AuthResult> RefreshAsync(
            string refreshToken,
            string? userAgent,
            string? ipAddress,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Missing refresh token."
                };
            }

            var tokenHash = HashToken(refreshToken);
            var storedToken = await _dbContext.RefreshTokens
                .Include(t => t.AppUser)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

            if (storedToken is null || storedToken.RevokedAt is not null || storedToken.ExpiresAt <= DateTime.UtcNow)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Invalid refresh token."
                };
            }

            var user = storedToken.AppUser;
            if (user is null || user.Status != AppUserStatus.Active || !user.EmailConfirmed)
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "User account is not active."
                };
            }

            storedToken.RevokedAt = DateTime.UtcNow;
            var replacement = CreateRefreshToken(user, userAgent, ipAddress, GetRefreshTokenLifetimeDays(storedToken));
            storedToken.ReplacedByTokenHash = replacement.TokenHash;
            _dbContext.RefreshTokens.Add(replacement);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new AuthResult
            {
                Success = true,
                Message = "Token refreshed.",
                Tokens = new AuthTokens
                {
                    AccessToken = _tokenService.CreateToken(user),
                    RefreshToken = replacement.RawToken,
                    ExpiresInMinutes = GetAccessTokenMinutes(),
                    User = ToAuthUser(user)
                }
            };
        }

        public async Task<AuthResult> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return new AuthResult
                {
                    Success = false,
                    Message = "Missing refresh token."
                };
            }

            var tokenHash = HashToken(refreshToken);
            var storedToken = await _dbContext.RefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, cancellationToken);

            if (storedToken is null)
            {
                return new AuthResult
                {
                    Success = true,
                    Message = "Already logged out."
                };
            }

            storedToken.RevokedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new AuthResult
            {
                Success = true,
                Message = "Logged out."
            };
        }

        private async Task<AuthTokens> IssueTokensAsync(
            AppUser user,
            string? userAgent,
            string? ipAddress,
            bool rememberMe,
            CancellationToken cancellationToken)
        {
            var refreshToken = CreateRefreshToken(user, userAgent, ipAddress, GetRefreshTokenDays(rememberMe));
            _dbContext.RefreshTokens.Add(refreshToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new AuthTokens
            {
                AccessToken = _tokenService.CreateToken(user),
                RefreshToken = refreshToken.RawToken,
                ExpiresInMinutes = GetAccessTokenMinutes(),
                User = ToAuthUser(user)
            };
        }

        private RefreshToken CreateRefreshToken(AppUser user, string? userAgent, string? ipAddress, int refreshTokenDays)
        {
            var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            return new RefreshToken
            {
                AppUserId = user.Id,
                TokenHash = HashToken(rawToken),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(refreshTokenDays),
                UserAgent = userAgent,
                IpAddress = ipAddress,
                ReplacedByTokenHash = null,
                RevokedAt = null,
                AppUser = null,
                RawToken = rawToken
            };
        }

        private async Task<(EmailConfirmationChallenge Challenge, string PlainCode)> CreateChallengeAsync(
            AppUser user,
            string email,
            EmailConfirmationPurpose purpose,
            CancellationToken cancellationToken,
            Func<string>? codeFactory = null)
        {
            var now = DateTime.UtcNow;

            var staleChallenges = await _dbContext.EmailConfirmationChallenges
                .Where(c => c.AppUserId == user.Id && c.Purpose == purpose && c.UsedAt == null)
                .ToListAsync(cancellationToken);

            foreach (var stale in staleChallenges)
            {
                stale.UsedAt = now;
            }

            var plainCode = codeFactory?.Invoke() ?? GenerateNumericCode();
            var challenge = new EmailConfirmationChallenge
            {
                AppUserId = user.Id,
                Email = email,
                Purpose = purpose,
                CodeHash = HashCode(plainCode),
                ExpireDate = now.AddMinutes(GetChallengeExpireMinutes()),
                UsedAt = null,
                AttemptCount = 0,
                MaxAttempts = GetChallengeMaxAttempts(),
                CreatedAt = now
            };

            _dbContext.EmailConfirmationChallenges.Add(challenge);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return (challenge, plainCode);
        }

        private async Task SendChallengeCodeAsync(
            string email,
            string code,
            EmailConfirmationPurpose purpose,
            CancellationToken cancellationToken)
        {
            var subject = purpose switch
            {
                EmailConfirmationPurpose.SignupEmailConfirm => "Verify your Graafikud account",
                EmailConfirmationPurpose.LoginVerification => "Your Graafikud login verification code",
                EmailConfirmationPurpose.ChangeEmail => "Confirm your new email address",
                EmailConfirmationPurpose.PasswordReset => "Your Graafikud password reset code",
                _ => "Your Graafikud verification code"
            };

            var subtitle = purpose switch
            {
                EmailConfirmationPurpose.SignupEmailConfirm => "Use this code to finish creating your account.",
                EmailConfirmationPurpose.LoginVerification => "Use this code to continue signing in.",
                EmailConfirmationPurpose.ChangeEmail => "Use this code to confirm your email change.",
                EmailConfirmationPurpose.PasswordReset => "Use this code to continue resetting your password.",
                _ => "Use this code to verify your request."
            };

            var fallbackBody = $"Your verification code is: {code}. It expires in {GetChallengeExpireMinutes()} minutes.";
            var template = RenderTemplateSafely(
                "verification-code",
                new Dictionary<string, string>
                {
                    ["APP_NAME"] = GetAppName(),
                    ["SUBTITLE"] = subtitle,
                    ["CODE"] = code,
                    ["EXPIRE_MINUTES"] = GetChallengeExpireMinutes().ToString()
                },
                fallbackBody);

            if (_env.IsDevelopment())
                _logger.LogWarning("DEV — OTP code for {Email}: {Code}", email, code);

            await _emailSender.SendAsync(email, subject, template.Body, template.IsHtml, cancellationToken);
        }

        private async Task SendPasswordResetLinkAsync(AppUser user, string resetToken, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                return;
            }

            var resetPageUrl = _configuration["Authentication:Client:PasswordResetUrl"]
                               ?? "http://localhost:5180/google-token-test.html";

            var separator = resetPageUrl.Contains('?') ? '&' : '?';
            var resetLink = $"{resetPageUrl}{separator}mode=reset&appUserId={Uri.EscapeDataString(user.Id)}&resetToken={Uri.EscapeDataString(resetToken)}";

            var subject = "Reset your Graafikud password";
            var fallbackBody = $"Open this link to reset your password: {resetLink}\nThis link expires in {GetChallengeExpireMinutes()} minutes.";
            var template = RenderTemplateSafely(
                "password-reset-link",
                new Dictionary<string, string>
                {
                    ["APP_NAME"] = GetAppName(),
                    ["SUBTITLE"] = "A request was made to reset your password. Use the button below to choose a new one.",
                    ["RESET_LINK"] = resetLink,
                    ["EXPIRE_MINUTES"] = GetChallengeExpireMinutes().ToString()
                },
                fallbackBody);

            await _emailSender.SendAsync(user.Email, subject, template.Body, template.IsHtml, cancellationToken);
        }

        private (string Body, bool IsHtml) RenderTemplateSafely(
            string templateName,
            IReadOnlyDictionary<string, string> placeholders,
            string fallbackBody)
        {
            try
            {
                var html = _emailTemplateRenderer.Render(templateName, placeholders);
                return (html, true);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to render email template '{TemplateName}'. Falling back to plain text.", templateName);
                return (fallbackBody, false);
            }
        }

        private string GetAppName()
        {
            var configuredName = _configuration["Authentication:Email:FromName"];
            return string.IsNullOrWhiteSpace(configuredName) ? "Graafikud" : configuredName;
        }

        private AuthUser ToAuthUser(AppUser user)
        {
            return new AuthUser
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                Status = user.Status.ToString()
            };
        }

        private int GetAccessTokenMinutes()
        {
            return int.TryParse(_configuration["Authentication:Tokens:AccessTokenMinutes"], out var minutes)
                ? minutes
                : 30;
        }

        private int GetRefreshTokenDays(bool rememberMe)
        {
            if (rememberMe)
            {
                return GetRememberMeRefreshTokenDays();
            }

            return int.TryParse(_configuration["Authentication:Tokens:RefreshTokenDays"], out var days)
                ? days
                : 14;
        }

        private int GetRememberMeRefreshTokenDays()
        {
            return int.TryParse(_configuration["Authentication:Tokens:RememberMeRefreshTokenDays"], out var days)
                ? days
                : 30;
        }

        private static int GetRefreshTokenLifetimeDays(RefreshToken refreshToken)
        {
            var durationDays = (refreshToken.ExpiresAt - refreshToken.CreatedAt).TotalDays;
            return Math.Max(1, (int)Math.Ceiling(durationDays));
        }

        private int GetChallengeExpireMinutes()
        {
            return int.TryParse(_configuration["Authentication:EmailChallenge:ExpireMinutes"], out var minutes)
                ? minutes
                : 15;
        }

        private int GetChallengeMaxAttempts()
        {
            return int.TryParse(_configuration["Authentication:EmailChallenge:MaxAttempts"], out var attempts)
                ? attempts
                : 5;
        }

        private string HashCode(string code)
        {
            var pepper = _configuration["Authentication:EmailChallenge:CodePepper"] ?? string.Empty;
            return HashToken($"{code}:{pepper}");
        }

        private static string HashToken(string token)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(token));
            return Convert.ToBase64String(bytes);
        }

        private static bool FixedTimeEquals(string firstBase64, string secondBase64)
        {
            var first = Convert.FromBase64String(firstBase64);
            var second = Convert.FromBase64String(secondBase64);
            return CryptographicOperations.FixedTimeEquals(first, second);
        }

        private static string GenerateNumericCode()
        {
            var value = RandomNumberGenerator.GetInt32(0, 1_000_000);
            return value.ToString("D6");
        }

        private static string GenerateUrlSafeToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(48))
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        private bool RequireLoginVerification()
        {
            return bool.TryParse(_configuration["Authentication:EmailChallenge:RequireLoginVerification"], out var enabled)
                ? enabled
                : true;
        }

        public async Task<ProfileDataResult> GetProfileAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return new ProfileDataResult { Success = false, Message = "User not found." };
            }

            var employee = await _dbContext.Employees
                .FirstOrDefaultAsync(e => e.AppUserId == userId && e.DeletedAt == null, cancellationToken);

            return new ProfileDataResult
            {
                Success = true,
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.PhoneNumber,
                Address = user.Address,
                Language = user.Language,
                ProfilePictureUrl = user.ProfilePictureUrl,
                BankAccount = employee?.Iban,
                BankAccountOwner = string.IsNullOrWhiteSpace(employee?.IbanOwner)
                    ? user.FullName
                    : employee.IbanOwner,
            };
        }

        public async Task<AuthResult> UpdateProfileAsync(string userId, UpdateProfileDto request, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return new AuthResult { Success = false, Message = "User not found." };
            }

            if (request.Phone is not null)
                user.PhoneNumber = request.Phone;

            if (request.Address is not null)
                user.Address = request.Address;

            if (request.Language is not null)
                user.Language = request.Language;

            if (request.ProfilePictureDataUrl is not null)
            {
                // Validate it is a data URL to prevent arbitrary data being stored
                if (!request.ProfilePictureDataUrl.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase))
                {
                    return new AuthResult { Success = false, Message = "Invalid profile picture format." };
                }
                user.ProfilePictureUrl = request.ProfilePictureDataUrl;
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                var errors = string.Join("; ", updateResult.Errors.Select(e => e.Description));
                return new AuthResult { Success = false, Message = errors };
            }

            if (request.BankAccount is not null || request.BankAccountOwner is not null)
            {
                var employee = await _dbContext.Employees
                    .FirstOrDefaultAsync(e => e.AppUserId == userId && e.DeletedAt == null, cancellationToken);

                if (employee is not null)
                {
                    if (request.BankAccount is not null)
                        employee.Iban = request.BankAccount;

                    if (request.BankAccountOwner is not null)
                        employee.IbanOwner = request.BankAccountOwner;

                    await _dbContext.SaveChangesAsync(cancellationToken);
                }
            }

            return new AuthResult { Success = true, Message = "Profile updated successfully." };
        }

        public async Task<AuthResult> ChangePasswordAsync(string userId, ChangePasswordDto request, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return new AuthResult { Success = false, Message = "User not found." };
            }

            if (!user.HasPassword)
            {
                return new AuthResult { Success = false, Message = "This account uses social login and does not have a password." };
            }

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                // ChangePasswordAsync returns "Incorrect password." when current is wrong
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                return new AuthResult { Success = false, Message = errors };
            }

            return new AuthResult { Success = true, Message = "Password changed successfully." };
        }
    }
}
