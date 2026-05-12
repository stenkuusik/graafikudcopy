namespace Graafikud.Api.Models.Dtos.Salary
{
    public class SickLeaveDetailsDto
    {
        public int TotalSickDays { get; set; }
        public decimal DailyRate { get; set; }
        public decimal EmployerPays { get; set; }
        public decimal HealthInsurancePays { get; set; }
    }
}