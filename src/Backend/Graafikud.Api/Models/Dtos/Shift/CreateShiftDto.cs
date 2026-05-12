using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Shift
{
    public class CreateShiftDto
    {
        [Required]
        public int EstablishmentId { get; set; }
        public int? EmployeeId { get; set; }
        [Required]
        public DateTime StartTime { get; set; }
        [Required]
        public DateTime EndTime { get; set; }
        public int? UnpaidBreakMinutes { get; set; }
        public string? ShiftRole { get; set; }
        public string? Area { get; set; }
        public string? ManagerNote { get; set; }
        public decimal PayMultiplier { get; set; } = 1.0m;
    }
}
