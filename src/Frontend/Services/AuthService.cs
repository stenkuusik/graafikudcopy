using System.Net.Http.Json;
using graafikud.Auth;
using Microsoft.AspNetCore.Components.Authorization;
using graafikud.Models;

namespace graafikud.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authStateProvider;

        public AuthService(HttpClient httpClient, AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClient;
            _authStateProvider = authStateProvider;
        }

        public async Task<(bool Success, bool RequiresEmailConfirmation, string? AppUserId, string Message)> Login(
            string email, string password, bool rememberMe = false)
        {
            var result = await _httpClient.PostAsJsonAsync("api/auth/login-local", new { email, password, rememberMe });
            var response = await result.Content.ReadFromJsonAsync<AuthResponse>();

            if (result.IsSuccessStatusCode && response?.Tokens != null)
            {
                await SecureStorage.SetAsync("auth_token", response.Tokens.AccessToken);
                await SecureStorage.SetAsync("refresh_token", response.Tokens.RefreshToken);
                ((CustomAuthStateProvider)_authStateProvider).NotifyUserLoggedIn(response.Tokens.AccessToken);
                return (true, false, null, string.Empty);
            }

            if (response?.RequiresEmailConfirmation == true)
                return (true, true, response.AppUserId, response.Message);

            return (false, false, null, response?.Message ?? "Login failed.");
        }

        public async Task<(bool Success, bool RequiresEmailConfirmation, string? AppUserId, string Message)> Register(
            string email, string password, string firstName, string lastName)
        {
            var result = await _httpClient.PostAsJsonAsync("api/auth/register-local",
                new { email, password, firstName, lastName });
            var response = await result.Content.ReadFromJsonAsync<AuthResponse>();

            if (result.IsSuccessStatusCode)
                return (true, response?.RequiresEmailConfirmation ?? false, response?.AppUserId, response?.Message ?? string.Empty);

            return (false, false, null, response?.Message ?? "Registration failed.");
        }

        public async Task<(bool Success, string Message)> VerifyEmail(
            string appUserId, string code, int purpose, bool rememberMe = false)
        {
            var result = await _httpClient.PostAsJsonAsync("api/auth/email/verify-code",
                new { appUserId, code, purpose, rememberMe });
            var response = await result.Content.ReadFromJsonAsync<AuthResponse>();

            if (result.IsSuccessStatusCode && response?.Tokens != null)
            {
                await SecureStorage.SetAsync("auth_token", response.Tokens.AccessToken);
                await SecureStorage.SetAsync("refresh_token", response.Tokens.RefreshToken);
                ((CustomAuthStateProvider)_authStateProvider).NotifyUserLoggedIn(response.Tokens.AccessToken);
                return (true, string.Empty);
            }

            return (false, response?.Message ?? "Verification failed.");
        }

        public async Task Logout()
        {
            var refreshToken = await SecureStorage.GetAsync("refresh_token");
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await _httpClient.PostAsJsonAsync("api/auth/logout", new { refreshToken });
            }
            SecureStorage.Remove("auth_token");
            SecureStorage.Remove("refresh_token");
            ((CustomAuthStateProvider)_authStateProvider).NotifyUserLoggedOut();
        }
    }
}
