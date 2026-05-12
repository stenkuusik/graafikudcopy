using System.Net.Http.Json;
using Frontend.Web.Models;

namespace Frontend.Web.Services.Api;

/// <summary>
/// Real implementation of ISchedulingClient.
/// Calls the backend shifts and establishments APIs to build scheduling data.
/// Non-shift pages (requests, availability, salary, analysis) still fall through to the mock.
/// </summary>
public sealed class HttpSchedulingClient : ISchedulingClient
{
    private readonly HttpClient _http;
    private readonly AuthStateService _authState;

    public HttpSchedulingClient(HttpClient http, AuthStateService authState)
    {
        _http = http;
        _authState = authState;
    }

    public Task<HomeData> GetHomeDataAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.Now;
        return GetHomeDataAsync(now.Year, now.Month, cancellationToken);
    }

    public async Task<HomeData> GetHomeDataAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        var establishmentId = _authState.SelectedEstablishmentId;
        var from = new DateTime(year, month, 1);
        var to = from.AddMonths(1).AddSeconds(-1);

        var monthLabel = from.ToString("MMMM yyyy");

        // ── Fetch employees for the sidebar filter ────────────────────────
        var employees = new List<ApiEmployee>();
        var locations = new List<CafeLocation>();

        if (establishmentId.HasValue)
        {
            try
            {
                var empResponse = await _http.GetFromJsonAsync<List<ApiEmployee>>(
                    $"api/establishments/{establishmentId}/employees", cancellationToken);
                if (empResponse != null) employees = empResponse;

                locations = [new CafeLocation(
                    establishmentId.Value.ToString(),
                    _authState.EstablishmentName ?? "My Company",
                    true)];
            }
            catch { /* fall through with empty lists */ }
        }

        // ── Fetch shifts ──────────────────────────────────────────────────
        var shifts = new List<ApiShiftDto>();

        if (establishmentId.HasValue)
        {
            try
            {
                var isAdmin = _authState.UserRole is "Owner" or "Manager";
                var url = isAdmin
                    ? $"api/shifts?establishmentId={establishmentId}&from={from:O}&to={to:O}"
                    : $"api/shifts/my?establishmentId={establishmentId}&from={from:O}&to={to:O}";

                var shiftResponse = await _http.GetFromJsonAsync<List<ApiShiftDto>>(url, cancellationToken);
                if (shiftResponse != null) shifts = shiftResponse;
            }
            catch { /* fall through with empty shifts */ }
        }

        // ── Build calendar days ───────────────────────────────────────────
        var daysInMonth = DateTime.DaysInMonth(year, month);
        var today = DateTime.Today;
        var days = new List<CalendarDay>();

        for (var d = 1; d <= daysInMonth; d++)
        {
            var date = new DateTime(year, month, d);
            var dayShifts = shifts
                .Where(s => s.StartTime.Date == date.Date)
                .Select(s =>
                {
                    return new ShiftAssignment(
                        Employee: s.EmployeeFullName ?? "Unassigned",
                        Time: $"{s.StartTime:HH:mm}–{s.EndTime:HH:mm}",
                        Location: _authState.EstablishmentName ?? string.Empty,
                        ShiftType: s.ShiftRole ?? string.Empty,
                        IsCurrentUser: s.EmployeeId == _authState.SelectedEmployeeId,
                        ShiftId: s.Id,
                        AttendanceRecordId: s.AttendanceRecord?.Id,
                        PlannedStart: s.StartTime,
                        PlannedEnd: s.EndTime);
                })
                .ToList();

            var earned = shifts
                .Where(s => s.StartTime.Date == date.Date && s.EmployeeId == _authState.SelectedEmployeeId)
                .Sum(s => (decimal)(s.EndTime - s.StartTime).TotalHours - (s.UnpaidBreakMinutes ?? 0) / 60m);

            days.Add(new CalendarDay(d, earned, dayShifts, date.Date == today));
        }

        // ── Monthly summary ───────────────────────────────────────────────
        var myShifts = shifts.Where(s => s.EmployeeId == _authState.SelectedEmployeeId).ToList();
        var myHours = myShifts.Sum(s =>
            (decimal)(s.EndTime - s.StartTime).TotalHours - (s.UnpaidBreakMinutes ?? 0) / 60m);

        // ── Payroll (for hourly rate + earnings) ──────────────────────────
        decimal hourlyRate = 0;
        decimal myEarnings = 0;
        var employeeId = _authState.SelectedEmployeeId;
        if (employeeId.HasValue)
        {
            try
            {
                var payroll = await _http.GetFromJsonAsync<ApiPayrollItems>(
                    $"api/payroll/employee/{employeeId}/items", cancellationToken);
                if (payroll is not null)
                {
                    if (payroll.SalaryType == "Hourly")
                    {
                        hourlyRate = payroll.BaseSalary;
                        myEarnings = Math.Round(myHours * hourlyRate, 2);
                    }
                    else
                    {
                        myEarnings = payroll.BaseSalary;
                    }
                }
            }
            catch { /* leave at 0 */ }
        }

        var managers = employees
            .Where(e => e.JobTitle is "Owner" or "Manager")
            .Select(e => new TeamMember(e.FullName, e.JobTitle, e.Initials, _authState.EstablishmentName ?? string.Empty))
            .ToList();

        var workers = employees
            .Where(e => e.JobTitle is not "Owner" and not "Manager")
            .Select(e => new TeamMember(e.FullName, e.JobTitle, e.Initials, _authState.EstablishmentName ?? string.Empty))
            .ToList();

        var filters = new List<CalendarFilter>
        {
            new("vacations", "Vacations", true),
            new("sick", "Sick leaves", true),
            new("days-off", "Days off", false)
        };

        return new HomeData(
            MonthLabel: monthLabel,
            HourlyRate: hourlyRate,
            MyHours: myHours,
            MyEarnings: myEarnings,
            Filters: filters,
            Locations: locations,
            Managers: managers,
            TeamMembers: workers,
            Days: days,
            SchedulePublishedAt: null);
    }

    public async Task<RequestsData> GetRequestsDataAsync(CancellationToken cancellationToken = default)
    {
        var employeeId = _authState.SelectedEmployeeId;
        var establishmentId = _authState.SelectedEstablishmentId;
        var isAdmin = _authState.UserRole is "Owner" or "Manager";

        var requests = new List<ApiRequestDto>();
        try
        {
            if (isAdmin && establishmentId.HasValue)
            {
                var r = await _http.GetFromJsonAsync<List<ApiRequestDto>>(
                    $"api/requests?establishmentId={establishmentId}", cancellationToken);
                if (r != null) requests = r;
            }
            else if (employeeId.HasValue)
            {
                var r = await _http.GetFromJsonAsync<List<ApiRequestDto>>(
                    $"api/requests/my?employeeId={employeeId}", cancellationToken);
                if (r != null) requests = r;
            }
        }
        catch { /* fall through */ }

        static string FormatDateRange(ApiRequestDto r)
        {
            if (r.StartDateTime is null) return string.Empty;
            var start = r.StartDateTime.Value.ToString("d MMM");
            return r.EndDateTime.HasValue && r.EndDateTime.Value.Date != r.StartDateTime.Value.Date
                ? $"{start} – {r.EndDateTime.Value:d MMM}"
                : start;
        }

        static string FormatShiftTime(ApiRequestDto r) =>
            r.StartDateTime.HasValue ? $"{r.StartDateTime.Value:d MMM HH:mm}" : string.Empty;

        var submitted = requests
            .Where(r => r.Status == "Pending" && !isAdmin)
            .Select(r => new SwapRequest(r.Id, string.Empty, FormatShiftTime(r), string.Empty, r.Status, r.CreatedAt.ToString("d MMM")))
            .ToList();

        var adminQueue = requests
            .Where(r => r.Status == "Pending")
            .Select(r => new SwapRequest(r.Id, string.Empty, FormatShiftTime(r), string.Empty, r.Status, r.CreatedAt.ToString("d MMM")))
            .ToList();

        var history = requests
            .Where(r => r.Status != "Pending")
            .Select(r => new SwapHistoryItem(FormatShiftTime(r), string.Empty, r.Status, null, r.CreatedAt.ToString("d MMM")))
            .ToList();

        return new RequestsData([], submitted, adminQueue, history);
    }

    public async Task<AvailabilityData> GetAvailabilityDataAsync(CancellationToken cancellationToken = default)
    {
        var shortcuts = new List<AvailabilityShortcut>
        {
            new("Sick Leave", "Submit illness notification", "lilac"),
            new("Vacation", "Request time off", "primary"),
            new("Days Off", "Available now", "primary")
        };

        var employeeId = _authState.SelectedEmployeeId;
        if (!employeeId.HasValue)
            return new AvailabilityData(false, shortcuts, [], [], []);

        var requests = new List<ApiRequestDto>();
        try
        {
            var r = await _http.GetFromJsonAsync<List<ApiRequestDto>>(
                $"api/requests/my?employeeId={employeeId}", cancellationToken);
            if (r != null) requests = r;
        }
        catch { /* fall through */ }

        var leaveTypes = new HashSet<string> { "TimeOff", "SickLeave", "StudyLeave", "DayOff" };

        static string FormatDateRange(ApiRequestDto r)
        {
            if (r.StartDateTime is null) return string.Empty;
            var start = r.StartDateTime.Value.ToString("d MMM");
            return r.EndDateTime.HasValue && r.EndDateTime.Value.Date != r.StartDateTime.Value.Date
                ? $"{start} – {r.EndDateTime.Value:d MMM}"
                : start;
        }

        var pending = requests
            .Where(r => leaveTypes.Contains(r.Type) && r.Status == "Pending")
            .Select(r => new AvailabilityItem(r.Id, r.Type, FormatDateRange(r), r.Status))
            .ToList();

        var accepted = requests
            .Where(r => leaveTypes.Contains(r.Type) && r.Status == "Approved")
            .Select(r => new AvailabilityItem(r.Id, r.Type, FormatDateRange(r), r.Status,
                IsEducationalLeave: r.Type == "StudyLeave"))
            .ToList();

        return new AvailabilityData(false, shortcuts, pending, accepted, []);
    }

    public async Task<SalaryBreakdown> GetSalaryBreakdownAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.Now;
        var monthLabel = now.ToString("MMMM yyyy");
        var employeeId = _authState.SelectedEmployeeId;

        if (!employeeId.HasValue)
            return EmptySalary(monthLabel);

        ApiPayrollItems? payroll = null;
        List<ApiShiftDto> shifts = [];

        try
        {
            var payrollTask = _http.GetFromJsonAsync<ApiPayrollItems>(
                $"api/payroll/employee/{employeeId}/items", cancellationToken);

            var from = new DateTime(now.Year, now.Month, 1);
            var to = from.AddMonths(1).AddSeconds(-1);
            var shiftTask = _http.GetFromJsonAsync<List<ApiShiftDto>>(
                $"api/shifts/my?establishmentId={_authState.SelectedEstablishmentId}&from={from:O}&to={to:O}", cancellationToken);

            await Task.WhenAll(payrollTask, shiftTask);
            payroll = payrollTask.Result;
            shifts = shiftTask.Result ?? [];
        }
        catch { /* fall through */ }

        if (payroll is null)
            return EmptySalary(monthLabel);

        var hoursWorked = (int)shifts.Sum(s =>
            (s.EndTime - s.StartTime).TotalHours - (s.UnpaidBreakMinutes ?? 0) / 60.0);
        var daysWorked = shifts.Select(s => s.StartTime.Date).Distinct().Count();

        var gross = payroll.SalaryType == "Hourly"
            ? hoursWorked * payroll.BaseSalary
            : payroll.BaseSalary;

        var pensionII = payroll.HasJoinedPensionIIFund
            ? Math.Round(gross * payroll.PensionIIFundRate / 100, 2)
            : 0m;

        var taxableIncome = Math.Max(0, gross - payroll.TaxFreeAmount - pensionII);
        var incomeTax = Math.Round(taxableIncome * payroll.TaxRate / 100, 2);
        var net = gross - pensionII - incomeTax;

        var lines = new List<SalaryLine>
        {
            new("Gross salary", gross),
        };
        if (pensionII > 0)
            lines.Add(new("Pension II fund", -pensionII, "muted"));
        if (payroll.TaxFreeAmount > 0)
            lines.Add(new($"Tax-free allowance", payroll.TaxFreeAmount, "muted"));
        lines.Add(new("Income tax", -incomeTax, "muted"));
        lines.Add(new("Net salary", net, "primary"));

        var insights = new List<SalaryInsight>();
        if (payroll.SalaryType == "Hourly")
            insights.Add(new("Hourly rate", $"{payroll.BaseSalary:F2} €/h · {hoursWorked}h worked this month"));
        if (payroll.HasJoinedPensionIIFund)
            insights.Add(new("Pension II", $"{payroll.PensionIIFundRate}% deducted ({pensionII:F2} €)"));

        return new SalaryBreakdown(
            Month: monthLabel,
            TaxRate: payroll.TaxRate / 100,
            NetSalary: net,
            HoursWorked: hoursWorked,
            OvertimeHours: 0,
            VacationDaysUsed: 0,
            SickDaysUsed: 0,
            StudyLeaveDaysUsed: 0,
            DaysWorked: daysWorked,
            NightShiftHours: 0,
            VacationDailyRate: 0,
            SickDailyRate: 0,
            HealthInsuranceSickPay: 0,
            Lines: lines,
            Insights: insights);
    }

    public async Task<AnalysisData> GetAnalysisDataAsync(CancellationToken cancellationToken = default)
    {
        var employeeId = _authState.SelectedEmployeeId;
        var establishmentId = _authState.SelectedEstablishmentId;
        if (!employeeId.HasValue || !establishmentId.HasValue)
            return new AnalysisData([], [], [], []);

        var now = DateTime.Now;
        var yearStart = new DateTime(now.Year, 1, 1);
        var yearEnd = new DateTime(now.Year, 12, 31, 23, 59, 59);

        var shifts = new List<ApiShiftDto>();
        var requests = new List<ApiRequestDto>();
        try
        {
            var shiftTask = _http.GetFromJsonAsync<List<ApiShiftDto>>(
                $"api/shifts/my?establishmentId={establishmentId}&from={yearStart:O}&to={yearEnd:O}", cancellationToken);
            var reqTask = _http.GetFromJsonAsync<List<ApiRequestDto>>(
                $"api/requests/my?employeeId={employeeId}", cancellationToken);
            await Task.WhenAll(shiftTask, reqTask);
            shifts = shiftTask.Result ?? [];
            requests = reqTask.Result ?? [];
        }
        catch { /* fall through */ }

        // Monthly hours breakdown
        var byMonth = shifts
            .GroupBy(s => s.StartTime.Month)
            .ToDictionary(g => g.Key, g => (int)g.Sum(s =>
                (s.EndTime - s.StartTime).TotalHours - (s.UnpaidBreakMinutes ?? 0) / 60.0));

        var monthlyHours = Enumerable.Range(1, 12)
            .Select(m => new MonthHours(
                new DateTime(now.Year, m, 1).ToString("MMM"),
                byMonth.GetValueOrDefault(m, 0),
                0, 0))
            .ToList();

        // This month hours
        var thisMonthHours = byMonth.GetValueOrDefault(now.Month, 0);
        var avgHours = byMonth.Values.Count > 0
            ? (int)byMonth.Values.Average()
            : 0;

        var metrics = new List<AnalysisMetric>
        {
            new("Hours this month", $"{thisMonthHours}h", $"Avg {avgHours}h/month this year"),
            new("Total shifts", shifts.Count.ToString(), $"{now.Year}"),
        };

        // Vacation used (approved TimeOff requests)
        var vacationDays = requests
            .Where(r => r.Type is "TimeOff" or "DayOff" && r.Status == "Approved")
            .Sum(r => r.StartDateTime.HasValue && r.EndDateTime.HasValue
                ? (r.EndDateTime.Value - r.StartDateTime.Value).Days + 1
                : 1);

        var sickDays = requests
            .Where(r => r.Type == "SickLeave" && r.Status == "Approved")
            .Sum(r => r.StartDateTime.HasValue && r.EndDateTime.HasValue
                ? (r.EndDateTime.Value - r.StartDateTime.Value).Days + 1
                : 1);

        var leaveBalance = new List<ChartSlice>
        {
            new("Vacation used", vacationDays),
            new("Sick leave", sickDays, "lilac"),
        };

        // Shifts by location this month
        var shiftLocations = shifts
            .Where(s => s.StartTime.Month == now.Month)
            .GroupBy(s => _authState.EstablishmentName ?? "My Company")
            .Select(g => new ChartSlice(g.Key, g.Count()))
            .ToList();

        return new AnalysisData(metrics, monthlyHours, leaveBalance, shiftLocations);
    }

    // ── Helpers ──────────────────────────────────────────────────────────

    private static SalaryBreakdown EmptySalary(string monthLabel) =>
        new(monthLabel, 0.22m, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, [], []);

    // ── Internal API response shapes ─────────────────────────────────────

    private sealed class ApiEmployee
    {
        public int Id { get; set; }
        public string? AppUserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    private sealed class ApiShiftDto
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public int? EmployeeId { get; set; }
        public string? EmployeeFullName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int? UnpaidBreakMinutes { get; set; }
        public string? ShiftRole { get; set; }
        public string? Area { get; set; }
        public bool IsPublished { get; set; }
        public string? Status { get; set; }
        public ApiAttendanceRecord? AttendanceRecord { get; set; }
    }

    private sealed class ApiAttendanceRecord
    {
        public int Id { get; set; }
        public int ShiftId { get; set; }
        public DateTime ClockInTime { get; set; }
        public DateTime ClockOutTime { get; set; }
        public int BreakTimeMinutes { get; set; }
        public string ArrivalTime { get; set; } = string.Empty;
        public decimal HourlyRateSnapshot { get; set; }
    }

    private sealed class ApiRequestDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
        public string? Reason { get; set; }
    }

    private sealed class ApiPayrollItems
    {
        public decimal BaseSalary { get; set; }
        public string SalaryType { get; set; } = string.Empty;
        public decimal TaxRate { get; set; }
        public decimal TaxFreeAmount { get; set; }
        public bool HasJoinedPensionIIFund { get; set; }
        public decimal PensionIIFundRate { get; set; }
    }
}
