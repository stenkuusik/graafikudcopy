using Graafikud.Api.Data;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Repos
{
    public class ShiftRepo(GraafikudDbContext context) : IShiftRepo
    {
        private readonly GraafikudDbContext _context = context;

        public async Task<List<Shift>> GetByEstablishmentAsync(int establishmentId, DateTime? from, DateTime? to)
        {
            var query = _context.Shifts
                .Include(s => s.Employee)
                .Include(s => s.AttendanceRecord)
                .Where(s => s.EstablishmentId == establishmentId);

            if (from.HasValue) query = query.Where(s => s.StartTime >= from.Value);
            if (to.HasValue) query = query.Where(s => s.EndTime <= to.Value);

            return await query.OrderBy(s => s.StartTime).ToListAsync();
        }

        public async Task<List<Shift>> GetPublishedByEmployeeIdAsync(int employeeId)
        {
            return await _context.Shifts
                .Where(s => s.EmployeeId == employeeId && s.IsPublished)
                .OrderBy(s => s.StartTime)
                .ToListAsync();
        }

        public async Task<List<Shift>> GetByAppUserAndEstablishmentAsync(string appUserId, int establishmentId, DateTime? from, DateTime? to)
        {
            var query = _context.Shifts
                .Include(s => s.Employee)
                .Include(s => s.AttendanceRecord)
                .Where(s => s.EstablishmentId == establishmentId &&
                            s.IsPublished &&
                            s.Employee != null &&
                            s.Employee.AppUserId == appUserId);

            if (from.HasValue) query = query.Where(s => s.StartTime >= from.Value);
            if (to.HasValue) query = query.Where(s => s.EndTime <= to.Value);

            return await query.OrderBy(s => s.StartTime).ToListAsync();
        }

        public async Task<List<Shift>> GetShiftsByEmployeeAndDateAsync(int employeeId, DateTime start, DateTime end)
        {
            return await _context.Shifts
                .Include(s => s.AttendanceRecord)
                .Where(s => s.EmployeeId == employeeId &&
                            s.StartTime >= start &&
                            s.StartTime <= end)
                .ToListAsync();
        }

        public async Task<Shift?> GetByIdAsync(int id)
        {
            return await _context.Shifts
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Shift> CreateAsync(Shift shift)
        {
            await _context.Shifts.AddAsync(shift);
            await _context.SaveChangesAsync();
            return shift;
        }

        public async Task<List<Shift>> CreateBatchAsync(List<Shift> shifts)
        {
            if (shifts.Count == 0) return [];
            await _context.Shifts.AddRangeAsync(shifts);
            await _context.SaveChangesAsync();
            return shifts;
        }

        public async Task<Shift?> UpdateAsync(int id, Shift shift)
        {
            var existing = await _context.Shifts.FirstOrDefaultAsync(s => s.Id == id);
            if (existing == null) return null;

            existing.EmployeeId = shift.EmployeeId;
            existing.StartTime = shift.StartTime;
            existing.EndTime = shift.EndTime;
            existing.UnpaidBreakMinutes = shift.UnpaidBreakMinutes;
            existing.ShiftRole = shift.ShiftRole;
            existing.Area = shift.Area;
            existing.ManagerNote = shift.ManagerNote;
            existing.EmployeeNote = shift.EmployeeNote;
            existing.PayMultiplier = shift.PayMultiplier;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<Shift?> PublishAsync(int id)
        {
            var shift = await _context.Shifts.FirstOrDefaultAsync(s => s.Id == id);
            if (shift == null) return null;

            shift.IsPublished = true;
            await _context.SaveChangesAsync();
            return shift;
        }

        public async Task<Shift?> DeleteAsync(int id)
        {
            var shift = await _context.Shifts.FirstOrDefaultAsync(s => s.Id == id);
            if (shift == null) return null;

            shift.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return shift;
        }

        public async Task<int> DeleteDraftsByMonthAsync(int establishmentId, int year, int month)
        {
            var monthStart = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var monthEnd = monthStart.AddMonths(1);

            var drafts = await _context.Shifts
                .Where(s => s.EstablishmentId == establishmentId
                    && s.StartTime >= monthStart
                    && s.StartTime < monthEnd
                    && !s.IsPublished
                    && s.DeletedAt == null)
                .ToListAsync();

            var now = DateTime.UtcNow;
            foreach (var s in drafts) s.DeletedAt = now;
            await _context.SaveChangesAsync();
            return drafts.Count;
        }

        public async Task<Shift?> MarkUpForGrabsAsync(int id)
        {
            var shift = await _context.Shifts.FirstOrDefaultAsync(x => x.Id == id);
            if (shift == null) return null;

            shift.IsUpForGrabs = true;
            await _context.SaveChangesAsync();
            return shift;
        }

        public async Task<Shift?> ClaimShiftAsync(int id, int employeeId)
        {
            var shift = await _context.Shifts
                .Include(s => s.Employee)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (shift == null || !shift.IsUpForGrabs) return null;

            shift.IsUpForGrabs = false;
            shift.EmployeeId = employeeId;
            await _context.SaveChangesAsync();
            return shift;
        }
    }
}
