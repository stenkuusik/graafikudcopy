using Frontend.Web.Components;
using Frontend.Web.Services;
using Frontend.Web.Services.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddScoped<Frontend.Web.Services.AuthStateService>();
builder.Services.AddHttpClient<IAuthClient, Frontend.Web.Services.Api.HttpAuthClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5056/"));
builder.Services.AddHttpClient<HttpCompanyClient>(c =>
    c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5056/"));
builder.Services.AddScoped<Frontend.Web.Services.NavBadgeService>();
builder.Services.AddScoped<Frontend.Web.Services.RoleService>();
builder.Services.AddScoped<Frontend.Web.Services.ToastService>();
builder.Services.AddScoped<Frontend.Web.Services.UpForGrabsService>();
builder.Services.AddScoped<Frontend.Web.Services.SickLeaveService>();
builder.Services.AddScoped<Frontend.Web.Services.SeasonService>();
builder.Services.AddScoped<Frontend.Web.Services.DisplayPreferenceService>();
var apiBase = new Uri(builder.Configuration["ApiBaseUrl"] ?? "http://localhost:5056/");

builder.Services.AddScoped<AuthStateService>();
builder.Services.AddScoped<AuthTokenHandler>();

builder.Services.AddHttpClient<IAuthClient, HttpAuthClient>(c => c.BaseAddress = apiBase)
    .AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddHttpClient<ICompanyClient, HttpCompanyClient>(c => c.BaseAddress = apiBase)
    .AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddHttpClient<ISchedulingClient, HttpSchedulingClient>(c => c.BaseAddress = apiBase)
    .AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddHttpClient<IAdminScheduleClient, HttpAdminScheduleClient>(c => c.BaseAddress = apiBase)
    .AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddHttpClient<ICalendarClient, HttpCalendarClient>(c => c.BaseAddress = apiBase)
    .AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddHttpClient<IAttendanceRecordClient, HttpAttendanceRecordClient>(c => c.BaseAddress = apiBase)
    .AddHttpMessageHandler<AuthTokenHandler>();

builder.Services.AddScoped<NavBadgeService>();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<SickLeaveService>();
builder.Services.AddScoped<WorkerNotificationService>();
builder.Services.AddScoped<WorkerCalendarPreferencesService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
