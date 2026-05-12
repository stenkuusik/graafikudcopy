namespace Graafikud.Api.Models.Dtos.Salary
{
    public class MonthlyBreakdownDto
    {
        public decimal BaseSalary { get; set; }
        public decimal OvertimeBonus { get; set; }
        public decimal NightShiftBonus { get; set; }
        public decimal VacationPay { get; set; }
        public decimal StudyLeavePay { get; set; }
        public decimal SickLeaveEmployerPay { get; set; }
    }
}