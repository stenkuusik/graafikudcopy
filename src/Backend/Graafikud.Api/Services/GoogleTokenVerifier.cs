using Google.Apis.Auth;
using Graafikud.Api.Interfaces;

namespace Graafikud.Api.Services
{
    public class GoogleTokenVerifier : IGoogleTokenVerifier
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<GoogleTokenVerifier> _logger;

        public GoogleTokenVerifier(IConfiguration configuration, ILogger<GoogleTokenVerifier> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<GoogleTokenPayload?> VerifyAsync(string idToken, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(idToken))
            {
                return null;
            }

            var audience = _configuration["Authentication:Google:ClientId"];
            if (string.IsNullOrWhiteSpace(audience))
            {
                return null;
            }

            try
            {
                var payload = await GoogleJsonWebSignature.ValidateAsync(
                    idToken,
                    new GoogleJsonWebSignature.ValidationSettings
                    {
                        Audience = [audience]
                    });

                if (string.IsNullOrWhiteSpace(payload.Subject) || string.IsNullOrWhiteSpace(payload.Email))
                {
                    return null;
                }

                return new GoogleTokenPayload(
                    payload.Subject,
                    payload.Email,
                    payload.EmailVerified);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Google token validation failed");
                return null;
            }
        }
    }
}
