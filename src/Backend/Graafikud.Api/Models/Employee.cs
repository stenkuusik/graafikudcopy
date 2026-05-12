using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string? AppUserId { get; set; }
        public AppUser? AppUser { get; set; }
        public int EstablishmentId { get; set; }
        public Establishment? Establishment { get; set; }
        public int PayrollItemsId { get; set; }
        public PayrollItems? PayrollItems { get; set; }
        public DateTime? DeletedAt { get; set; }

        //Fields for an employee invited by an employer
        public string EmployeeCode { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string InviteEmail { get; set; } = string.Empty;

        public string JobTitle { get; set; } = string.Empty;
        public string Iban { get; set; } = string.Empty;
        public string IbanOwner { get; set; } = string.Empty;
        public int MinHoursPerWeek { get; set; }
        public int MaxHoursPerWeek { get; set; } // Helps with automatic scheduling
        public DateTime EmploymentDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Invited;
        public int VacationDaysAllowedPerYear { get; set; } = 28;
        public int VacationDaysCarryOver { get; set; } = 0;
        public List<Shift>? Shifts { get; set; } = [];
        public List<AvailabilityException>? AvailabilityExceptions { get; set; } = [];
        public List<Request>? Requests { get; set; } = [];
        public List<EmployeeRole>? Roles { get; set; } = [];
        public string FullName => $"{FirstName} {LastName}";
    }
}