using Microsoft.AspNetCore.Identity;

namespace Graafikud.Api.Models
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool HasPassword { get; set; }
        public DateTime? EmailConfirmedAt { get; set; }
        public Enums.AppUserStatus Status { get; set; } = Enums.AppUserStatus.PendingVerification;
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public string? Address { get; set; }
        public string Language { get; set; } = "en";
        public string? ProfilePictureUrl { get; set; }

        // One user can be an employee at multiple establishments.
        public List<Employee> EmployeeProfiles { get; set; } = [];
        public List<ExternalLogin> ExternalLogins { get; set; } = [];
        public List<EmailConfirmationChallenge> EmailConfirmationChallenges { get; set; } = [];

        public string FullName => $"{FirstName} {LastName}";
    }
}
