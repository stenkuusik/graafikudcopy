using Graafikud.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Controllers;

/// <summary>
/// Dev-only endpoints. Blocked in production by the environment check in Program.cs.
/// </summary>
[ApiController]
[Route("api/dev")]
public sealed class DevController : ControllerBase
{
    private readonly GraafikudDbContext _db;
    private readonly IHostEnvironment _env;

    public DevController(GraafikudDbContext db, IHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    /// <summary>
    /// Seeds 10 test workers into an existing establishment.
    /// Add ?force=true to add workers even if some already exist.
    /// POST /api/dev/seed-workers/{establishmentId}
    /// </summary>
    [HttpPost("seed-workers/{establishmentId:int}")]
    public async Task<IActionResult> SeedWorkers(
        [FromRoute] int establishmentId,
        [FromQuery] bool force = false,
        CancellationToken ct = default)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var establishment = await _db.Establishments
            .Include(e => e.Employees)
            .Include(e => e.PayrollPeriod)
            .FirstOrDefaultAsync(e => e.Id == establishmentId, ct);

        if (establishment is null)
            return NotFound($"Establishment {establishmentId} not found.");

        if (!force && establishment.Employees.Any(e => e.AppUserId == null))
            return Ok(new { message = "Workers already seeded. Use ?force=true to add more.", count = establishment.Employees.Count(e => e.AppUserId == null) });

        await DbSeeder.SeedWorkersAsync(_db, establishment);

        var count = await _db.Employees.CountAsync(e => e.EstablishmentId == establishmentId && e.AppUserId == null, ct);
        return Ok(new { message = "Workers seeded.", count });
    }

    /// <summary>
    /// Seeds 3 months of shifts and leave requests for an existing establishment.
    /// Add ?force=true to clear existing shifts first.
    /// POST /api/dev/seed-data/{establishmentId}
    /// </summary>
    [HttpPost("seed-data/{establishmentId:int}")]
    public async Task<IActionResult> SeedData(
        [FromRoute] int establishmentId,
        [FromQuery] bool force = false,
        CancellationToken ct = default)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var establishment = await _db.Establishments
            .Include(e => e.Employees)
            .FirstOrDefaultAsync(e => e.Id == establishmentId, ct);

        if (establishment is null)
            return NotFound($"Establishment {establishmentId} not found.");

        if (force)
        {
            // Soft-delete existing shifts so we get fresh data
            var existingShifts = await _db.Shifts
                .Where(s => s.EstablishmentId == establishmentId && s.DeletedAt == null)
                .ToListAsync(ct);
            foreach (var s in existingShifts)
                s.DeletedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }

        await DbSeeder.SeedShiftsAndRequestsAsync(_db, establishment);

        var shiftCount = await _db.Shifts.CountAsync(s => s.EstablishmentId == establishmentId && s.DeletedAt == null, ct);
        var requestCount = await _db.Requests.CountAsync(r => r.EstablishmentId == establishmentId, ct);
        return Ok(new { message = "Data seeded.", shifts = shiftCount, requests = requestCount });
    }

    /// <summary>
    /// Returns a summary of what's in the DB for an establishment — useful for debugging.
    /// GET /api/dev/status/{establishmentId}
    /// </summary>
    [HttpGet("status/{establishmentId:int}")]
    public async Task<IActionResult> Status([FromRoute] int establishmentId, CancellationToken ct)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var workers = await _db.Employees.CountAsync(e => e.EstablishmentId == establishmentId && e.AppUserId == null && e.DeletedAt == null, ct);
        var shifts = await _db.Shifts.CountAsync(s => s.EstablishmentId == establishmentId && s.DeletedAt == null, ct);
        var requests = await _db.Requests.CountAsync(r => r.EstablishmentId == establishmentId, ct);
        return Ok(new { workers, shifts, requests });
    }
}
