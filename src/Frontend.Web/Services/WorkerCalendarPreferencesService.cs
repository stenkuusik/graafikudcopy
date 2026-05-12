using System.Text.Json;
using Microsoft.JSInterop;

namespace Frontend.Web.Services;

public sealed class WorkerCalendarPreferencesService
{
    private const string StoragePrefix = "worker-calendar-preferences";
    private readonly IJSRuntime _jsRuntime;

    public WorkerCalendarPreferencesService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public static IReadOnlyList<CalendarColorOption> Palette { get; } =
    [
        new("Tomato Red", "#D93025"),
        new("Tangerine", "#F4511E"),
        new("Amber", "#F6BF26"),
        new("Leaf Green", "#0B8043"),
        new("Teal", "#039D8F"),
        new("Sky Blue", "#1A73E8"),
        new("Indigo", "#3F51B5"),
        new("Orchid", "#8E24AA")
    ];

    public async Task<WorkerCalendarPreferences> LoadAsync(string workerKey)
    {
        try
        {
            var json = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", StorageKey(workerKey));
            if (string.IsNullOrWhiteSpace(json))
                return WorkerCalendarPreferences.Default;

            return JsonSerializer.Deserialize<WorkerCalendarPreferences>(json) ?? WorkerCalendarPreferences.Default;
        }
        catch
        {
            return WorkerCalendarPreferences.Default;
        }
    }

    public async Task SaveAsync(string workerKey, WorkerCalendarPreferences preferences)
    {
        var json = JsonSerializer.Serialize(preferences);
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", StorageKey(workerKey), json);
    }

    private static string StorageKey(string workerKey) => $"{StoragePrefix}:{workerKey}";
}

public sealed record WorkerCalendarPreferences(
    string MyShiftColor,
    string CoworkerShiftColor,
    string VacationColor,
    string SickLeaveColor,
    string DayOffColor,
    int VisibleShiftLimit = 0)
{
    public static WorkerCalendarPreferences Default { get; } = new(
        MyShiftColor: "#2D5A3D",
        CoworkerShiftColor: "#6B9E7E",
        VacationColor: "#3A7A52",
        SickLeaveColor: "#147FC2",
        DayOffColor: "#6B5B95",
        VisibleShiftLimit: 0);
}

public sealed record CalendarColorOption(string Label, string Hex);
