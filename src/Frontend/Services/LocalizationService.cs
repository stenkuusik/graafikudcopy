namespace graafikud.Services;

/// <summary>
/// Dictionary-based localization service for EN / ET.
/// Inject this as a singleton and subscribe to OnLanguageChanged to re-render components.
///
/// Structure: _strings[(languageCode, key)] = translated string.
/// Falls back to English when a key is missing in the active language.
///
/// To add a new language: add entries to _strings with the new language code and
/// register the language code in the language selector in Settings.razor.
/// </summary>
public class LocalizationService : IDisposable
{
    private readonly SettingsService _settings;

    public event Action? OnLanguageChanged;

    public LocalizationService(SettingsService settings)
    {
        _settings = settings;
        _settings.OnSettingsChanged += HandleSettingsChanged;
    }

    /// <summary>Returns a localized string for the given key.</summary>
    public string this[string key]
        => _strings.TryGetValue((_settings.Language, key), out var value)  ? value
         : _strings.TryGetValue(("en",               key), out var fallback) ? fallback
         : key; // return key itself if completely missing

    private void HandleSettingsChanged() => OnLanguageChanged?.Invoke();

    public void Dispose() => _settings.OnSettingsChanged -= HandleSettingsChanged;

    // -------------------------------------------------------------------------
    // String table — add ET (or any future language) entries alongside EN ones
    // -------------------------------------------------------------------------
    private static readonly Dictionary<(string lang, string key), string> _strings = new()
    {
        // Settings page
        [("en", "settings.title")]              = "Settings",
        [("et", "settings.title")]              = "Seaded",
        [("en", "settings.subtitle")]           = "Manage your preferences",
        [("et", "settings.subtitle")]           = "Halda oma eelistusi",
        [("en", "settings.appearance")]         = "Appearance",
        [("et", "settings.appearance")]         = "Välimus",
        [("en", "settings.theme")]              = "Theme",
        [("et", "settings.theme")]              = "Teema",
        [("en", "settings.theme.light")]        = "Light",
        [("et", "settings.theme.light")]        = "Hele",
        [("en", "settings.theme.dark")]         = "Dark",
        [("et", "settings.theme.dark")]         = "Tume",
        [("en", "settings.theme.system")]       = "System",
        [("et", "settings.theme.system")]       = "Süsteem",
        [("en", "settings.language")]           = "Language",
        [("et", "settings.language")]           = "Keel",
        [("en", "settings.notifications")]      = "Notifications",
        [("et", "settings.notifications")]      = "Teavitused",
        [("en", "settings.emailNotifications")] = "Email notifications",
        [("et", "settings.emailNotifications")] = "E-posti teavitused",
        [("en", "settings.shiftReminders")]     = "Shift reminders",
        [("et", "settings.shiftReminders")]     = "Vahetuse meeldetuletused",

        // Navigation
        [("en", "nav.shifts")]   = "Shifts",
        [("et", "nav.shifts")]   = "Vahetused",
        [("en", "nav.salary")]   = "Salary",
        [("et", "nav.salary")]   = "Palk",
        [("en", "nav.admin")]    = "Admin",
        [("et", "nav.admin")]    = "Admin",
        [("en", "nav.analysis")] = "Analysis",
        [("et", "nav.analysis")] = "Analüüs",
    };
}
