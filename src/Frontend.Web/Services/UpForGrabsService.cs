namespace Frontend.Web.Services;

// One row per uncovered shift slot.
// FromSickLeave: created by a worker submitting sick leave (origin tracking).
// BonusPercent: extra pay advertised on Open Shifts cards. 0 means no bonus.
// Sick-leave entries default to 25; admin can set any value via the bonus modal.
public record GrabbedShift(int Year, int Month, int Day, string Time, string Location, string? WorkerName)
{
    public bool FromSickLeave { get; init; }
    public int BonusPercent { get; init; }
}

// Shared store for shifts that are currently up-for-grabs / uncovered.
// Both Home (calendar) and FreeShifts pages observe and mutate this so the
// UNCOVERED state stays in sync across views.
public class UpForGrabsService
{
    // Lead-time threshold (hours) below which an uncovered shift is auto-SOS.
    public const double SosLeadHours = 48;

    private readonly Dictionary<string, GrabbedShift> _entries = new();

    // Days admin has manually flagged as SOS — every uncovered shift on these
    // days surfaces in the SOS section of Open Shifts even when >48h away.
    private readonly HashSet<string> _manualSosDays = new();

    public event Action? Changed;

    public UpForGrabsService()
    {
        // Demo seed — uncovered shifts visible on /home and /open-shifts regardless of
        // landing page. Mix of late-April and May 2026 so the SOS section shows variety.
        Seed(new GrabbedShift(2026, 5,  4, "8:00-16:00",   "Viru",  "Pille"));    // ≤48h → auto-SOS demo
        Seed(new GrabbedShift(2026, 5,  5, "13:30-21:30",  "Volta", "Mart"));
        Seed(new GrabbedShift(2026, 5,  8, "13:30-21:30",  "Volta", "Maria"));
        Seed(new GrabbedShift(2026, 5, 12, "15:00-21:00",  "Viru",  "Maris"));
        Seed(new GrabbedShift(2026, 5, 15, "12:00-20:00",  "Harju", "Liina"));
        Seed(new GrabbedShift(2026, 5, 22, "13:30-21:30",  "Volta", "Anna"));
        Seed(new GrabbedShift(2026, 5, 27, "8:00-16:00",   "Harju", "Tiina"));
    }

    private void Seed(GrabbedShift g)
        => _entries[MakeKey(g.Year, g.Month, g.Day, g.Time, g.Location)] = g;

    public static string MakeKey(int year, int month, int day, string time, string location)
        => $"{year}-{month}-{day}|{time}|{location}";

    public bool Contains(int year, int month, int day, string time, string location)
        => _entries.ContainsKey(MakeKey(year, month, day, time, location));

    public IReadOnlyCollection<GrabbedShift> All => _entries.Values;

    public int Count => _entries.Count;

    public void Add(GrabbedShift shift)
    {
        var key = MakeKey(shift.Year, shift.Month, shift.Day, shift.Time, shift.Location);
        if (_entries.TryAdd(key, shift)) Changed?.Invoke();
    }

    public bool Remove(int year, int month, int day, string time, string location)
    {
        var removed = _entries.Remove(MakeKey(year, month, day, time, location));
        if (removed)
        {
            // If the last uncovered shift of an admin-flagged SOS day was just claimed,
            // clear the SOS flag too — it has nothing left to escalate.
            if (!DayHasUncovered(year, month, day))
                _manualSosDays.Remove(MakeDayKey(year, month, day));
            Changed?.Invoke();
        }
        return removed;
    }

    private static string MakeDayKey(int year, int month, int day) => $"{year}-{month}-{day}";

    public bool IsDayManualSos(int year, int month, int day)
        => _manualSosDays.Contains(MakeDayKey(year, month, day));

    // Toggle the admin SOS flag for an entire day. Returns true if state actually changed.
    public bool SetDayManualSos(int year, int month, int day, bool isSos)
    {
        var key = MakeDayKey(year, month, day);
        var changed = isSos ? _manualSosDays.Add(key) : _manualSosDays.Remove(key);
        if (changed) Changed?.Invoke();
        return changed;
    }

    public bool DayHasUncovered(int year, int month, int day)
        => _entries.Values.Any(g => g.Year == year && g.Month == month && g.Day == day);

    // Set the bonus percentage on a single uncovered shift (0 = no bonus). Returns true if state changed.
    public bool SetBonus(int year, int month, int day, string time, string location, int bonusPercent)
    {
        var key = MakeKey(year, month, day, time, location);
        if (!_entries.TryGetValue(key, out var existing)) return false;
        var clamped = bonusPercent < 0 ? 0 : bonusPercent;
        if (existing.BonusPercent == clamped) return false;
        _entries[key] = existing with { BonusPercent = clamped };
        Changed?.Invoke();
        return true;
    }

    public static (TimeSpan Start, TimeSpan End)? ParseTime(string time)
    {
        var dash = time.IndexOf('-');
        if (dash <= 0) return null;
        if (!TimeSpan.TryParse(time[..dash].Trim(), out var s)) return null;
        if (!TimeSpan.TryParse(time[(dash + 1)..].Trim(), out var e)) return null;
        if (e <= s) return null;
        return (s, e);
    }

    public static double? HoursUntil(GrabbedShift g)
    {
        var p = ParseTime(g.Time);
        if (p is null) return null;
        var start = new DateTime(g.Year, g.Month, g.Day) + p.Value.Start;
        var diff = (start - DateTime.Now).TotalHours;
        return diff < 0 ? null : diff;
    }

    public static bool IsAutoSos(GrabbedShift g)
    {
        var h = HoursUntil(g);
        return h is not null && h.Value <= SosLeadHours;
    }

    // Combined SOS rule: under the lead-time threshold OR the day was manually flagged by admin.
    public bool IsSos(GrabbedShift g) => IsDayManualSos(g.Year, g.Month, g.Day) || IsAutoSos(g);
}
