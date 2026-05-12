using Graafikud.Api.Data;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Services;

/// <summary>
/// Generates a draft schedule for an establishment.
///
/// Algorithm:
/// 1. Load active employees and their approved full-day leave exceptions for the month.
/// 2. Load operating hours to know opening/closing time and which days are closed.
/// 3. Load existing shifts for the month (to skip already-covered days).
/// 4. For each open day, split the operating window into a morning and evening shift.
///    Pick workers using a round-robin by fewest shifts assigned so far this month.
///    An employee blocked by an approved full-day exception is skipped.
///    Two different employees are picked per day (morning ≠ evening).
/// 5. Persist all new shifts as drafts (IsPublished = false).
/// </summary>
public sealed class ScheduleGeneratorService(GraafikudDbContext context, IShiftRepo shiftRepo)
    : IScheduleGeneratorService
{
    private static readonly TimeOnly DefaultOpen  = new(8,  0);
    private static readonly TimeOnly DefaultClose = new(22, 0);

    public async Task<List<Shift>> GenerateAsync(
        int establishmentId, int year, int month, CancellationToken ct = default)
    {
        var monthStart = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEnd   = monthStart.AddMonths(1).AddTicks(-1);
        var daysInMonth = DateTime.DaysInMonth(year, month);

        // ── Load establishment operating hours ────────────────────────────
        var operatingHours = await context.OperatingHours
            .Where(oh => oh.EstablishmentId == establishmentId)
            .ToListAsync(ct);

        var hoursByDay = operatingHours.ToDictionary(oh => oh.DayOfWeek);

        // ── Load active employees with their leave exceptions ─────────────
        var employees = await context.Employees
            .Include(e => e.AvailabilityExceptions)
            .Where(e => e.EstablishmentId == establishmentId
                     && e.DeletedAt == null
                     && e.Status == EmployeeStatus.Active)
            .ToListAsync(ct);

        if (employees.Count == 0)
            return [];

        // ── Load existing shifts for the month ────────────────────────────
        var existingShifts = await context.Shifts
            .Where(s => s.EstablishmentId == establishmentId
                     && s.DeletedAt == null
                     && s.StartTime >= monthStart
                     && s.StartTime <= monthEnd)
            .ToListAsync(ct);

        // Days that already have at least one shift — skip them
        var coveredDays = existingShifts
            .Select(s => s.StartTime.Day)
            .ToHashSet();

        // Count shifts already assigned this month per employee (for load balancing)
        var shiftsThisMonth = employees.ToDictionary(e => e.Id, _ => 0);
        foreach (var s in existingShifts.Where(s => s.EmployeeId.HasValue))
            if (shiftsThisMonth.ContainsKey(s.EmployeeId!.Value))
                shiftsThisMonth[s.EmployeeId!.Value]++;

        // ── Generate shifts day by day ────────────────────────────────────
        var newShifts = new List<Shift>();

        for (var day = 1; day <= daysInMonth; day++)
        {
            if (coveredDays.Contains(day))
                continue;

            var date = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
            var dow  = date.DayOfWeek;

            // Check if establishment is open this day
            TimeOnly open  = DefaultOpen;
            TimeOnly close = DefaultClose;

            if (hoursByDay.TryGetValue(dow, out var oh))
            {
                if (oh.IsClosed) continue;
                open  = oh.OpeningTime;
                close = oh.ClosingTime;
            }

            // Split into morning and evening shifts at the midpoint
            var totalMinutes = (close - open).TotalMinutes;
            var midMinutes   = (int)(totalMinutes / 2);
            var mid          = open.AddMinutes(midMinutes);

            var morningStart = date.AddHours(open.Hour).AddMinutes(open.Minute);
            var morningEnd   = date.AddHours(mid.Hour).AddMinutes(mid.Minute);
            var eveningStart = morningEnd;
            var eveningEnd   = date.AddHours(close.Hour).AddMinutes(close.Minute);

            var usedToday = new HashSet<int>();

            var morningWorker = PickWorker(employees, shiftsThisMonth, usedToday, date);
            if (morningWorker is not null)
            {
                newShifts.Add(MakeShift(establishmentId, morningWorker, morningStart, morningEnd, "morning"));
                usedToday.Add(morningWorker.Id);
                shiftsThisMonth[morningWorker.Id]++;
            }

            var eveningWorker = PickWorker(employees, shiftsThisMonth, usedToday, date);
            if (eveningWorker is not null)
            {
                newShifts.Add(MakeShift(establishmentId, eveningWorker, eveningStart, eveningEnd, "evening"));
                usedToday.Add(eveningWorker.Id);
                shiftsThisMonth[eveningWorker.Id]++;
            }
        }

        if (newShifts.Count == 0)
            return [];

        return await shiftRepo.CreateBatchAsync(newShifts);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static Employee? PickWorker(
        List<Employee> employees,
        Dictionary<int, int> shiftsThisMonth,
        HashSet<int> usedToday,
        DateTime date)
    {
        return employees
            .Where(e => !usedToday.Contains(e.Id))
            .Where(e => !IsOnFullDayLeave(e, date))
            .OrderBy(e => shiftsThisMonth.GetValueOrDefault(e.Id))   // fewest shifts first
            .ThenByDescending(e => e.MaxHoursPerWeek)                 // full-timers preferred as tiebreaker
            .FirstOrDefault();
    }

    private static bool IsOnFullDayLeave(Employee employee, DateTime date)
    {
        if (employee.AvailabilityExceptions is null) return false;
        return employee.AvailabilityExceptions.Any(ex =>
            ex.Status == ExceptionStatus.Approved &&
            ex.IsAllDay &&
            ex.StartDate.Date <= date.Date &&
            ex.EndDate.Date >= date.Date);
    }

    private static Shift MakeShift(
        int establishmentId, Employee employee,
        DateTime start, DateTime end, string role) =>
        new()
        {
            EstablishmentId   = establishmentId,
            EmployeeId        = employee.Id,
            StartTime         = start,
            EndTime           = end,
            ShiftRole         = role,
            Area              = string.Empty,
            IsPublished       = false,
            PayMultiplier     = 1.0m,
            UnpaidBreakMinutes = 30,
        };
}
