using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.Employee
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string? AppUserId { get; set; }
        public int EstablishmentId { get; set; }
        public int? PayrollItemsId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string InviteEmail { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string? Iban { get; set; }
        public int MinHoursPerWeek { get; set; }
        public int MaxHoursPerWeek { get; set; }
        public DateTime EmploymentDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public EmployeeStatus Status { get; set; }
        public int VacationDaysAllowedPerYear { get; set; }
        public int VacationDaysCarryOver { get; set; }
    }
}
