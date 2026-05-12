using Frontend.Web.Models;

namespace Frontend.Web.Services.Api;

public interface ICompanyClient
{
    Task<MyBusinessesData> GetMyBusinessesAsync(CancellationToken cancellationToken = default);
    Task<RegistrationTemplate> GetRegistrationTemplateAsync(CancellationToken cancellationToken = default);
    Task<WorkersData> GetWorkersAsync(CancellationToken cancellationToken = default);
    Task<int> CreateCompanyAsync(CreateCompanyRequest request, CancellationToken ct = default);
    Task<List<DbBusinessSummary>> GetMyBusinessesFromDbAsync(CancellationToken ct = default);
    Task<EstablishmentSettings?> GetEstablishmentSettingsAsync(CancellationToken ct = default);
    Task<CompanyInfoUpdate?> GetCompanyInfoAsync(CancellationToken ct = default);
    Task<bool> SaveSchedulingSettingsAsync(EstablishmentSettings settings, CancellationToken ct = default);
    Task<bool> SaveCompanyInfoAsync(CompanyInfoUpdate info, CancellationToken ct = default);
    Task ApproveRequestAsync(int requestId, int adminEmployeeId, CancellationToken ct = default);
    Task DeclineRequestAsync(int requestId, int adminEmployeeId, CancellationToken ct = default);
}
