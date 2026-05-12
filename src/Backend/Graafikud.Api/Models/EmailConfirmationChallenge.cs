using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class EmailConfirmationChallenge
    {
        public int Id { get; set; }
        public string AppUserId { get; set; } = string.Empty;
        public AppUser? AppUser { get; set; }
        public string Email { get; set; } = string.Empty;
        public EmailConfirmationPurpose Purpose { get; set; }
        public string CodeHash { get; set; } = string.Empty;
        public DateTime ExpireDate { get; set; }
        public DateTime? UsedAt { get; set; }
        public int AttemptCount { get; set; }
        public int MaxAttempts { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
