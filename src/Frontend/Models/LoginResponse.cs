namespace graafikud.Models
{
    public class AuthResponse
    {
        public bool Success { get; set; }
        public bool RequiresEmailConfirmation { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? AppUserId { get; set; }
        public string? Email { get; set; }
        public int? RemainingAttempts { get; set; }
        public AuthTokensData? Tokens { get; set; }
    }

    public class AuthTokensData
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public int ExpiresInMinutes { get; set; }
    }

    // Keep old name as alias so nothing else breaks
    public class LoginResponse : AuthResponse { }
}
