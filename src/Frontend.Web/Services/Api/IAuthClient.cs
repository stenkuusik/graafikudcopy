using Frontend.Web.Models;

namespace Frontend.Web.Services.Api;

public interface IAuthClient
{
    Task<LoginExperienceData> GetLoginExperienceAsync(CancellationToken cancellationToken = default);
    Task<ProfileData> GetProfileAsync(CancellationToken cancellationToken = default);
    Task<ProfileUpdateResult> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default);
    Task<ProfileUpdateResult> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken = default);

    Task<WebAuthResult> LoginAsync(string email, string password, bool rememberMe = false, string? deviceToken = null, CancellationToken cancellationToken = default);
    Task<WebAuthResult> RegisterAsync(string email, string password, string firstName, string lastName, CancellationToken cancellationToken = default);
    Task<WebAuthResult> VerifyEmailAsync(string appUserId, string code, int purpose, bool rememberMe = false, CancellationToken cancellationToken = default);
    Task LogoutAsync(CancellationToken cancellationToken = default);
}
