using Microsoft.JSInterop;

namespace graafikud.Services;

/// <summary>
/// Manages the active theme ("light" | "dark" | "system") by coordinating with
/// ThemeManager in theme.js, which owns the actual data-theme attribute on
/// &lt;html&gt; and persists the choice to localStorage.
///
/// "system" tracks the OS preference via a matchMedia listener in JS and
/// automatically switches data-theme when the OS preference changes.
/// </summary>
public class ThemeService
{
    private readonly IJSRuntime _js;
    private string _theme = "light";

    public string Theme    => _theme;
    public bool   IsDark   => _theme == "dark";
    public bool   IsSystem => _theme == "system";

    public event Action? OnThemeChanged;

    public ThemeService(IJSRuntime js)
    {
        _js = js;
    }

    /// <summary>
    /// Reads the theme that was applied by the inline IIFE in theme.js
    /// (runs before Blazor) so C# state stays in sync with the DOM.
    /// </summary>
    public async Task InitAsync()
    {
        _theme = await _js.InvokeAsync<string>("ThemeManager.getTheme");
        OnThemeChanged?.Invoke();
    }

    public async Task SetThemeAsync(string theme)
    {
        if (_theme == theme) return;
        _theme = theme;
        await _js.InvokeVoidAsync("ThemeManager.setTheme", theme);
        OnThemeChanged?.Invoke();
    }

    // Kept for ThemeToggle backward-compat — toggles between light and dark only.
    public async Task ToggleAsync()
    {
        var next = _theme == "dark" ? "light" : "dark";
        await SetThemeAsync(next);
    }
}
