using Graafikud.Api.Data;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Mappers;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Dtos.AttendanceRecord;
using Graafikud.Api.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class AttendanceRecordController : ControllerBase
    {
        private readonly IAttendanceRecordRepo _attendanceRecordRepo;
        private readonly GraafikudDbContext _context;

        public AttendanceRecordController(IAttendanceRecordRepo attendanceRecordRepo, GraafikudDbContext context)
        {
            _attendanceRecordRepo = attendanceRecordRepo;
            _context = context;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var record = await _attendanceRecordRepo.GetByIdAsync(id);
            if (record == null) return NotFound("Attendance record not found");
            return Ok(record.ToAttendanceRecordDto());
        }

        [HttpGet("shift/{shiftId:int}")]
        public async Task<IActionResult> GetByShiftId([FromRoute] int shiftId)
        {
            var record = await _attendanceRecordRepo.GetByShiftIdAsync(shiftId);
            if (record == null) return NotFound("Attendance record not found for this shift");
            return Ok(record.ToAttendanceRecordDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAttendanceRecordDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var hourlyRate = await ResolveHourlyRateAsync(createDto.ShiftId);

            var record = createDto.ToAttendanceRecordFromCreate();
            record.HourlyRateSnapshot = hourlyRate;

            await _attendanceRecordRepo.CreateAsync(record);

            return CreatedAtAction(nameof(GetById), new { id = record.Id }, record.ToAttendanceRecordDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateAttendanceRecordDto updateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await _attendanceRecordRepo.GetByIdAsync(id);
            if (existing == null) return NotFound("Attendance record not found");

            var updated = await _attendanceRecordRepo.UpdateAsync(id, updateDto.ToAttendanceRecordFromUpdate(existing.HourlyRateSnapshot));
            return Ok(updated!.ToAttendanceRecordDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var deleted = await _attendanceRecordRepo.DeleteAsync(id);
            if (deleted == null) return NotFound("Attendance record not found");
            return NoContent();
        }

        private async Task<decimal> ResolveHourlyRateAsync(int shiftId)
        {
            var shift = await _context.Shifts
                .Include(s => s.Employee)
                    .ThenInclude(e => e!.PayrollItems)
                .FirstOrDefaultAsync(s => s.Id == shiftId);

            if (shift?.Employee?.PayrollItems is not { } payroll) return 0;
            return payroll.SalaryType == SalaryType.Hourly ? payroll.BaseSalary : 0;
        }
    }
}
