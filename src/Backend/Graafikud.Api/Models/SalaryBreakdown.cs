namespace Graafikud.Api.Models
{
    public class SalaryBreakdown
    {
        public string Month { get; set; } = string.Empty;
        public decimal TaxRate { get; set; }
        public decimal NetSalary { get; set; }
        public int HoursWorked { get; set; }
        public int OvertimeHours { get; set; }
        public int VacationDaysUsed { get; set; }
        public int SickDaysUsed { get; set; }
        public int StudyLeaveDaysUsed { get; set; }
        public int DaysWorked { get; set; }
        public int NightShiftHours { get; set; }
        public decimal VacationDailyRate { get; set; }
        public decimal SickDailyRate { get; set; }
        public decimal HealthInsuranceSickPay { get; set; }
        public List<SalaryLine> Lines { get; set; } = [];
        public List<SalaryInsight> Insights { get; set; } = [];
    }
}