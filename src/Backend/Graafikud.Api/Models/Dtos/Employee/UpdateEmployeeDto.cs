using System.ComponentModel.DataAnnotations;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.Employee
{
    public class UpdateEmployeeDto
    {
        [MaxLength(100)]
        public string JobTitle { get; set; } = string.Empty;
        [MaxLength(34)]
        public string Iban { get; set; } = string.Empty;
        [Range(0, 168)]
        public int MinHoursPerWeek { get; set; }
        [Range(0, 168)]
        public int MaxHoursPerWeek { get; set; }
        public DateTime EmploymentDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public EmployeeStatus Status { get; set; }
        public int VacationDaysAllowedPerYear { get; set; }
        public int VacationDaysCarryOver { get; set; }
    }
}
