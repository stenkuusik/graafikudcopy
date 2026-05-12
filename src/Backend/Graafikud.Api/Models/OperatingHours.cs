namespace Graafikud.Api.Models
{
    public class OperatingHours
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly OpeningTime { get; set; }
        public TimeOnly ClosingTime { get; set; }
        public bool IsClosed { get; set; }
    }
}