using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Auth
{
    public class GoogleAuthenticateDto
    {
        [Required]
        public string IdToken { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
