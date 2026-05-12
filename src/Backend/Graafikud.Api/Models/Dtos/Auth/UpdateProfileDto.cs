using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Auth
{
    public class UpdateProfileDto
    {
        [Phone]
        [MaxLength(30)]
        public string? Phone { get; set; }

        [MaxLength(255)]
        public string? Address { get; set; }

        [MaxLength(34)] // IBAN max length
        public string? BankAccount { get; set; }

        [MaxLength(150)]
        public string? BankAccountOwner { get; set; }

        [MaxLength(10)]
        public string? Language { get; set; }

        // Base64-encoded image data URL (e.g. "data:image/png;base64,...")
        public string? ProfilePictureDataUrl { get; set; }
    }
}
