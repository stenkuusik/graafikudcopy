using System.Net.Http.Json;
using Frontend.Web.Models;

namespace Frontend.Web.Services.Api;

/// <summary>
/// Real implementation of IAdminScheduleClient.
/// Maps shift API responses to the AdminScheduleData shape used by Admin/Home.razor.
/// Save/delete/publish operations call real endpoints.
/// Generate is not yet implemented on the backend — falls through to mock.
/// </summary>
public sealed class HttpAdminScheduleClient : IAdminScheduleClient
{
    private readonly HttpClient _http;
    private readonly AuthStateService _authState;

    public HttpAdminScheduleClient(HttpClient http, AuthStateService authState)
    {
        _http = http;
        _authState = authState;
    }

    public async Task<AdminScheduleData> GetScheduleAsync(int year, int month, CancellationToken ct = default)
    {
        var establishmentId = _authState.SelectedEstablishmentId;
        if (!establishmentId.HasValue)
            return EmptySchedule(year, month);

        var from = new DateTime(year, month, 1);
        var to = from.AddMonths(1).AddSeconds(-1);

        List<ApiShiftDto> shifts = [];
        List<ApiEmployee> employees = [];

        try
        {
            var shiftTask = _http.GetFromJsonAsync<List<ApiShiftDto>>(
                $"api/shifts?establishmentId={establishmentId}&from={from:O}&to={to:O}", ct);
            var empTask = _http.GetFromJsonAsync<List<ApiEmployee>>(
                $"api/establishments/{establishmentId}/employees", ct);

            await Task.WhenAll(shiftTask, empTask);

            shifts = shiftTask.Result ?? [];
            employees = empTask.Result ?? [];
        }
        catch { /* return empty on failure */ }

        var daysInMonth = DateTime.DaysInMonth(year, month);
        var today = DateTime.Today;

        var days = Enumerable.Range(1, daysInMonth).Select(d =>
        {
            var date = new DateTime(year, month, d);
            var dayShifts = shifts
                .Where(s => s.StartTime.Date == date.Date)
                .Select(s =>
                {
                    var initials = string.IsNullOrEmpty(s.EmployeeFullName) ? "?" :
                        string.Concat(s.EmployeeFullName.Split(' ')
                            .Where(p => p.Length > 0)
                            .Select(p => p[0]));
                    return new AdminShift(
                        Id: s.Id,
                        EmployeeName: s.EmployeeFullName ?? "Unassigned",
                        Initials: initials,
                        StartTime: s.StartTime.ToString("HH:mm"),
                        EndTime: s.EndTime.ToString("HH:mm"),
                        Location: _authState.EstablishmentName ?? string.Empty,
                        Role: s.ShiftRole ?? string.Empty);
                })
                .ToList();

            return new AdminDayData(
                DayNumber: d,
                DayName: date.ToString("ddd"),
                IsToday: date.Date == today,
                Shifts: dayShifts);
        }).ToList();

        var workerNames = employees.Select(e => e.FullName).ToList();
        var locationNames = new List<string> { _authState.EstablishmentName ?? string.Empty };

        return new AdminScheduleData(
            Schedule: null,   // schedule publish metadata not yet tracked — future work
            Days: days,
            Workers: workerNames,
            Locations: locationNames);
    }

    public async Task<AdminScheduleData> SaveShiftAsync(int scheduleId, AdminShiftEdit edit, CancellationToken ct = default)
    {
        var establishmentId = _authState.SelectedEstablishmentId;
        if (!establishmentId.HasValue) return EmptySchedule(DateTime.Now.Year, DateTime.Now.Month);

        var now = DateTime.Now;
        if (edit.Id.HasValue)
        {
            // Update existing shift
            var start = ParseShiftDateTime(now.Year, now.Month, edit.DayNumber, edit.Start);
            var end = ParseShiftDateTime(now.Year, now.Month, edit.DayNumber, edit.End);

            await _http.PutAsJsonAsync($"api/shifts/{edit.Id}", new
            {
                StartTime = start,
                EndTime = end,
                ShiftRole = edit.Role,
                Area = edit.Location,
                ManagerNote = edit.Note
            }, ct);
        }
        else
        {
            // Create new shift
            var start = ParseShiftDateTime(now.Year, now.Month, edit.DayNumber, edit.Start);
            var end = ParseShiftDateTime(now.Year, now.Month, edit.DayNumber, edit.End);

            await _http.PostAsJsonAsync("api/shifts", new
            {
                EstablishmentId = establishmentId,
                StartTime = start,
                EndTime = end,
                ShiftRole = edit.Role,
                Area = edit.Location,
                ManagerNote = edit.Note,
                PayMultiplier = 1.0m
            }, ct);
        }

        return await GetScheduleAsync(now.Year, now.Month, ct);
    }

    public async Task<AdminScheduleData> DeleteShiftAsync(int scheduleId, int shiftId, CancellationToken ct = default)
    {
        await _http.DeleteAsync($"api/shifts/{shiftId}", ct);
        var now = DateTime.Now;
        return await GetScheduleAsync(now.Year, now.Month, ct);
    }

    public async Task<AdminScheduleData> PublishScheduleAsync(int scheduleId, CancellationToken ct = default)
    {
        await _http.PutAsync($"api/shifts/{scheduleId}/publish", null, ct);
        var now = DateTime.Now;
        return await GetScheduleAsync(now.Year, now.Month, ct);
    }

    public async Task<AdminScheduleData> GenerateScheduleAsync(int year, int month, CancellationToken ct = default)
    {
        var establishmentId = _authState.SelectedEstablishmentId;
        if (!establishmentId.HasValue) return EmptySchedule(year, month);

        var response = await _http.PostAsJsonAsync("api/shifts/generate", new
        {
            EstablishmentId = establishmentId.Value,
            Year = year,
            Month = month
        }, ct);

        if (!response.IsSuccessStatusCode)
            return await GetScheduleAsync(year, month, ct);

        return await GetScheduleAsync(year, month, ct);
    }

    public async Task<AdminScheduleData> DiscardDraftAsync(int scheduleId, CancellationToken ct = default)
    {
        var now = DateTime.Now;
        var establishmentId = _authState.SelectedEstablishmentId;
        if (establishmentId.HasValue)
        {
            await _http.DeleteAsync(
                $"api/shifts/draft?establishmentId={establishmentId}&year={now.Year}&month={now.Month}", ct);
        }
        return await GetScheduleAsync(now.Year, now.Month, ct);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static AdminScheduleData EmptySchedule(int year, int month)
    {
        var daysInMonth = DateTime.DaysInMonth(year, month);
        var today = DateTime.Today;
        var days = Enumerable.Range(1, daysInMonth)
            .Select(d => new AdminDayData(d, new DateTime(year, month, d).ToString("ddd"), new DateTime(year, month, d).Date == today, []))
            .ToList();
        return new AdminScheduleData(null, days, [], []);
    }

    private static DateTime ParseShiftDateTime(int year, int month, int day, string time)
    {
        if (TimeOnly.TryParse(time, out var t))
            return new DateTime(year, month, day, t.Hour, t.Minute, 0);
        return new DateTime(year, month, day, 9, 0, 0);
    }

    // ── Internal API shapes ───────────────────────────────────────────────

    private sealed class ApiShiftDto
    {
        public int Id { get; set; }
        public int? EmployeeId { get; set; }
        public string? EmployeeFullName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int? UnpaidBreakMinutes { get; set; }
        public string? ShiftRole { get; set; }
        public string? Area { get; set; }
        public bool IsPublished { get; set; }
    }

    private sealed class ApiEmployee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
    }
}
