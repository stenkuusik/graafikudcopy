namespace Frontend.Web.Services;

public sealed class DisplayPreferenceService
{
    public string CellDensity   { get; private set; } = "comfortable"; // "compact" | "comfortable" | "spacious"
    public int    MaxShifts     { get; private set; } = 0;             // 0 = show all
    public string WeekStart     { get; private set; } = "mon";         // "mon" | "sun"
    public string DefaultView   { get; private set; } = "month";       // "month" | "week"
    public bool   ShowVacations  { get; private set; } = true;
    public bool   ShowSickLeaves { get; private set; } = true;
    public bool   ShowDaysOff    { get; private set; } = true;
    public bool   ShowHolidays   { get; private set; } = true;
    public bool   ShowOutOfMonth { get; private set; } = true;

    public event Action? OnChange;

    public void Set(
        string? density = null,
        int? maxShifts = null,
        string? weekStart = null,
        string? defaultView = null,
        bool? showVacations = null,
        bool? showSickLeaves = null,
        bool? showDaysOff = null,
        bool? showHolidays = null,
        bool? showOutOfMonth = null)
    {
        if (density        is not null) CellDensity     = density;
        if (maxShifts      is not null) MaxShifts       = maxShifts.Value;
        if (weekStart      is not null) WeekStart       = weekStart;
        if (defaultView    is not null) DefaultView     = defaultView;
        if (showVacations  is not null) ShowVacations   = showVacations.Value;
        if (showSickLeaves is not null) ShowSickLeaves  = showSickLeaves.Value;
        if (showDaysOff    is not null) ShowDaysOff     = showDaysOff.Value;
        if (showHolidays   is not null) ShowHolidays    = showHolidays.Value;
        if (showOutOfMonth is not null) ShowOutOfMonth  = showOutOfMonth.Value;
        OnChange?.Invoke();
    }

    public string CellMinHeight => CellDensity switch
    {
        "compact"  => "4.5rem",
        "spacious" => "8rem",
        _          => "6rem",
    };
}
