using Frontend.Web.Models;

namespace Frontend.Web.Services.Api
{
    public interface ISalaryClient
    {
        Task<SalaryBreakdown> GetSalaryBreakdownAsync(int establishmentId, int year, int month, CancellationToken ct = default);
    }
}