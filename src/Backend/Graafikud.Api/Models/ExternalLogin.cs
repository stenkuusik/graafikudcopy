using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class ExternalLogin
    {
        public int Id { get; set; }
        public string AppUserId { get; set; } = string.Empty;
        public AppUser? AppUser { get; set; }
        public ExternalLoginProvider Provider { get; set; }
        public string ProviderUserId { get; set; } = string.Empty;
        public string ProviderEmail { get; set; } = string.Empty;
        public bool ProviderEmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? GoogleRefreshToken { get; set; }
        public DateTime? CalendarConnectedAt { get; set; }
    }
}
