namespace Graafikud.Api.Models.Dtos.OperatingHours
{
    public class OperatingHoursDto
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly OpeningTime { get; set; }
        public TimeOnly ClosingTime { get; set; }
        public bool IsClosed { get; set; }
    }
}