using Microsoft.Maui.Storage;

namespace graafikud.Services;

/// <summary>
/// Persists user preferences (language, notification toggles) via MAUI Preferences.
/// Theme is persisted separately by ThemeService via JS localStorage so the CSS
/// data-theme attribute can be applied before the first Blazor render.
/// </summary>
public class SettingsService
{
    private const string KeyLanguage           = "settings_language";
    private const string KeyEmailNotifications = "settings_email_notifications";
    private const string KeyShiftReminders     = "settings_shift_reminders";

    public string Language           { get; private set; }
    public bool   EmailNotifications { get; private set; }
    public bool   ShiftReminders     { get; private set; }

    public event Action? OnSettingsChanged;

    public SettingsService()
    {
        Language           = Preferences.Default.Get(KeyLanguage,           "en");
        EmailNotifications = Preferences.Default.Get(KeyEmailNotifications, true);
        ShiftReminders     = Preferences.Default.Get(KeyShiftReminders,     true);
    }

    public void SetLanguage(string language)
    {
        if (Language == language) return;
        Language = language;
        Preferences.Default.Set(KeyLanguage, language);
        OnSettingsChanged?.Invoke();
    }

    public void SetEmailNotifications(bool value)
    {
        EmailNotifications = value;
        Preferences.Default.Set(KeyEmailNotifications, value);
        OnSettingsChanged?.Invoke();
    }

    public void SetShiftReminders(bool value)
    {
        ShiftReminders = value;
        Preferences.Default.Set(KeyShiftReminders, value);
        OnSettingsChanged?.Invoke();
    }
}
