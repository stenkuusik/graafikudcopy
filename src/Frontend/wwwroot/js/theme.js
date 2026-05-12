// ============================================================
// ThemeManager — theme persistence + system-preference support
//
// The IIFE at the bottom runs before Blazor initialises to
// apply the saved theme immediately and prevent a flash.
// ============================================================

window.ThemeManager = {

    /** Read saved preference and start watching the system theme. */
    init: function () {
        const saved = this.getTheme();
        this._apply(saved);
        this._watchSystem();
        return saved;
    },

    /** Called from C# ThemeService.SetThemeAsync */
    setTheme: function (theme) {
        localStorage.setItem('graafikud-theme', theme);
        this._apply(theme);
    },

    getTheme: function () {
        return localStorage.getItem('graafikud-theme') || 'light';
    },

    // ---- private helpers ----

    /** Apply a theme value to the DOM.
     *  'system' resolves to 'light' or 'dark' based on OS preference. */
    _apply: function (theme) {
        let resolved = theme;
        if (theme === 'system') {
            resolved = window.matchMedia('(prefers-color-scheme: dark)').matches
                ? 'dark' : 'light';
        }
        document.documentElement.setAttribute('data-theme', resolved);
    },

    /** When theme is 'system', update data-theme if the OS preference changes. */
    _watchSystem: function () {
        window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => {
            if (this.getTheme() === 'system') {
                this._apply('system');
            }
        });
    }
};

// Apply saved theme BEFORE the first Blazor paint to avoid a light-flash.
(function () {
    const saved = localStorage.getItem('graafikud-theme') || 'light';
    if (saved === 'system') {
        const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
        document.documentElement.setAttribute('data-theme', prefersDark ? 'dark' : 'light');
    } else {
        document.documentElement.setAttribute('data-theme', saved);
    }
}());
