using System.ComponentModel.DataAnnotations;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.Auth
{
    public class VerifyEmailChallengeDto
    {
        [Required]
        public string AppUserId { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;

        [Required]
        public EmailConfirmationPurpose Purpose { get; set; }

        public bool RememberMe { get; set; }
    }
}
