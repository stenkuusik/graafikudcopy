using System.Security.Claims;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graafikud.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PayrollCalculatorController : ControllerBase
    {
        private readonly IPayrollCalculatorService _payrollService;
        private readonly IEmployeeRepo _employeeRepo;
        public PayrollCalculatorController(IPayrollCalculatorService payrollService, IEmployeeRepo employeeRepo)
        {
            _payrollService = payrollService;
            _employeeRepo = employeeRepo;
        }

        [HttpGet("salary/{establishmentId}/{year}/{month}")]
        public async Task<IActionResult> GetSalaryOverview(int establishmentId, int year, int month)
        {
            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(appUserId))
                return Unauthorized();

            var employee = await _employeeRepo.GetByAppUserIdAsync(appUserId, establishmentId);
            if (employee == null)
                return NotFound(new { Message = "No employee record found for this user in this establishment." });

            try
            {
                var overviewDto = await _payrollService.CalculateMonthlySalaryAsync(employee.Id, year, month);
                var breakdown = overviewDto.ToSalaryBreakdown();
                return Ok(breakdown);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}