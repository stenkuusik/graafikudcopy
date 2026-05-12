using Graafikud.Api.Models.Dtos.Salary;

namespace Graafikud.Api.Interfaces
{
    public interface IPayrollCalculatorService
    {
        Task<SalaryOverviewDto> CalculateMonthlySalaryAsync(int employeeId, int year, int month);
    }
}