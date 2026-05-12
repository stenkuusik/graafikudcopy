using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class AttendanceRecord
    {
        public int Id { get; set; }
        public int ShiftId { get; set; }
        public Shift? Shift { get; set; }
        public DateTime ClockInTime { get; set; }
        public DateTime ClockOutTime { get; set; }
        public int BreakTimeMinutes { get; set; }
        public ArrivalTime ArrivalTime { get; set; }
        public decimal HourlyRateSnapshot { get; set; }
    }
}