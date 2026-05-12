namespace Frontend.Web.Services;

public sealed class NavBadgeService
{
    public int AdminPendingCount { get; private set; }

    public event Action? OnChange;

    public void SetAdminCount(int count)
    {
        AdminPendingCount = count;
        OnChange?.Invoke();
    }

    public void Decrement()
    {
        if (AdminPendingCount > 0)
        {
            AdminPendingCount--;
            OnChange?.Invoke();
        }
    }
}

// ── Shared leave-request state (mock, scoped to Blazor circuit) ──────────
public sealed class SickLeaveService
{
    public enum LeaveType { Sick, Vacation, DayOff }

    public record PendingSickLeave(
        int       Id,
        string    WorkerName,
        LeaveType Type,
        DateTime  From,
        DateTime  To,
        string    Status = "Pending"   // "Pending" | "Approved" | "Declined"
    );

    public record SosShiftEntry(
        int    Id,
        string SickWorkerName,
        string SickWorkerInitials,
        int    Year, int Month, int Day,
        string DayOfWeek,
        string DayDate,
        string Time,
        string Location,
        string Type,
        bool   IsHoliday = false
    );

    private readonly List<PendingSickLeave> _pending   = [];
    private readonly List<SosShiftEntry>    _sosShifts = [];
    private int _nextId = 200;

    public event Action? OnChanged;

    public IReadOnlyList<PendingSickLeave> PendingLeaves => _pending;
    public IReadOnlyList<SosShiftEntry>    SosShifts     => _sosShifts;

    public void Submit(PendingSickLeave leave, IEnumerable<SosShiftEntry>? sosShifts = null)
    {
        _pending.Add(leave);
        if (sosShifts is not null) _sosShifts.AddRange(sosShifts);
        OnChanged?.Invoke();
    }

    public void Approve(int id)
    {
        var idx = _pending.FindIndex(x => x.Id == id);
        if (idx >= 0) _pending[idx] = _pending[idx] with { Status = "Approved" };
        OnChanged?.Invoke();
    }

    public void Decline(int id)
    {
        var idx = _pending.FindIndex(x => x.Id == id);
        if (idx >= 0) _pending[idx] = _pending[idx] with { Status = "Declined" };
        OnChanged?.Invoke();
    }

    public PendingSickLeave? Remove(int id)
    {
        var idx = _pending.FindIndex(x => x.Id == id);
        if (idx < 0) return null;

        var removed = _pending[idx];
        _pending.RemoveAt(idx);

        _sosShifts.RemoveAll(s =>
            s.SickWorkerName.StartsWith(removed.WorkerName, StringComparison.OrdinalIgnoreCase) &&
            new DateTime(s.Year, s.Month, s.Day).Date >= removed.From.Date &&
            new DateTime(s.Year, s.Month, s.Day).Date <= removed.To.Date);

        OnChanged?.Invoke();
        return removed;
    }

    public SosShiftEntry? RemoveSosShift(int id)
    {
        var idx = _sosShifts.FindIndex(x => x.Id == id);
        if (idx < 0) return null;

        var removed = _sosShifts[idx];
        _sosShifts.RemoveAt(idx);
        OnChanged?.Invoke();
        return removed;
    }

    public int NextId() => _nextId++;

    public bool CoversDay(PendingSickLeave leave, int year, int month, int day)
    {
        var date = new DateTime(year, month, day);
        return date.Date >= leave.From.Date && date.Date <= leave.To.Date;
    }
}
