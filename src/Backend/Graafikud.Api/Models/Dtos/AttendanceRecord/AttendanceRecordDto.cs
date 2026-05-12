using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models.Dtos.AttendanceRecord
{
    public class AttendanceRecordDto
    {
        public int Id { get; set; }
        public int ShiftId { get; set; }
        public DateTime ClockInTime { get; set; }
        public DateTime ClockOutTime { get; set; }
        public int BreakTimeMinutes { get; set; }
        public ArrivalTime ArrivalTime { get; set; }
        public decimal HourlyRateSnapshot { get; set; }
    }
}
