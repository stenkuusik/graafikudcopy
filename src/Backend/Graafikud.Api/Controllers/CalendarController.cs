using System.Security.Claims;
using Graafikud.Api.Data;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models.Dtos.Calendar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CalendarController : ControllerBase
    {
        private readonly IGoogleCalendarService _calendarService;
        private readonly IShiftRepo _shiftRepo;
        private readonly IEmployeeRepo _employeeRepo;
        private readonly GraafikudDbContext _context;

        public CalendarController(
            IGoogleCalendarService calendarService,
            IShiftRepo shiftRepo,
            IEmployeeRepo employeeRepo,
            GraafikudDbContext context)
        {
            _calendarService = calendarService;
            _shiftRepo = shiftRepo;
            _employeeRepo = employeeRepo;
            _context = context;
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetStatus()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var login = await _context.ExternalLogins
                .FirstOrDefaultAsync(l => l.AppUserId == userId);

            var connected = login?.GoogleRefreshToken != null;
            var connectedAt = login?.CalendarConnectedAt;
            return Ok(new { connected, connectedAt });
        }

        [HttpGet("auth-url")]
        public async Task<IActionResult> GetAuthUrl()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var hasGoogleLogin = await _context.ExternalLogins
                .AnyAsync(l => l.AppUserId == userId);

            if (!hasGoogleLogin)
                return BadRequest("Google Calendar can only be connected for accounts that use Google Sign-In.");

            var url = await _calendarService.GetAuthUrlAsync(userId);
            return Ok(new { url });
        }

        [HttpPost("connect")]
        public async Task<IActionResult> Connect([FromBody] ConnectCalendarDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            try
            {
                await _calendarService.ConnectAsync(userId, dto.Code, cancellationToken);
                return Ok(new { message = "Google Calendar connected successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("sync")]
        public async Task<IActionResult> Sync(CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var employees = await _employeeRepo.GetAllAsync(new Helpers.QueryObject { PageSize = 100 });
            var employee = employees.FirstOrDefault(e => e.AppUserId == userId);
            if (employee == null) return NotFound("No employee profile found for this user.");

            var shifts = await _shiftRepo.GetPublishedByEmployeeIdAsync(employee.Id);

            try
            {
                await _calendarService.SyncShiftsAsync(userId, shifts, cancellationToken);
                return Ok(new { message = $"Synced {shifts.Count} shift(s) to Google Calendar." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("disconnect")]
        public async Task<IActionResult> Disconnect(CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            try
            {
                await _calendarService.DisconnectAsync(userId, cancellationToken);
                return Ok(new { message = "Google Calendar disconnected." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
