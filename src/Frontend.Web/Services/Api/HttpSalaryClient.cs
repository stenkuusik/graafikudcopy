using System.Net.Http.Headers;
using Frontend.Web.Models;

namespace Frontend.Web.Services.Api
{
    public class HttpSalaryClient : ISalaryClient
    {
        private readonly HttpClient _http;
        private readonly AuthStateService _authState;

        public HttpSalaryClient(HttpClient http, AuthStateService authState)
        {
            _http = http;
            _authState = authState;
        }

        private void SetAuthHeader()
        {
            if (!string.IsNullOrEmpty(_authState.AccessToken))
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _authState.AccessToken);
        }

        public async Task<SalaryBreakdown> GetSalaryBreakdownAsync(int establishmentId, int year, int month, CancellationToken ct = default)
        {
            SetAuthHeader();
            var result = await _http.GetFromJsonAsync<SalaryBreakdown>(
                $"api/payrollcalculator/salary/{establishmentId}/{year}/{month}", ct);
            return result ?? throw new InvalidOperationException("No salary data returned.");
        }
    }
}
