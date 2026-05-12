using graafikud.Auth;
using graafikud.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;

namespace graafikud;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		var apiBaseUrl = Environment.GetEnvironmentVariable("GRAAFIKUD_API_BASE_URL") ?? "https://localhost:5001";
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddMauiBlazorWebView();
		builder.Services.AddSingleton(new HttpClient { BaseAddress = new Uri(apiBaseUrl.TrimEnd('/')) });

		// Authentication and Authorization
		builder.Services.AddScoped<AuthService>();
		builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
		builder.Services.AddAuthorizationCore();

		// App services
		builder.Services.AddScoped<ThemeService>();
		builder.Services.AddSingleton<SettingsService>();
		builder.Services.AddSingleton<LocalizationService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
