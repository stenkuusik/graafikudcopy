using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.OperatingHours
{
    public class DailyOperatingHoursDto
    {
        [Required]
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly? OpeningTime { get; set; }
        public TimeOnly? ClosingTime { get; set; }
        public bool IsClosed { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!IsClosed)
            {
                if (!OpeningTime.HasValue)
                {
                    yield return new ValidationResult("Opening time is required when the establishment is open.", new[] { nameof(OpeningTime) });
                }

                if(!ClosingTime.HasValue)
                {
                    yield return new ValidationResult("Closing time is required when the establishment is open.", new[] { nameof(ClosingTime) });
                }

                if (OpeningTime.HasValue && ClosingTime.HasValue && OpeningTime.Value >= ClosingTime.Value)
                {
                    yield return new ValidationResult("Opening time must be before closing time.", new[] { nameof(OpeningTime), nameof(ClosingTime) });
                }
            }
        }
    }
}