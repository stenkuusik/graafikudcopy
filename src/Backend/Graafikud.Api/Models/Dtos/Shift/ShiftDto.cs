using Graafikud.Api.Models.Dtos.AttendanceRecord;
using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.Shift
{
    public class ShiftDto
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public int? EmployeeId { get; set; }
        public string? EmployeeFullName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int? UnpaidBreakMinutes { get; set; }
        public string? ShiftRole { get; set; }
        public string? Area { get; set; }
        public bool IsPublished { get; set; }
        public ShiftStatus Status { get; set; }
        public string? ManagerNote { get; set; }
        public string? EmployeeNote { get; set; }
        public decimal PayMultiplier { get; set; }
        public string? GoogleCalendarEventId { get; set; }
        public AttendanceRecordDto? AttendanceRecord { get; set; }
        public bool IsUpForGrabs { get; set; }
    }
}
