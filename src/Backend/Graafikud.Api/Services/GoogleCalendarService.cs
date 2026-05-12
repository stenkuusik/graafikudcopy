using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Graafikud.Api.Data;
using Graafikud.Api.Interfaces;
using Graafikud.Api.Models;
using Graafikud.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Services
{
    public class GoogleCalendarService : IGoogleCalendarService
    {
        private const string CalendarScope = "https://www.googleapis.com/auth/calendar.events.owned";
        private const string PrimaryCalendar = "primary";

        private readonly IConfiguration _configuration;
        private readonly GraafikudDbContext _context;
        private readonly ILogger<GoogleCalendarService> _logger;

        public GoogleCalendarService(
            IConfiguration configuration,
            GraafikudDbContext context,
            ILogger<GoogleCalendarService> logger)
        {
            _configuration = configuration;
            _context = context;
            _logger = logger;
        }

        public Task<string> GetAuthUrlAsync(string userId)
        {
            var flow = CreateFlow();
            var redirectUri = GetRedirectUri();
            var url = flow.CreateAuthorizationCodeRequest(redirectUri).Build().ToString();
            // Embed userId as state so we can link on callback
            url += $"&state={Uri.EscapeDataString(userId)}";
            return Task.FromResult(url);
        }

        public async Task ConnectAsync(string userId, string authCode, CancellationToken cancellationToken = default)
        {
            var flow = CreateFlow();
            var redirectUri = GetRedirectUri();

            var tokenResponse = await flow.ExchangeCodeForTokenAsync(
                userId, authCode, redirectUri, cancellationToken);

            if (string.IsNullOrEmpty(tokenResponse.RefreshToken))
                throw new InvalidOperationException("Google did not return a refresh token. Ensure access_type=offline and prompt=consent.");

            var login = await _context.ExternalLogins
                .FirstOrDefaultAsync(l => l.AppUserId == userId && l.Provider == ExternalLoginProvider.Google, cancellationToken);

            if (login == null)
                throw new InvalidOperationException("No Google account linked to this user.");

            login.GoogleRefreshToken = tokenResponse.RefreshToken;
            login.CalendarConnectedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task SyncShiftsAsync(string userId, List<Shift> shifts, CancellationToken cancellationToken = default)
        {
            var service = await CreateCalendarServiceAsync(userId, cancellationToken);

            foreach (var shift in shifts)
            {
                var calendarEvent = new Event
                {
                    Summary = string.IsNullOrEmpty(shift.ShiftRole) ? "Work Shift" : shift.ShiftRole,
                    Description = shift.ManagerNote,
                    Location = shift.Area,
                    Start = new EventDateTime { DateTimeDateTimeOffset = shift.StartTime.ToUniversalTime() },
                    End = new EventDateTime { DateTimeDateTimeOffset = shift.EndTime.ToUniversalTime() }
                };

                try
                {
                    if (string.IsNullOrEmpty(shift.GoogleCalendarEventId))
                    {
                        var created = await service.Events.Insert(calendarEvent, PrimaryCalendar).ExecuteAsync(cancellationToken);
                        shift.GoogleCalendarEventId = created.Id;
                    }
                    else
                    {
                        await service.Events.Update(calendarEvent, PrimaryCalendar, shift.GoogleCalendarEventId).ExecuteAsync(cancellationToken);
                    }
                }
                catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    _logger.LogWarning("Google Calendar token revoked for user {UserId}. Clearing token.", userId);
                    await ClearTokenAsync(userId, cancellationToken);
                    throw new InvalidOperationException("Google Calendar access has been revoked. Please reconnect.");
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteEventAsync(string userId, string calendarEventId, CancellationToken cancellationToken = default)
        {
            var service = await CreateCalendarServiceAsync(userId, cancellationToken);
            try
            {
                await service.Events.Delete(PrimaryCalendar, calendarEventId).ExecuteAsync(cancellationToken);
            }
            catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.NotFound)
            {
                // Event already gone — not an error
                _logger.LogInformation("Calendar event {EventId} not found for user {UserId}, skipping delete.", calendarEventId, userId);
            }
        }

        public async Task DisconnectAsync(string userId, CancellationToken cancellationToken = default)
        {
            // Delete all synced events
            var shifts = await _context.Shifts
                .Where(s => s.Employee != null && s.Employee.AppUserId == userId && s.GoogleCalendarEventId != null)
                .ToListAsync(cancellationToken);

            foreach (var shift in shifts)
            {
                if (!string.IsNullOrEmpty(shift.GoogleCalendarEventId))
                    await DeleteEventAsync(userId, shift.GoogleCalendarEventId, cancellationToken);

                shift.GoogleCalendarEventId = null;
            }

            await ClearTokenAsync(userId, cancellationToken);
        }

        private async Task ClearTokenAsync(string userId, CancellationToken cancellationToken)
        {
            var login = await _context.ExternalLogins
                .FirstOrDefaultAsync(l => l.AppUserId == userId && l.Provider == ExternalLoginProvider.Google, cancellationToken);

            if (login != null)
            {
                login.GoogleRefreshToken = null;
                login.CalendarConnectedAt = null;
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        private async Task<CalendarService> CreateCalendarServiceAsync(string userId, CancellationToken cancellationToken)
        {
            var login = await _context.ExternalLogins
                .FirstOrDefaultAsync(l => l.AppUserId == userId && l.Provider == ExternalLoginProvider.Google, cancellationToken);

            if (login?.GoogleRefreshToken == null)
                throw new InvalidOperationException("Google Calendar is not connected for this user.");

            var flow = CreateFlow();
            var token = new Google.Apis.Auth.OAuth2.Responses.TokenResponse
            {
                RefreshToken = login.GoogleRefreshToken
            };

            var credential = new UserCredential(flow, userId, token);

            return new CalendarService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "Graafikud"
            });
        }

        private GoogleAuthorizationCodeFlow CreateFlow()
        {
            return new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = new ClientSecrets
                {
                    ClientId = _configuration["Authentication:Google:ClientId"]!,
                    ClientSecret = _configuration["Authentication:Google:ClientSecret"]!
                },
                Scopes = [CalendarScope],
                Prompt = "consent"
            });
        }

        private string GetRedirectUri()
        {
            return _configuration["Authentication:Calendar:RedirectUri"]
                ?? "http://localhost:5173/calendar/callback";
        }
    }
}
