using System.Net.Http.Headers;
using System.Net.Http.Json;
using Frontend.Web.Models;
using Frontend.Web.Services;

namespace Frontend.Web.Services.Api;

public sealed class HttpCompanyClient : ICompanyClient
{
    private readonly HttpClient _http;
    private readonly AuthStateService _authState;

    public HttpCompanyClient(HttpClient http, AuthStateService authState)
    {
        _http = http;
        _authState = authState;
    }

    private void SetAuthHeader()
    {
        if (!string.IsNullOrEmpty(_authState.AccessToken))
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authState.AccessToken);
    }

    public Task<MyBusinessesData> GetMyBusinessesAsync(CancellationToken ct = default)
    {
        // The real business list comes from GetMyBusinessesFromDbAsync.
        // This method now only provides the shell (user name, empty business list).
        var name = _authState.FirstName ?? _authState.FullName ?? string.Empty;
        return Task.FromResult(new MyBusinessesData(name, [], string.Empty));
    }

    public Task<RegistrationTemplate> GetRegistrationTemplateAsync(CancellationToken ct = default)
    {
        var template = new RegistrationTemplate(
            ["Restaurant", "Retail", "Office", "Warehouse", "Service", "Other"],
            ["EUR", "USD", "GBP", "SEK", "NOK"],
            ["Europe/Tallinn", "Europe/Helsinki", "Europe/Riga", "Europe/Vilnius", "UTC"],
            new Dictionary<string, IReadOnlyList<string>>
            {
                ["Restaurant"] = ["Chef", "Server", "Bartender", "Head Chef", "Dishwasher", "Administrator"],
                ["Retail"] = ["Sales Associate", "Cashier", "Warehouse Worker", "Store Manager", "Customer Service"],
                ["Office"] = ["Accountant", "Secretary", "Project Manager", "Assistant", "IT Support"],
                ["Warehouse"] = ["Warehouse Worker", "Picker", "Driver", "Warehouse Manager", "Receiver"],
                ["Service"] = ["Attendant", "Manager", "Cleaner", "Technician", "Customer Service"],
                ["Other"] = ["Employee", "Manager", "Assistant"]
            },
            [
                new("monday",    "Monday",    true,  "09:00", "17:00"),
                new("tuesday",   "Tuesday",   true,  "09:00", "17:00"),
                new("wednesday", "Wednesday", true,  "09:00", "17:00"),
                new("thursday",  "Thursday",  true,  "09:00", "17:00"),
                new("friday",    "Friday",    true,  "09:00", "17:00"),
                new("saturday",  "Saturday",  false, "10:00", "16:00"),
                new("sunday",    "Sunday",    false, "10:00", "16:00")
            ]);
        return Task.FromResult(template);
    }

    public async Task<WorkersData> GetWorkersAsync(CancellationToken ct = default)
    {
        SetAuthHeader();
        var establishmentId = _authState.SelectedEstablishmentId;
        if (!establishmentId.HasValue)
            return Empty();

        try
        {
            var empTask = _http.GetFromJsonAsync<List<ApiEmployee>>(
                $"api/establishments/{establishmentId}/employees", ct);
            var reqTask = _http.GetFromJsonAsync<List<ApiRequestDto>>(
                $"api/requests?establishmentId={establishmentId}", ct);

            await Task.WhenAll(empTask, reqTask);

            var employees = empTask.Result ?? [];
            var requests  = reqTask.Result  ?? [];

            // Map ApiEmployee → WorkerData. Backend now returns the rich fields Demi UI
            // designed for; we still synthesize a few that don't have a column yet
            // (Phone, hours-this-month/year — left as 0/empty for now).
            var workers = employees.Select(e => new WorkerData(
                Id: e.Id,
                FullName: e.FullName,
                Initials: e.Initials,
                Role: ShortRole(e.JobTitle),
                Position: e.JobTitle,
                HomeCafe: _authState.EstablishmentName ?? string.Empty,
                Email: e.InviteEmail ?? string.Empty,
                Phone: string.Empty,
                EmployeeId: e.EmployeeCode ?? string.Empty,
                StartDate: e.EmploymentDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                HourlyRate: FormatRate(e.BaseSalary, e.SalaryType),
                HoursThisMonth: 0,
                HoursThisYear: 0,
                VacationTotal: e.VacationDaysAllowedPerYear ?? 28,
                VacationUsed: 0,
                SickDaysUsed: 0,
                PreferredDaysSubmitted: false,
                ShiftsThisMonth: 0,
                ContractType: (e.MaxHoursPerWeek ?? 0) >= 35 ? "Full-time" : "Part-time")).ToList();

            var empById = employees.ToDictionary(e => e.Id);
            var leaveRequests = requests
                .Where(r => r.Status == "Pending" &&
                    r.Type is "TimeOff" or "SickLeave" or "StudyLeave" or "DayOff")
                .Select(r =>
                {
                    var emp = empById.GetValueOrDefault(r.RequesterId);
                    var initials = emp?.Initials ?? "?";
                    var fullName = emp?.FullName ?? $"Employee #{r.RequesterId}";
                    var typeLabel = r.Type switch
                    {
                        "TimeOff"    => "Vacation",
                        "SickLeave"  => "Sick Leave",
                        "StudyLeave" => "Study Leave",
                        "DayOff"     => "Day Off",
                        _            => r.Type
                    };
                    var start = r.StartDateTime?.ToString("dd MMM") ?? string.Empty;
                    var end   = r.EndDateTime?.ToString("dd MMM")   ?? string.Empty;
                    var dateRange = start == end || string.IsNullOrEmpty(end) ? start : $"{start} – {end}";
                    var days = r.StartDateTime.HasValue && r.EndDateTime.HasValue
                        ? (int)(r.EndDateTime.Value - r.StartDateTime.Value).TotalDays + 1
                        : 1;
                    var requestedOn = r.CreatedAt.ToString("dd MMM");
                    return new AdminLeaveRequest(r.Id, fullName, initials, typeLabel, dateRange, days, requestedOn);
                }).ToList();

            return new WorkersData(workers, [], [], leaveRequests, [], string.Empty);
        }
        catch { return Empty(); }
    }

    public async Task<EstablishmentSettings?> GetEstablishmentSettingsAsync(CancellationToken ct = default)
    {
        SetAuthHeader();
        var id = _authState.SelectedEstablishmentId;
        if (!id.HasValue) return null;
        try
        {
            var dto = await _http.GetFromJsonAsync<ApiEstablishmentDto>($"api/establishments/{id}", ct);
            if (dto is null) return null;
            return new EstablishmentSettings
            {
                AllowAutoSchedules = dto.AllowAutoSchedules,
                SchedulePublishMode = dto.SchedulePublishMode,
                AutoPublishDeadlineDays = dto.AutoPublishDeadlineDays,
                NotifyOnScheduleChange = dto.NotifyOnScheduleChange,
                RestDayDeadlineDay = dto.RestDayDeadlineDay,
                VacationDeadlineDay = dto.VacationDeadlineDay,
                SchedulePublicationDeadlineDay = dto.SchedulePublicationDeadlineDay,
                MaxShiftHours = dto.MaxShiftHours,
                MinRestBetweenShiftsHours = dto.MinRestBetweenShiftsHours,
                MinWeeklyRestHours = dto.MinWeeklyRestHours,
                MaxDaysOffPerDay = dto.MaxDaysOffPerDay,
                MaxVacationsPerMonth = dto.MaxVacationsPerMonth,
                FreeShiftAllocationMode = dto.FreeShiftAllocationMode,
                FreeShiftAllocationPercent = dto.FreeShiftAllocationPercent,
                FreeShiftAllocationDays = dto.FreeShiftAllocationDays,
                VacationCarryOver = dto.VacationCarryOver,
                FreeDaysPickPeriodStart = dto.FreeDaysPickPeriodStart,
                FreeDaysPickPeriodEnd = dto.FreeDaysPickPeriodEnd,
                MaxFreeDaysPerEmployee = dto.MaxFreeDaysPerEmployee,
            };
        }
        catch { return null; }
    }

    public async Task<CompanyInfoUpdate?> GetCompanyInfoAsync(CancellationToken ct = default)
    {
        SetAuthHeader();
        var id = _authState.SelectedEstablishmentId;
        if (!id.HasValue) return null;
        try
        {
            var dto = await _http.GetFromJsonAsync<ApiCompanyDto>($"api/establishments/{id}", ct);
            if (dto is null) return null;

            // DayOfWeek int: 0=Sunday,1=Monday,...,6=Saturday
            var dayOrder = new[]
            {
                ("monday",    1), ("tuesday", 2), ("wednesday", 3),
                ("thursday",  4), ("friday",  5), ("saturday",  6), ("sunday", 0)
            };
            var days = dayOrder.Select(tuple =>
            {
                var (key, dayInt) = tuple;
                var oh = dto.OperatingHours?.FirstOrDefault(h => h.DayOfWeek == dayInt);
                var openRaw  = oh?.OpeningTime;
                var closeRaw = oh?.ClosingTime;
                return new OperatingDayUpdate
                {
                    Key     = key,
                    Enabled = oh is not null && !oh.IsClosed,
                    Open    = openRaw  is not null && openRaw.Length  >= 5 ? openRaw[..5]  : "09:00",
                    Close   = closeRaw is not null && closeRaw.Length >= 5 ? closeRaw[..5] : "17:00",
                };
            }).ToList();

            return new CompanyInfoUpdate
            {
                Name         = dto.Name         ?? string.Empty,
                Type         = dto.Type         ?? string.Empty,
                Description  = dto.Description  ?? string.Empty,
                ContactEmail = dto.ContactEmail  ?? string.Empty,
                Phone        = dto.Phone        ?? string.Empty,
                Currency     = dto.Currency     ?? "EUR",
                TimeZone     = dto.TimeZone     ?? "Europe/Tallinn",
                PayDay       = dto.PayDay,
                Country      = dto.Address?.Country  ?? string.Empty,
                County       = dto.Address?.County   ?? string.Empty,
                City         = dto.Address?.City     ?? string.Empty,
                StateRegion  = dto.Address?.State    ?? string.Empty,
                Street       = dto.Address?.Street   ?? string.Empty,
                HouseNo      = dto.Address?.HouseNr  ?? string.Empty,
                Apartment    = dto.Address?.ApartmentNr ?? string.Empty,
                PostalCode   = dto.Address?.PostalCode  ?? string.Empty,
                OperatingDays = days,
            };
        }
        catch { return null; }
    }

    public async Task<bool> SaveSchedulingSettingsAsync(EstablishmentSettings s, CancellationToken ct = default)
    {
        SetAuthHeader();
        var id = _authState.SelectedEstablishmentId;
        if (!id.HasValue) return false;
        try
        {
            var body = new
            {
                s.FreeDaysPickPeriodStart, s.FreeDaysPickPeriodEnd,
                s.MaxFreeDaysPerEmployee, s.MaxDaysOffPerDay,
                s.AllowAutoSchedules, s.SchedulePublishMode,
                s.AutoPublishDeadlineDays, s.NotifyOnScheduleChange,
                s.RestDayDeadlineDay, s.VacationDeadlineDay,
                s.SchedulePublicationDeadlineDay, s.MaxShiftHours,
                s.MinRestBetweenShiftsHours, s.MinWeeklyRestHours,
                s.MaxVacationsPerMonth, s.FreeShiftAllocationMode,
                s.FreeShiftAllocationPercent, s.FreeShiftAllocationDays,
                s.VacationCarryOver
            };
            var resp = await _http.PutAsJsonAsync($"api/establishments/{id}/scheduling-settings", body, ct);
            return resp.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task<bool> SaveCompanyInfoAsync(CompanyInfoUpdate info, CancellationToken ct = default)
    {
        SetAuthHeader();
        var id = _authState.SelectedEstablishmentId;
        if (!id.HasValue) return false;
        try
        {
            var generalDto = new
            {
                name = info.Name, type = info.Type, description = info.Description,
                contactEmail = info.ContactEmail, phone = info.Phone,
                timeZone = info.TimeZone, currency = info.Currency, payDay = info.PayDay
            };
            var r1 = await _http.PutAsJsonAsync($"api/establishments/{id}/general", generalDto, ct);

            var addressDto = new
            {
                country = info.Country, county = info.County, city = info.City,
                state = info.StateRegion, street = info.Street, houseNr = info.HouseNo,
                apartmentNr = info.Apartment, postalCode = info.PostalCode
            };
            var r2 = await _http.PutAsJsonAsync($"api/establishments/{id}/address", addressDto, ct);

            var hoursDto = new
            {
                hours = info.OperatingDays.Select(d => new
                {
                    dayOfWeek = Enum.Parse<DayOfWeek>(d.Key, ignoreCase: true),
                    isClosed = !d.Enabled,
                    openingTime = d.Enabled ? TimeOnly.ParseExact(d.Open, "HH:mm") : (TimeOnly?)null,
                    closingTime = d.Enabled ? TimeOnly.ParseExact(d.Close, "HH:mm") : (TimeOnly?)null
                })
            };
            var r3 = await _http.PutAsJsonAsync($"api/establishments/{id}/operatinghours", hoursDto, ct);

            return r1.IsSuccessStatusCode && r2.IsSuccessStatusCode && r3.IsSuccessStatusCode;
        }
        catch { return false; }
    }

    public async Task ApproveRequestAsync(int requestId, int adminEmployeeId, CancellationToken ct = default)
    {
        SetAuthHeader();
        await _http.PutAsJsonAsync<string?>($"api/requests/{requestId}/approve?processedByEmployeeId={adminEmployeeId}", null, ct);
    }

    public async Task DeclineRequestAsync(int requestId, int adminEmployeeId, CancellationToken ct = default)
    {
        SetAuthHeader();
        await _http.PutAsJsonAsync<string?>($"api/requests/{requestId}/decline?processedByEmployeeId={adminEmployeeId}", null, ct);
    }

    public async Task<List<DbBusinessSummary>> GetMyBusinessesFromDbAsync(CancellationToken ct = default)
    {
        SetAuthHeader();
        try
        {
            var result = await _http.GetFromJsonAsync<List<DbBusinessSummaryResponse>>("api/establishments/my", ct);
            return result?.Select(r => new DbBusinessSummary(r.Id, r.EmployeeId, r.Name, r.JobTitle, r.City, r.Status)).ToList()
                ?? [];
        }
        catch { return []; }
    }

    public async Task<int> CreateCompanyAsync(CreateCompanyRequest req, CancellationToken ct = default)
    {
        SetAuthHeader();
        var generalDto = new
        {
            name = req.Name,
            type = req.Type,
            description = req.Description,
            contactEmail = req.ContactEmail,
            phone = req.Phone,
            timeZone = req.Timezone,
            currency = req.Currency,
            payDay = req.PayDay
        };

        var createResp = await _http.PostAsJsonAsync("api/establishments", generalDto, ct);
        createResp.EnsureSuccessStatusCode();

        var created = await createResp.Content.ReadFromJsonAsync<CreatedResult>(cancellationToken: ct)
            ?? throw new InvalidOperationException("No id returned from establishment creation.");
        var id = created.Id;

        var addressDto = new
        {
            country = req.Country, county = req.County, city = req.City,
            state = req.State, street = req.Street, houseNr = req.HouseNo,
            apartmentNr = req.Apartment, postalCode = req.PostalCode
        };
        (await _http.PutAsJsonAsync($"api/establishments/{id}/address", addressDto, ct)).EnsureSuccessStatusCode();

        var rolesDto = new { roleNames = req.Roles };
        (await _http.PutAsJsonAsync($"api/establishments/{id}/roles", rolesDto, ct)).EnsureSuccessStatusCode();

        var hoursDto = new
        {
            hours = req.OperatingDays.Select(d => new
            {
                dayOfWeek = Enum.Parse<DayOfWeek>(d.Key, ignoreCase: true),
                isClosed = !d.Enabled,
                openingTime = d.Enabled ? TimeOnly.ParseExact(d.Open, "HH:mm") : (TimeOnly?)null,
                closingTime = d.Enabled ? TimeOnly.ParseExact(d.Close, "HH:mm") : (TimeOnly?)null
            })
        };
        (await _http.PutAsJsonAsync($"api/establishments/{id}/operatinghours", hoursDto, ct)).EnsureSuccessStatusCode();
        (await _http.PostAsync($"api/establishments/{id}/complete", null, ct)).EnsureSuccessStatusCode();

        return id;
    }

    private static WorkersData Empty() => new([], [], [], [], [], string.Empty);

    // Compress full job title into a short role tag the UI uses for grouping/badges.
    private static string ShortRole(string jobTitle) => jobTitle switch
    {
        var t when t.Contains("Senior", StringComparison.OrdinalIgnoreCase)  => "Senior",
        var t when t.Contains("Junior", StringComparison.OrdinalIgnoreCase)  => "Junior",
        var t when t.Contains("Manager", StringComparison.OrdinalIgnoreCase) => "Manager",
        var t when t.Contains("Owner",   StringComparison.OrdinalIgnoreCase) => "Owner",
        var t when t.Contains("Cashier", StringComparison.OrdinalIgnoreCase) => "Cashier",
        _ => jobTitle
    };

    private static string FormatRate(decimal? baseSalary, string? salaryType)
    {
        if (baseSalary is null or 0m) return string.Empty;
        return string.Equals(salaryType, "Monthly", StringComparison.OrdinalIgnoreCase)
            ? $"{baseSalary:0.##} EUR/mo"
            : $"{baseSalary:0.##} EUR";
    }

    // ── Internal API shapes ───────────────────────────────────────────────

    private sealed class ApiEmployee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public string JobTitle { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? InviteEmail { get; set; }
        public string? EmployeeCode { get; set; }
        public DateTime? EmploymentDate { get; set; }
        public int? MaxHoursPerWeek { get; set; }
        public int? VacationDaysAllowedPerYear { get; set; }
        public decimal? BaseSalary { get; set; }
        public string? SalaryType { get; set; }
    }

    private sealed class ApiRequestDto
    {
        public int Id { get; set; }
        public int RequesterId { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? StartDateTime { get; set; }
        public DateTime? EndDateTime { get; set; }
    }

    private sealed class ApiCompanyDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public string? ContactEmail { get; set; }
        public string? Phone { get; set; }
        public string? Currency { get; set; }
        public string? TimeZone { get; set; }
        public int PayDay { get; set; }
        public ApiAddressDto? Address { get; set; }
        public List<ApiOperatingHoursDto>? OperatingHours { get; set; }
    }

    private sealed class ApiAddressDto
    {
        public string? Country { get; set; }
        public string? County { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Street { get; set; }
        public string? HouseNr { get; set; }
        public string? ApartmentNr { get; set; }
        public string? PostalCode { get; set; }
    }

    private sealed class ApiOperatingHoursDto
    {
        public int DayOfWeek { get; set; }   // 0=Sunday, 1=Monday … 6=Saturday
        public bool IsClosed { get; set; }
        public string? OpeningTime { get; set; }   // "HH:mm:ss"
        public string? ClosingTime { get; set; }   // "HH:mm:ss"
    }

    private sealed class ApiEstablishmentDto
    {
        public int Id { get; set; }
        public int FreeDaysPickPeriodStart { get; set; }
        public int FreeDaysPickPeriodEnd { get; set; }
        public int MaxFreeDaysPerEmployee { get; set; }
        public int MaxDaysOffPerDay { get; set; } = 3;
        public bool AllowAutoSchedules { get; set; }
        public string SchedulePublishMode { get; set; } = "manual";
        public int AutoPublishDeadlineDays { get; set; } = 5;
        public bool NotifyOnScheduleChange { get; set; } = true;
        public int RestDayDeadlineDay { get; set; } = 10;
        public int VacationDeadlineDay { get; set; } = 10;
        public int SchedulePublicationDeadlineDay { get; set; } = 15;
        public int MaxShiftHours { get; set; } = 12;
        public int MinRestBetweenShiftsHours { get; set; } = 11;
        public int MinWeeklyRestHours { get; set; } = 48;
        public int MaxVacationsPerMonth { get; set; } = 3;
        public string FreeShiftAllocationMode { get; set; } = "percent";
        public int FreeShiftAllocationPercent { get; set; } = 30;
        public int FreeShiftAllocationDays { get; set; } = 5;
        public bool VacationCarryOver { get; set; }
    }

    private sealed record DbBusinessSummaryResponse(int Id, int EmployeeId, string Name, string JobTitle, string? City, string Status);
    private sealed record CreatedResult(int Id);
}
