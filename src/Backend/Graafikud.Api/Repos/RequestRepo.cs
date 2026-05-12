using Graafikud.Api.Data;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Repos
{
    public class RequestRepo(GraafikudDbContext context) : IRequestRepo
    {
        private readonly GraafikudDbContext _context = context;

        public async Task<List<Request>> GetByEstablishmentAsync(int establishmentId)
        {
            return await _context.Requests
                .Include(r => r.Requester)
                .Include(r => r.TargetEmployees)
                .Where(r => r.EstablishmentId == establishmentId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Request>> GetByRequesterAsync(int employeeId)
        {
            return await _context.Requests
                .Where(r => r.RequesterId == employeeId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Request?> GetByIdAsync(int id)
        {
            return await _context.Requests
                .Include(r => r.Requester)
                .Include(r => r.TargetEmployees)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<Request> CreateAsync(Request request, List<int>? targetEmployeeIds)
        {
            if (targetEmployeeIds != null && targetEmployeeIds.Count > 0)
            {
                var targets = await _context.Employees
                    .Where(e => targetEmployeeIds.Contains(e.Id))
                    .ToListAsync();
                request.TargetEmployees = targets;
            }

            await _context.Requests.AddAsync(request);
            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<Request?> ApproveAsync(int id, int processedByEmployeeId, string? comment)
        {
            var request = await _context.Requests.FirstOrDefaultAsync(r => r.Id == id);
            if (request == null) return null;

            request.Status = RequestStatus.Approved;
            request.ManagerComment = comment;
            request.ProcessedByEmployeeId = processedByEmployeeId;
            request.ProcessedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<Request?> DeclineAsync(int id, int processedByEmployeeId, string? comment)
        {
            var request = await _context.Requests.FirstOrDefaultAsync(r => r.Id == id);
            if (request == null) return null;

            request.Status = RequestStatus.Declined;
            request.ManagerComment = comment;
            request.ProcessedByEmployeeId = processedByEmployeeId;
            request.ProcessedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return request;
        }

        public async Task<int> CountDaysOffForDateAsync(int establishmentId, DateOnly date)
        {
            var dayStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var dayEnd   = date.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

            return await _context.Requests
                .Where(r =>
                    r.EstablishmentId == establishmentId &&
                    r.Type == RequestType.DayOff &&
                    r.Status != RequestStatus.Declined &&
                    r.StartDateTime <= dayEnd &&
                    r.EndDateTime >= dayStart)
                .CountAsync();
        }

        public async Task<List<Request>> GetRequestsByEmployeeAndDateAsync(int employeeId, DateTime from, DateTime to)
        {
            return await _context.Requests
                .Where(r => r.RequesterId == employeeId
                        && r.Status == RequestStatus.Approved
                        && r.StartDateTime!.Value <= to
                        && r.EndDateTime!.Value >= from)
                .ToListAsync();
        }
    }
}
