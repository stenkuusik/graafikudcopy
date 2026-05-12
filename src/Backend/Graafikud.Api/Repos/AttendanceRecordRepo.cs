using Graafikud.Api.Data;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Repos
{
    public class AttendanceRecordRepo(GraafikudDbContext context) : IAttendanceRecordRepo
    {
        private readonly GraafikudDbContext _context = context;

        public async Task<AttendanceRecord?> GetByIdAsync(int id)
        {
            return await _context.AttendanceRecords
                .Include(ar => ar.Shift)
                .FirstOrDefaultAsync(ar => ar.Id == id);
        }

        public async Task<AttendanceRecord?> GetByShiftIdAsync(int shiftId)
        {
            return await _context.AttendanceRecords
                .Include(ar => ar.Shift)
                .FirstOrDefaultAsync(ar => ar.ShiftId == shiftId);
        }

        public async Task<AttendanceRecord> CreateAsync(AttendanceRecord record)
        {
            await _context.AttendanceRecords.AddAsync(record);
            await _context.SaveChangesAsync();
            return record;
        }

        public async Task<AttendanceRecord?> UpdateAsync(int id, AttendanceRecord record)
        {
            var existing = await _context.AttendanceRecords.FirstOrDefaultAsync(ar => ar.Id == id);
            if (existing == null) return null;

            existing.ClockInTime = record.ClockInTime;
            existing.ClockOutTime = record.ClockOutTime;
            existing.BreakTimeMinutes = record.BreakTimeMinutes;
            existing.ArrivalTime = record.ArrivalTime;
            existing.HourlyRateSnapshot = record.HourlyRateSnapshot;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<AttendanceRecord?> DeleteAsync(int id)
        {
            var existing = await _context.AttendanceRecords.FirstOrDefaultAsync(ar => ar.Id == id);
            if (existing == null) return null;

            _context.AttendanceRecords.Remove(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public Task<bool> ExistsAsync(int id)
        {
            return _context.AttendanceRecords.AnyAsync(ar => ar.Id == id);
        }
    }
}
