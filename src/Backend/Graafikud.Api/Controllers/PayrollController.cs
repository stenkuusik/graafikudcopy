using Graafikud.Api.Data;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Controllers
{
    [ApiController]
    // [Authorize]
    [Route("api/[controller]")]
    public class PayrollController : ControllerBase
    {
        private readonly GraafikudDbContext _context;

        public PayrollController(GraafikudDbContext context)
        {
            _context = context;
        }

        [HttpGet("periods")]
        public async Task<IActionResult> GetPeriods([FromQuery] int establishmentId)
        {
            var periods = await _context.PayrollPeriods
                .Where(p => _context.Establishments.Any(e => e.Id == establishmentId && e.PayrollPeriodId == p.Id))
                .OrderByDescending(p => p.PeriodStart)
                .ToListAsync();

            return Ok(periods);
        }

        [HttpPost("periods/open")]
        public async Task<IActionResult> OpenPeriod([FromQuery] int establishmentId, [FromBody] OpenPayrollPeriodDto dto)
        {
            var establishment = await _context.Establishments.FindAsync(establishmentId);
            if (establishment == null) return NotFound("Establishment not found");

            var period = new PayrollPeriod
            {
                PeriodStart = dto.PeriodStart,
                PeriodEnd = dto.PeriodEnd,
                Status = PayrollPeriodStatus.Open
            };

            await _context.PayrollPeriods.AddAsync(period);
            await _context.SaveChangesAsync();

            establishment.PayrollPeriodId = period.Id;
            await _context.SaveChangesAsync();

            return Ok(period);
        }

        [HttpPost("periods/{id:int}/close")]
        public async Task<IActionResult> ClosePeriod([FromRoute] int id)
        {
            var period = await _context.PayrollPeriods.FindAsync(id);
            if (period == null) return NotFound("Payroll period not found");

            if (period.Status == PayrollPeriodStatus.Closed)
                return BadRequest("Period is already closed");

            period.Status = PayrollPeriodStatus.Closed;
            period.ClosedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(period);
        }

        [HttpGet("employee/{employeeId:int}/items")]
        public async Task<IActionResult> GetEmployeePayrollItems([FromRoute] int employeeId)
        {
            var items = await _context.PayrollItems
                .Where(p => p.EmployeeId == employeeId)
                .OrderByDescending(p => p.Id)
                .FirstOrDefaultAsync();

            if (items == null) return NotFound();

            return Ok(new
            {
                items.BaseSalary,
                SalaryType = items.SalaryType.ToString(),
                items.TaxRate,
                items.TaxFreeAmount,
                items.OvertimeMultiplier,
                items.HolidayMultiplier,
                items.VacationMultiplier,
                items.SickLeaveMultiplier,
                items.HasJoinedPensionIIFund,
                items.PensionIIFundRate
            });
        }
    }

    public record OpenPayrollPeriodDto(int PeriodStart, int PeriodEnd);
}
