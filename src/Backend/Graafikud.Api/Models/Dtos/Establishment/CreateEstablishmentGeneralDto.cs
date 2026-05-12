using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Establishment
{
    public class CreateEstablishmentGeneralDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty;
        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string ContactEmail { get; set; } = string.Empty;
        [Phone]
        [MaxLength(30)]
        public string? Phone { get; set; }
        public string TimeZone { get; set; } = "Europe/Tallinn";
        public string Currency { get; set; } = "EUR";
        [Range(1, 31)]
        public int PayDay { get; set; } = 10;
    }
}