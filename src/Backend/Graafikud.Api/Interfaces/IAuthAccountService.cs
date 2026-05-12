using Graafikud.Api.Models.Dtos.Auth;

namespace Graafikud.Api.Interfaces
{
    public interface IAuthAccountService
    {
        Task<AuthResult> RegisterLocalAsync(RegisterLocalDto request, CancellationToken cancellationToken = default);
        Task<AuthResult> LoginLocalAsync(LoginLocalDto request, string? userAgent, string? ipAddress, CancellationToken cancellationToken = default);
        Task<AuthResult> AuthenticateWithGoogleAsync(GoogleAuthenticateDto request, string? userAgent, string? ipAddress, CancellationToken cancellationToken = default);
        Task<AuthResult> VerifyEmailChallengeAsync(VerifyEmailChallengeDto request, string? userAgent, string? ipAddress, CancellationToken cancellationToken = default);
        Task<AuthResult> ForgotPasswordAsync(ForgotPasswordDto request, CancellationToken cancellationToken = default);
        Task<AuthResult> ResetPasswordAsync(ResetPasswordDto request, CancellationToken cancellationToken = default);
        Task<AuthResult> RefreshAsync(string refreshToken, string? userAgent, string? ipAddress, CancellationToken cancellationToken = default);
        Task<AuthResult> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);
        Task<ProfileDataResult> GetProfileAsync(string userId, CancellationToken cancellationToken = default);
        Task<AuthResult> UpdateProfileAsync(string userId, UpdateProfileDto request, CancellationToken cancellationToken = default);
        Task<AuthResult> ChangePasswordAsync(string userId, ChangePasswordDto request, CancellationToken cancellationToken = default);
    }

    public sealed class ProfileDataResult
    {
        public bool Success { get; init; }
        public string Message { get; init; } = string.Empty;
        public string? FullName { get; init; }
        public string? Email { get; init; }
        public string? Phone { get; init; }
        public string? Address { get; init; }
        public string? Language { get; init; }
        public string? ProfilePictureUrl { get; init; }
        public string? BankAccount { get; init; }
        public string? BankAccountOwner { get; init; }
    }

    public sealed class AuthResult
    {
        public bool Success { get; init; }
        public bool RequiresEmailConfirmation { get; init; }
        public string Message { get; init; } = string.Empty;
        public string? AppUserId { get; init; }
        public string? Email { get; init; }
        public int? RemainingAttempts { get; init; }
        public AuthTokens? Tokens { get; init; }
        public string? DeviceToken { get; init; }
    }

    public sealed class AuthTokens
    {
        public string AccessToken { get; init; } = string.Empty;
        public string RefreshToken { get; init; } = string.Empty;
        public int ExpiresInMinutes { get; init; }
        public AuthUser User { get; init; } = new();
    }

    public sealed class AuthUser
    {
        public string Id { get; init; } = string.Empty;
        public string? Email { get; init; }
        public string FullName { get; init; } = string.Empty;
        public string Status { get; init; } = string.Empty;
    }
}
