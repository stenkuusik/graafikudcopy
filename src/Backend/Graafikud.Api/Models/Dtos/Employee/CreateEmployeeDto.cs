using System.ComponentModel.DataAnnotations;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.Employee
{
    public class CreateEmployeeDto
    {
        public string? AppUserId { get; set; }
        [Required]
        public int EstablishmentId { get; set; }
        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string InviteEmail { get; set; } = string.Empty;
        [MaxLength(100)]
        public string JobTitle { get; set; } = string.Empty;
        [MaxLength(34)]
        public string? Iban { get; set; }
        [Range(0, 168)]
        public int MinHoursPerWeek { get; set; }
        [Range(0, 168)]
        public int MaxHoursPerWeek { get; set; }
        [Required]
        public DateTime EmploymentDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public int VacationDaysAllowedPerYear { get; set; } = 28;
        public int VacationDaysCarryOver { get; set; } = 0;
    }
}
