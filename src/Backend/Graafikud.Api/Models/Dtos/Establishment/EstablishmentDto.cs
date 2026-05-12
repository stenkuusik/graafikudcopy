using Graafikud.Api.Models.Dtos.Address;
using Graafikud.Api.Models.Dtos.OperatingHours;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.Establishment
{
    public class EstablishmentDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string ContactEmail { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string TimeZone { get; set; } = string.Empty;
        public int PayDay { get; set; }
        public string? Currency { get; set; }
        public string Status { get; set; } = string.Empty;
        public AddressDto? Address { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public List<OperatingHoursDto> OperatingHours { get; set; } = [];
        public int FreeDaysPickPeriodStart { get; set; }
        public int FreeDaysPickPeriodEnd { get; set; }
        public int MaxFreeDaysPerEmployee { get; set; }
        public int MaxDaysOffPerDay { get; set; }

        // Scheduling settings
        public bool AllowAutoSchedules { get; set; }
        public string SchedulePublishMode { get; set; } = "manual";
        public int AutoPublishDeadlineDays { get; set; }
        public bool NotifyOnScheduleChange { get; set; }
        public int RestDayDeadlineDay { get; set; }
        public int VacationDeadlineDay { get; set; }
        public int SchedulePublicationDeadlineDay { get; set; }
        public int MaxShiftHours { get; set; }
        public int MinRestBetweenShiftsHours { get; set; }
        public int MinWeeklyRestHours { get; set; }
        public int MaxVacationsPerMonth { get; set; }
        public string FreeShiftAllocationMode { get; set; } = "percent";
        public int FreeShiftAllocationPercent { get; set; }
        public int FreeShiftAllocationDays { get; set; }
        public bool VacationCarryOver { get; set; }
    }
}