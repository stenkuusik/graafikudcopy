namespace Frontend.Web.Services;

/// <summary>
/// Holds the current user's JWT tokens and selected establishment context
/// for one Blazor Server circuit (scoped lifetime).
/// </summary>
public sealed class AuthStateService
{
    // ── Auth tokens ───────────────────────────────────────────────────────
    public string? AccessToken { get; private set; }
    public string? RefreshToken { get; private set; }
    public string? FullName { get; private set; }
    public string FirstName => FullName?.Split(' ').FirstOrDefault() ?? string.Empty;
    public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken);

    // ── Selected establishment context (set after user picks a company) ───
    public int? SelectedEstablishmentId { get; private set; }
    public int? SelectedEmployeeId { get; private set; }
    public string? UserRole { get; private set; }   // "Owner" | "Manager" | "Employee"
    public string? EstablishmentName { get; private set; }
    public bool HasEstablishment => SelectedEstablishmentId.HasValue;

    public event Action? OnChange;

    public void SetTokens(string accessToken, string refreshToken, string? fullName = null)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        FullName = fullName;
        OnChange?.Invoke();
    }

    public void SetEstablishment(int establishmentId, int employeeId, string role, string name)
    {
        SelectedEstablishmentId = establishmentId;
        SelectedEmployeeId = employeeId;
        UserRole = role;
        EstablishmentName = name;
        OnChange?.Invoke();
    }

    public void Clear()
    {
        AccessToken = null;
        RefreshToken = null;
        FullName = null;
        SelectedEstablishmentId = null;
        SelectedEmployeeId = null;
        UserRole = null;
        EstablishmentName = null;
        OnChange?.Invoke();
    }
}
