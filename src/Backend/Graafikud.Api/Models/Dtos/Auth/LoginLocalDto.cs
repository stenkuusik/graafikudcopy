using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Auth
{
    public class LoginLocalDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }

        public string? DeviceToken { get; set; }
    }
}
