using Frontend.Web.Models;

namespace Frontend.Web.Services.Api;

public interface ISchedulingClient
{
    Task<HomeData> GetHomeDataAsync(CancellationToken cancellationToken = default);
    Task<HomeData> GetHomeDataAsync(int year, int month, CancellationToken cancellationToken = default);
    Task<RequestsData> GetRequestsDataAsync(CancellationToken cancellationToken = default);
    Task<AvailabilityData> GetAvailabilityDataAsync(CancellationToken cancellationToken = default);
    Task<SalaryBreakdown> GetSalaryBreakdownAsync(CancellationToken cancellationToken = default);
    Task<AnalysisData> GetAnalysisDataAsync(CancellationToken cancellationToken = default);
}
