using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class Shift
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public Establishment? Establishment { get; set; }
        public int? EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public AttendanceRecord? AttendanceRecord { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int? UnpaidBreakMinutes { get; set; }
        public string? ShiftRole { get; set; }
        public string? Area { get; set; }
        public bool IsPublished { get; set; } = false;
        public ShiftStatus Status { get; set; } = ShiftStatus.Scheduled;
        public string? ManagerNote { get; set; }
        public string? EmployeeNote { get; set; }
        public decimal PayMultiplier { get; set; } = 1.0m;
        public string? GoogleCalendarEventId { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsUpForGrabs { get; set; }
    }
}
