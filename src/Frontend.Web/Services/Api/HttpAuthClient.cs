using System.Net.Http.Json;
using Frontend.Web.Models;
using Frontend.Web.Services;

namespace Frontend.Web.Services.Api;

public sealed class HttpAuthClient : IAuthClient
{
    private readonly HttpClient _http;
    private readonly AuthStateService _authState;

    public HttpAuthClient(HttpClient http, AuthStateService authState)
    {
        _http = http;
        _authState = authState;
    }

    public Task<LoginExperienceData> GetLoginExperienceAsync(CancellationToken cancellationToken = default)
    {
        var data = new LoginExperienceData(
            [
                new("Easy schedule management", "Create and manage employee schedules with just a few clicks.", "calendar"),
                new("Team coordination", "Swap shifts and manage availability in one place.", "users"),
                new("Real-time overview", "Track work hours and leave days automatically.", "clock")
            ],
            [
                new("500+", "Active users"),
                new("98%", "Satisfaction rate"),
                new("50%", "Time saved")
            ],
            [
                new("en", "English", "EN"),
                new("et", "Eesti keel", "ET"),
                new("fi", "Suomi", "FI"),
                new("de", "Deutsch", "DE")
            ],
            DemoEmail: string.Empty,
            DemoPassword: string.Empty);

        return Task.FromResult(data);
    }

    public async Task<ProfileData> GetProfileAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _http.GetFromJsonAsync<ApiProfileResult>("api/auth/profile", cancellationToken);
            if (result is not null)
            {
                return new ProfileData(
                    FullName: result.FullName ?? _authState.FullName ?? string.Empty,
                    Position: string.Empty,
                    EmployeeId: string.Empty,
                    PersonalCode: string.Empty,
                    Email: result.Email ?? string.Empty,
                    Phone: result.Phone ?? string.Empty,
                    Address: result.Address ?? string.Empty,
                    BirthDate: string.Empty,
                    Gender: string.Empty,
                    IsStudent: false,
                    HomeCafe: _authState.EstablishmentName ?? string.Empty,
                    HomeCafeAddress: string.Empty,
                    Groups: string.Empty,
                    StartDate: string.Empty,
                    ContractEnd: string.Empty,
                    ContractType: string.Empty,
                    WorkLoad: string.Empty,
                    IsActive: true,
                    OvertimeCompensation: false,
                    HourlyRate: string.Empty,
                    BankAccount: result.BankAccount ?? string.Empty,
                    BankAccountOwner: result.BankAccountOwner ?? string.Empty,
                    Language: result.Language ?? "en",
                    ProfilePictureUrl: result.ProfilePictureUrl);
            }
        }
        catch { /* fall through to empty */ }

        return new ProfileData(
            FullName: _authState.FullName ?? string.Empty,
            Position: string.Empty, EmployeeId: string.Empty, PersonalCode: string.Empty,
            Email: string.Empty, Phone: string.Empty, Address: string.Empty,
            BirthDate: string.Empty, Gender: string.Empty, IsStudent: false,
            HomeCafe: _authState.EstablishmentName ?? string.Empty,
            HomeCafeAddress: string.Empty, Groups: string.Empty,
            StartDate: string.Empty, ContractEnd: string.Empty, ContractType: string.Empty,
            WorkLoad: string.Empty, IsActive: true, OvertimeCompensation: false,
            HourlyRate: string.Empty, BankAccount: string.Empty);
    }

    public async Task<ProfileUpdateResult> UpdateProfileAsync(UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _http.PutAsJsonAsync("api/auth/profile", new
            {
                phone = request.Phone,
                address = request.Address,
                bankAccount = request.BankAccount,
                bankAccountOwner = request.BankAccountOwner,
                language = request.Language,
                profilePictureDataUrl = request.ProfilePictureDataUrl
            }, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiSimpleResult>(cancellationToken: cancellationToken);
            return new ProfileUpdateResult(response.IsSuccessStatusCode, result?.Message ?? string.Empty);
        }
        catch (Exception ex)
        {
            return new ProfileUpdateResult(false, ex.Message);
        }
    }

    public async Task<ProfileUpdateResult> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _http.PostAsJsonAsync("api/auth/password/change", new
            {
                currentPassword = request.CurrentPassword,
                newPassword = request.NewPassword,
                confirmPassword = request.ConfirmPassword
            }, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<ApiSimpleResult>(cancellationToken: cancellationToken);
            return new ProfileUpdateResult(response.IsSuccessStatusCode, result?.Message ?? string.Empty);
        }
        catch (Exception ex)
        {
            return new ProfileUpdateResult(false, ex.Message);
        }
    }

    public async Task<WebAuthResult> LoginAsync(string email, string password, bool rememberMe = false, string? deviceToken = null, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login-local",
            new { email, password, rememberMe, deviceToken }, cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<ApiAuthResponse>(cancellationToken: cancellationToken);

        if (response.IsSuccessStatusCode && result?.Tokens != null)
        {
            _authState.SetTokens(result.Tokens.AccessToken, result.Tokens.RefreshToken, result.Tokens.User.FullName);
            return new WebAuthResult(true, false, string.Empty, DeviceToken: result.DeviceToken);
        }

        if (result?.RequiresEmailConfirmation == true)
            return new WebAuthResult(true, true, result.Message, result.AppUserId);

        return new WebAuthResult(false, false, result?.Message ?? "Login failed.");
    }

    public async Task<WebAuthResult> RegisterAsync(string email, string password, string firstName, string lastName, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register-local",
            new { email, password, firstName, lastName }, cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<ApiAuthResponse>(cancellationToken: cancellationToken);

        if (response.IsSuccessStatusCode)
            return new WebAuthResult(true, result?.RequiresEmailConfirmation ?? false, result?.Message ?? string.Empty, result?.AppUserId);

        return new WebAuthResult(false, false, result?.Message ?? "Registration failed.");
    }

    public async Task<WebAuthResult> VerifyEmailAsync(string appUserId, string code, int purpose, bool rememberMe = false, CancellationToken cancellationToken = default)
    {
        var response = await _http.PostAsJsonAsync("api/auth/email/verify-code",
            new { appUserId, code, purpose, rememberMe }, cancellationToken);
        var result = await response.Content.ReadFromJsonAsync<ApiAuthResponse>(cancellationToken: cancellationToken);

        if (response.IsSuccessStatusCode && result?.Tokens != null)
        {
            _authState.SetTokens(result.Tokens.AccessToken, result.Tokens.RefreshToken, result.Tokens.User.FullName);
            return new WebAuthResult(true, false, string.Empty, DeviceToken: result.DeviceToken);
        }

        return new WebAuthResult(false, false, result?.Message ?? "Verification failed.");
    }

    public async Task LogoutAsync(CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrEmpty(_authState.RefreshToken))
        {
            await _http.PostAsJsonAsync("api/auth/logout",
                new { refreshToken = _authState.RefreshToken }, cancellationToken);
        }
        _authState.Clear();
    }

    // ── Internal API shapes ───────────────────────────────────────────────

    private sealed class ApiProfileResult
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? Language { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? BankAccount { get; set; }
        public string? BankAccountOwner { get; set; }
    }

    private sealed class ApiSimpleResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }
}

