namespace Graafikud.Api.Models.Dtos.Salary
{
    public class SalaryOverviewDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal NetSalary { get; set; }
        public decimal GrossTotal { get; set; }
        public decimal TotalHoursWorked { get; set; }
        public decimal OvertimeHours { get; set; }
        public int VacationDaysUsed { get; set; }
        public int SickLeaveDaysUsed { get; set; }
        public int StudyLeaveDaysUsed { get; set; }
        public MonthlyBreakdownDto Breakdown { get; set; } = new();
        public VacationDetailsDto VacationDetails { get; set; } = new();
        public SickLeaveDetailsDto SickLeaveDetails { get; set; } = new();
        public StudyLeaveDetailsDto StudyLeaveDetails { get; set; } = new();
        public decimal IncomeTax { get; set; }
        public decimal UnemploymentInsurance { get; set; }
        public decimal PensionContribution { get; set; }
        public int DaysWorked { get; set; }
        public decimal NightShiftHours { get; set; }
    }
}