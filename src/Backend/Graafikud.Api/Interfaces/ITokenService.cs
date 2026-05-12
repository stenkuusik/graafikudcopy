using Graafikud.Api.Models;

namespace Graafikud.Api.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
        string CreateDeviceTrustToken(string userId);
        string? GetUserIdFromDeviceTrustToken(string token);
    }
}