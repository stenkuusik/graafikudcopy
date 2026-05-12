using Graafikud.Api.Models.Enums;

namespace Graafikud.Api.Models
{
    public class PayrollItems
    {
        public int Id { get; set; }
        public int PayrollPeriodId { get; set; }
        public PayrollPeriod? PayrollPeriod { get; set; }
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public decimal BaseSalary { get; set; }
        public SalaryType SalaryType { get; set; }
        public decimal OvertimeMultiplier { get; set; }
        public decimal HolidayMultiplier { get; set; }
        public decimal VacationMultiplier { get; set; }
        public decimal StudyLeaveMultiplier { get; set; }
        public decimal SickLeaveMultiplier { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxFreeAmount { get; set; }
        public bool HasJoinedPensionIIFund { get; set; }
        public decimal PensionIIFundRate { get; set; }
        public bool HasPensionIIFundSuspension { get; set; }
        public bool HasJoinedPensionIIIFund { get; set; }
        public PensionIIIFundContributionType PensionIIIFundContributionType { get; set; }
        public decimal PensionIIIFundContributionValue { get; set; }
    }
}