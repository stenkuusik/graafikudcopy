using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Shift
{
    public class UpdateShiftDto
    {
        public int? EmployeeId { get; set; }
        [Required]
        public DateTime StartTime { get; set; }
        [Required]
        public DateTime EndTime { get; set; }
        public int? UnpaidBreakMinutes { get; set; }
        public string? ShiftRole { get; set; }
        public string? Area { get; set; }
        public string? ManagerNote { get; set; }
        public string? EmployeeNote { get; set; }
        public decimal PayMultiplier { get; set; } = 1.0m;
    }
}
