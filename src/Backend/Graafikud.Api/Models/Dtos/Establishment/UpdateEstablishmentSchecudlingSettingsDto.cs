using System.ComponentModel.DataAnnotations;

namespace Graafikud.Api.Models.Dtos.Establishment
{
    public class UpdateEstablishmentSchecudlingSettingsDto
    {
        [Range(1, 31, ErrorMessage = "Start day must be between 1 and 31.")]
        public int FreeDaysPickPeriodStart { get; set; }
        [Range(1, 31, ErrorMessage = "End day must be between 1 and 31.")]
        public int FreeDaysPickPeriodEnd { get; set; }
        [Range(0, 31, ErrorMessage = "Max free days cannot be negative or exceed a full month.")]
        public int MaxFreeDaysPerEmployee { get; set; }
        [Range(1, 50, ErrorMessage = "Max days off per day must be between 1 and 50.")]
        public int MaxDaysOffPerDay { get; set; } = 3;

        public bool AllowAutoSchedules { get; set; } = false;
        public string SchedulePublishMode { get; set; } = "manual";
        [Range(1, 30)]
        public int AutoPublishDeadlineDays { get; set; } = 5;
        public bool NotifyOnScheduleChange { get; set; } = true;
        [Range(1, 31)]
        public int RestDayDeadlineDay { get; set; } = 10;
        [Range(1, 31)]
        public int VacationDeadlineDay { get; set; } = 10;
        [Range(1, 31)]
        public int SchedulePublicationDeadlineDay { get; set; } = 15;
        [Range(1, 24)]
        public int MaxShiftHours { get; set; } = 12;
        [Range(1, 24)]
        public int MinRestBetweenShiftsHours { get; set; } = 11;
        [Range(1, 168)]
        public int MinWeeklyRestHours { get; set; } = 48;
        [Range(0, 31)]
        public int MaxVacationsPerMonth { get; set; } = 3;
        public string FreeShiftAllocationMode { get; set; } = "percent";
        [Range(0, 100)]
        public int FreeShiftAllocationPercent { get; set; } = 30;
        [Range(0, 31)]
        public int FreeShiftAllocationDays { get; set; } = 5;
        public bool VacationCarryOver { get; set; } = false;
    }
}
