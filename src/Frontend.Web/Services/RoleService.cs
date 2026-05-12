namespace Frontend.Web.Services;

public sealed class RoleService
{
    public bool IsAdmin { get; private set; } = true;
    public string CurrentRole { get; private set; } = "Owner";
    public string CurrentCompany { get; private set; } = "Volta Caffeine";
    public int CurrentEstablishmentId { get; private set; }

    public event Action? OnChange;

    public void SetRole(string role, string company, int establishmentId = 0)
    {
        CurrentRole = role;
        CurrentCompany = company;
        CurrentEstablishmentId = establishmentId;
        IsAdmin = role is "Owner" or "Manager" or "Scheduler";
        OnChange?.Invoke();
    }
}
