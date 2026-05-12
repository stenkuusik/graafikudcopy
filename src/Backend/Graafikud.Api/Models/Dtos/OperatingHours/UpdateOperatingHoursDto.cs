using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.OperatingHours
{
    public class UpdateOperatingHoursDto
    {
        [Required]
        [EnumDataType(typeof(DayOfWeek), ErrorMessage = "Invalid day of the week.")]
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly OpeningTime { get; set; }
        public TimeOnly ClosingTime { get; set; }
        public bool IsClosed { get; set; }
    }
}