using System.Net.Http.Json;
using Frontend.Web.Models;

namespace Frontend.Web.Services.Api;

public sealed class HttpAttendanceRecordClient(HttpClient http) : IAttendanceRecordClient
{
    private readonly HttpClient _http = http;

    public async Task<AttendanceRecordData> CreateAsync(CreateAttendanceRequest request, CancellationToken ct = default)
    {
        var response = await _http.PostAsJsonAsync("api/AttendanceRecord", request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AttendanceRecordData>(ct))!;
    }

    public async Task<AttendanceRecordData> UpdateAsync(int id, UpdateAttendanceRequest request, CancellationToken ct = default)
    {
        var response = await _http.PutAsJsonAsync($"api/AttendanceRecord/{id}", request, ct);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<AttendanceRecordData>(ct))!;
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var response = await _http.DeleteAsync($"api/AttendanceRecord/{id}", ct);
        response.EnsureSuccessStatusCode();
    }
}
