using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using Graafikud.Api.Models;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models.Enums;
using Graafikud.Api.Security;

namespace Graafikud.Api.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;
        private readonly string _signingAlgorithm;
        private readonly int _accessTokenMinutes;

        public TokenService(IConfiguration config)
        {
            _config = config;

            var keyBytes = JwtSigningKeyResolver.ResolveKeyBytes(_config);
            _key = new SymmetricSecurityKey(keyBytes);
            _signingAlgorithm = JwtSigningKeyResolver.ResolveSigningAlgorithm(keyBytes);
            _accessTokenMinutes = int.TryParse(_config["Authentication:Tokens:AccessTokenMinutes"], out var minutes)
                ? minutes
                : 30;
        }

        public string CreateDeviceTrustToken(string userId)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, userId),
                new("purpose", "device_trust"),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var creds = new SigningCredentials(_key, _signingAlgorithm);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(90),
                SigningCredentials = creds,
                Issuer = _config["Authentication:Jwt:Issuer"] ?? _config["Jwt:Issuer"],
                Audience = _config["Authentication:Jwt:Audience"] ?? _config["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }

        public string? GetUserIdFromDeviceTrustToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParams = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = _key,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParams, out _);
                var purpose = principal.FindFirstValue("purpose");
                if (purpose != "device_trust") return null;

                return principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
                    ?? principal.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            catch
            {
                return null;
            }
        }

        public string CreateToken(AppUser user)
        {
            var userStatus = Enum.GetName(typeof(AppUserStatus), user.Status) ?? AppUserStatus.PendingVerification.ToString();

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(ClaimTypes.NameIdentifier, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new(ClaimTypes.Email, user.Email ?? string.Empty),
                new(ClaimTypes.Name, user.FullName),
                new("status", userStatus),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var creds = new SigningCredentials(_key, _signingAlgorithm);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_accessTokenMinutes),
                SigningCredentials = creds,
                Issuer = _config["Authentication:Jwt:Issuer"] ?? _config["Jwt:Issuer"],
                Audience = _config["Authentication:Jwt:Audience"] ?? _config["Jwt:Audience"]
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
