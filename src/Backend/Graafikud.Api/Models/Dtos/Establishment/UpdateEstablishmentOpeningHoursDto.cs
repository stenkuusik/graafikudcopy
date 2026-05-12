using System.ComponentModel.DataAnnotations;
using Graafikud.Api.Models.Dtos.OperatingHours;

namespace Graafikud.Api.Models.Dtos.Establishment
{
    public class UpdateEstablishmentOpeningHoursDto
    {
        [Required]
        [MinLength(7, ErrorMessage = "Exactly 7 days of operating hours must be provided.")]
        [MaxLength(7, ErrorMessage = "Exactly 7 days of operating hours must be provided.")]
        public List<DailyOperatingHoursDto> Hours { get; set; } = [];
    }
}