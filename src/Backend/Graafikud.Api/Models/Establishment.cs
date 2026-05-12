using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class Establishment
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string TimeZone { get; set; } = string.Empty;
        public Address? Address { get; set; }
        public int FreeDaysPickPeriodStart { get; set; }
        public int FreeDaysPickPeriodEnd { get; set; }
        public int MaxFreeDaysPerEmployee { get; set; }
        public int MaxDaysOffPerDay { get; set; } = 3;

        // Scheduling settings
        public bool AllowAutoSchedules { get; set; } = false;
        public string SchedulePublishMode { get; set; } = "manual";
        public int AutoPublishDeadlineDays { get; set; } = 5;
        public bool NotifyOnScheduleChange { get; set; } = true;
        public int RestDayDeadlineDay { get; set; } = 10;
        public int VacationDeadlineDay { get; set; } = 10;
        public int SchedulePublicationDeadlineDay { get; set; } = 15;
        public int MaxShiftHours { get; set; } = 12;
        public int MinRestBetweenShiftsHours { get; set; } = 11;
        public int MinWeeklyRestHours { get; set; } = 48;
        public int MaxVacationsPerMonth { get; set; } = 3;
        public string FreeShiftAllocationMode { get; set; } = "percent";
        public int FreeShiftAllocationPercent { get; set; } = 30;
        public int FreeShiftAllocationDays { get; set; } = 5;
        public bool VacationCarryOver { get; set; } = false;
        public SchedulingPeriod? SchedulingPeriod { get; set; }
        public int PayDay { get; set; }
        public int? PayrollPeriodId { get; set; }
        public PayrollPeriod? PayrollPeriod { get; set; }
        public List<Request>? Requests { get; set; }
        public List<AvailabilityException>? AvailabilityExceptions { get; set; }
        public List<JobRole> Roles { get; set; } = [];
        public List<OperatingHours> OperatingHours { get; set; } = [];
        public List<Employee> Employees { get; set; } = [];
        public List<Shift> Shifts { get; set; } = [];
        public EstablishmentStatus Status { get; set; } = EstablishmentStatus.Draft;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}