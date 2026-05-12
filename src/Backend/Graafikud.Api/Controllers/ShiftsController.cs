using System.Security.Claims;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Mappers;
using Graafikud.Api.Models.Dtos.Shift;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graafikud.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class ShiftsController : ControllerBase
    {
        private readonly IShiftRepo _shiftRepo;
        private readonly IScheduleGeneratorService _generator;

        public ShiftsController(IShiftRepo shiftRepo, IScheduleGeneratorService generator)
        {
            _shiftRepo = shiftRepo;
            _generator = generator;
        }

        [HttpGet("my")]
        public async Task<IActionResult> GetMyShifts(
            [FromQuery] int establishmentId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var appUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (appUserId == null) return Unauthorized();

            var shifts = await _shiftRepo.GetByAppUserAndEstablishmentAsync(appUserId, establishmentId, from, to);
            return Ok(shifts.Select(s => s.ToShiftDto()));
        }

        [HttpGet]
        public async Task<IActionResult> GetByEstablishment(
            [FromQuery] int establishmentId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to)
        {
            var shifts = await _shiftRepo.GetByEstablishmentAsync(establishmentId, from, to);
            return Ok(shifts.Select(s => s.ToShiftDto()));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var shift = await _shiftRepo.GetByIdAsync(id);
            if (shift == null) return NotFound();
            return Ok(shift.ToShiftDto());
        }

        [HttpPost("generate")]
        public async Task<IActionResult> Generate([FromBody] GenerateScheduleRequestDto dto, CancellationToken ct)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var shifts = await _generator.GenerateAsync(dto.EstablishmentId, dto.Year, dto.Month, ct);
            return Ok(shifts.Select(s => s.ToShiftDto()));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateShiftDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (createDto.EndTime <= createDto.StartTime)
                return BadRequest("EndTime must be after StartTime");

            var shift = createDto.ToShiftFromCreate();
            await _shiftRepo.CreateAsync(shift);
            return CreatedAtAction(nameof(GetById), new { id = shift.Id }, shift.ToShiftDto());
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateShiftDto updateDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (updateDto.EndTime <= updateDto.StartTime)
                return BadRequest("EndTime must be after StartTime");

            var shift = updateDto.ToShiftFromUpdate();
            var updated = await _shiftRepo.UpdateAsync(id, shift);
            if (updated == null) return NotFound();
            return Ok(updated.ToShiftDto());
        }

        [HttpPut("{id:int}/publish")]
        public async Task<IActionResult> Publish([FromRoute] int id)
        {
            var shift = await _shiftRepo.PublishAsync(id);
            if (shift == null) return NotFound();
            return Ok(shift.ToShiftDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var deleted = await _shiftRepo.DeleteAsync(id);
            if (deleted == null) return NotFound();
            return NoContent();
        }

        [HttpDelete("draft")]
        public async Task<IActionResult> DeleteDrafts(
            [FromQuery] int establishmentId,
            [FromQuery] int year,
            [FromQuery] int month)
        {
            if (year < 2000 || year > 2100 || month < 1 || month > 12)
                return BadRequest("Invalid year or month.");

            var count = await _shiftRepo.DeleteDraftsByMonthAsync(establishmentId, year, month);
            return Ok(new { deleted = count });
        }
        [HttpPut("{id:int}/upforgrabs")]
        public async Task<IActionResult> PutUpForGrabs([FromRoute] int id)
        {
            var shift = await _shiftRepo.MarkUpForGrabsAsync(id);
            if (shift == null) return NotFound();
            return Ok(shift.ToShiftDto());
        }

        [HttpPut("{id:int}/claim")]
        public async Task<IActionResult> Claim([FromRoute] int id, [FromQuery] int employeeId)
        {
            var shift = await _shiftRepo.ClaimShiftAsync(id, employeeId);
            if (shift == null) return NotFound();
            return Ok(shift.ToShiftDto());
        }
    }
}
