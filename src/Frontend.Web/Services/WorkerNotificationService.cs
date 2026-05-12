using Frontend.Web.Models;
using Frontend.Web.Services.Api;

namespace Frontend.Web.Services;

public sealed class WorkerNotificationService : IDisposable
{
    private sealed record WorkerFreeShiftSosSeed(
        int Id,
        string WorkerName,
        string WorkerInitials,
        string DayLabel,
        string Time,
        string Location);

    public sealed record WorkerDeadlineNotification(
        string Id,
        string Title,
        string Detail,
        bool IsUrgent = false);

    public sealed record WorkerSwapNotification(
        int Id,
        string Requester,
        string RequestedOn,
        string ShiftA,
        string ShiftB);

    public sealed record WorkerSosNotification(
        int Id,
        string WorkerName,
        string WorkerInitials,
        string RequestedOn,
        string ManagerName,
        string DayLabel,
        string Time,
        string Location,
        bool IsUrgent = false);

    private readonly ISchedulingClient _schedulingClient;
    private readonly SickLeaveService _sickLeaveService;
    private readonly HashSet<string> _readIds = [];
    private readonly HashSet<int> _handledSwapIds = [];
    private readonly HashSet<int> _handledSosIds = [];
    private RequestsData? _requests;
    private bool _initialized;

    public event Action? OnChanged;

    private static readonly IReadOnlyList<WorkerSosNotification> FallbackSosRequests =
    [
        new(
            9001,
            "Liis R.",
            "LR",
            "22/04/26",
            "Markus M.",
            "Wednesday, 22 Apr",
            "07:30-13:30",
            "Volta",
            true),
        new(
            9002,
            "Kadri H.",
            "KH",
            "22/04/26",
            "Markus M.",
            "Thursday, 23 Apr",
            "13:30-21:30",
            "Harju")
    ];

    private static readonly IReadOnlyList<WorkerFreeShiftSosSeed> WorkerFreeShiftSosSeeds =
    [
        new(101, "Kreete K.", "KK", "Saturday, 18 Apr", "7:30-13:30", "Volta"),
        new(102, "Kadri H.", "KH", "Wednesday, 22 Apr", "12:00-20:00", "Harju"),
        new(103, "Liis R.", "LR", "Tuesday, 28 Apr", "9:00-17:00", "Viru")
    ];

    public WorkerNotificationService(ISchedulingClient schedulingClient, SickLeaveService sickLeaveService)
    {
        _schedulingClient = schedulingClient;
        _sickLeaveService = sickLeaveService;
        _sickLeaveService.OnChanged += HandleLeaveChanged;
    }

    public IReadOnlyList<WorkerDeadlineNotification> Deadlines => BuildDeadlines();

    public IReadOnlyList<WorkerSwapNotification> ShiftSwaps =>
        (_requests?.NeedsAction ?? [])
            .Where(request => !_handledSwapIds.Contains(request.Id))
            .Select(request => new WorkerSwapNotification(
                request.Id,
                request.Person,
                request.RequestedOn,
                request.FromShift,
                request.ToShift))
            .ToList();

    public IReadOnlyList<WorkerSosNotification> SosRequests
    {
        get
        {
            var liveRequests = _sickLeaveService.SosShifts
            .Where(shift => !_handledSosIds.Contains(shift.Id))
            .Select(shift => new WorkerSosNotification(
                shift.Id,
                shift.SickWorkerName,
                shift.SickWorkerInitials,
                DateTime.Today.ToString("dd/MM/yy"),
                "Markus M.",
                $"{shift.DayOfWeek}, {shift.DayDate}",
                shift.Time,
                shift.Location,
                shift.DayDate == DateTime.Today.ToString("d MMM")))
            .ToList();

            if (liveRequests.Count > 0)
            {
                return liveRequests;
            }

            return FallbackSosRequests
                .Where(request => !_handledSosIds.Contains(request.Id))
                .ToList();
        }
    }

    public int UnreadCount =>
        Deadlines.Count(item => !_readIds.Contains(item.Id))
        + ShiftSwaps.Count(item => !_readIds.Contains(SwapKey(item.Id)))
        + SosRequests.Count(item => !_readIds.Contains(SosKey(item.Id)));

    public int OpenSosShiftCount =>
        WorkerFreeShiftSosSeeds.Count(item => !_handledSosIds.Contains(item.Id))
        + _sickLeaveService.SosShifts.Count(item => !_handledSosIds.Contains(item.Id));

    public bool IsUnread(string id) => !_readIds.Contains(id);

    public async Task InitializeAsync(bool forceRefresh = false, CancellationToken cancellationToken = default)
    {
        if (_initialized && !forceRefresh)
        {
            return;
        }

        _requests = await _schedulingClient.GetRequestsDataAsync(cancellationToken);
        _initialized = true;
        OnChanged?.Invoke();
    }

    public void MarkRead(string id)
    {
        if (_readIds.Add(id))
        {
            OnChanged?.Invoke();
        }
    }

    public void MarkAllRead()
    {
        var changed = false;

        foreach (var item in Deadlines)
        {
            changed |= _readIds.Add(item.Id);
        }

        foreach (var item in ShiftSwaps)
        {
            changed |= _readIds.Add(SwapKey(item.Id));
        }

        foreach (var item in SosRequests)
        {
            changed |= _readIds.Add(SosKey(item.Id));
        }

        if (changed)
        {
            OnChanged?.Invoke();
        }
    }

    public void ConfirmSwap(int id)
    {
        _handledSwapIds.Add(id);
        _readIds.Add(SwapKey(id));
        OnChanged?.Invoke();
    }

    public void RejectSwap(int id)
    {
        _handledSwapIds.Add(id);
        _readIds.Add(SwapKey(id));
        OnChanged?.Invoke();
    }

    public void ConfirmSos(int id)
    {
        _handledSosIds.Add(id);
        _readIds.Add(SosKey(id));
        _sickLeaveService.RemoveSosShift(id);
        OnChanged?.Invoke();
    }

    public void RejectSos(int id)
    {
        _handledSosIds.Add(id);
        _readIds.Add(SosKey(id));
        OnChanged?.Invoke();
    }

    private IReadOnlyList<WorkerDeadlineNotification> BuildDeadlines()
    {
        var today = DateTime.Today;
        var weekdayDeadline = today.AddDays(2);

        return
        [
            new(
                $"deadline-days-off-{today:yyyy-MM}",
                "Days off submission deadline in 2 days",
                $"Workers must submit their days off by {weekdayDeadline:dddd}."),
            new(
                $"deadline-vacation-{today:yyyy-MM}",
                "Vacation submission deadline in 2 days",
                $"Send next month vacation requests before end of day {weekdayDeadline:dddd}.",
                IsUrgent: true)
        ];
    }

    private static string SwapKey(int id) => $"swap-{id}";

    private static string SosKey(int id) => $"sos-{id}";

    private void HandleLeaveChanged() => OnChanged?.Invoke();

    public void Dispose()
    {
        _sickLeaveService.OnChanged -= HandleLeaveChanged;
    }
}
