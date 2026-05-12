using System.Text;
using System.Text.RegularExpressions;
using Microsoft.IdentityModel.Tokens;

namespace Graafikud.Api.Security
{
    public static class JwtSigningKeyResolver
    {
        private const int MinHs256Bytes = 32;
        private const int MinHs512Bytes = 64;

        public static byte[] ResolveKeyBytes(IConfiguration configuration)
        {
            var raw = configuration["Authentication:Jwt:SigningKey"]
                      ?? configuration["Authentication:Jwt:Key"]
                      ?? configuration["Jwt:Key"];

            if (string.IsNullOrWhiteSpace(raw))
            {
                throw new InvalidOperationException("JWT signing key is missing. Configure Authentication:Jwt:SigningKey.");
            }

            var trimmed = raw.Trim();
            byte[] keyBytes;

            if (LooksLikeBase64(trimmed) && TryDecodeBase64(trimmed, out var decoded))
            {
                keyBytes = decoded;
            }
            else
            {
                keyBytes = Encoding.UTF8.GetBytes(trimmed);
            }

            if (keyBytes.Length < MinHs256Bytes)
            {
                throw new InvalidOperationException("JWT signing key must be at least 32 bytes (256 bits).");
            }

            return keyBytes;
        }

        public static string ResolveSigningAlgorithm(byte[] keyBytes)
        {
            return keyBytes.Length >= MinHs512Bytes
                ? SecurityAlgorithms.HmacSha512Signature
                : SecurityAlgorithms.HmacSha256Signature;
        }

        private static bool LooksLikeBase64(string value)
        {
            return value.Length % 4 == 0
                   && (value.Contains('=') || value.Contains('+') || value.Contains('/'))
                   && Regex.IsMatch(value, "^[A-Za-z0-9+/]*={0,2}$");
        }

        private static bool TryDecodeBase64(string value, out byte[] bytes)
        {
            try
            {
                bytes = Convert.FromBase64String(value);
                return bytes.Length > 0;
            }
            catch (FormatException)
            {
                bytes = Array.Empty<byte>();
                return false;
            }
        }
    }
}
