namespace Frontend.Web.Models;

public sealed record WebAuthResult(
    bool Success,
    bool RequiresEmailConfirmation,
    string Message,
    string? AppUserId = null,
    string? AccessToken = null,
    string? RefreshToken = null,
    string? DeviceToken = null);

// Matches the backend AuthResult JSON shape
internal sealed class ApiAuthResponse
{
    public bool Success { get; set; }
    public bool RequiresEmailConfirmation { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? AppUserId { get; set; }
    public ApiAuthTokens? Tokens { get; set; }
    public string? DeviceToken { get; set; }
}

internal sealed class ApiAuthTokens
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresInMinutes { get; set; }
    public ApiAuthUser User { get; set; } = new();
}

internal sealed class ApiAuthUser
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
}

public sealed record LoginFeature(string Title, string Description, string Icon);
public sealed record LandingStat(string Value, string Label);
public sealed record LanguageOption(string Code, string Label, string Flag);
public sealed record LoginExperienceData(
    IReadOnlyList<LoginFeature> Features,
    IReadOnlyList<LandingStat> Stats,
    IReadOnlyList<LanguageOption> Languages,
    string DemoEmail,
    string DemoPassword);

public sealed record BusinessSummary(string Id, string Name, string Role, string Code, string Location);
public sealed record DbBusinessSummary(int Id, int EmployeeId, string Name, string JobTitle, string? City, string Status);
public sealed record JoinRequestDocument(
    string Name,
    string Size,
    string UploadedOn,
    bool IsUploaded,
    string DownloadContent,
    string Kind);

public sealed record JoinRequestSummary(
    int Id,
    string FullName,
    string Email,
    string RequestedOn,
    string Phone,
    string PersonalCode,
    string Address,
    string BirthDate,
    string Position,
    string BankAccount,
    bool HasStudentCertificate,
    IReadOnlyList<JoinRequestDocument> Documents);
public sealed record MyBusinessesData(string UserName, IReadOnlyList<BusinessSummary> Businesses, string SuggestedJoinCode);
public sealed record RegistrationTemplate(
    IReadOnlyList<string> CompanyTypes,
    IReadOnlyList<string> Currencies,
    IReadOnlyList<string> TimeZones,
    IReadOnlyDictionary<string, IReadOnlyList<string>> SuggestedRoles,
    IReadOnlyList<OperatingDayTemplate> OperatingDays);
public sealed record OperatingDayTemplate(string Key, string Label, bool EnabledByDefault, string Open, string Close);

public sealed record CafeLocation(string Id, string Name, bool IsMine);
public sealed record TeamMember(string FullName, string Role, string Initials, string HomeCafe);
public sealed record CalendarFilter(string Id, string Label, bool IsActive);
public sealed record ShiftAssignment(
    string Employee,
    string Time,
    string Location,
    string ShiftType,
    bool IsCurrentUser = false,
    int ShiftId = 0,
    int? AttendanceRecordId = null,
    DateTime PlannedStart = default,
    DateTime PlannedEnd = default);

public sealed record AttendanceRecordData(
    int Id,
    int ShiftId,
    DateTime ClockInTime,
    DateTime ClockOutTime,
    int BreakTimeMinutes,
    string ArrivalTime,
    decimal HourlyRateSnapshot);

public sealed record CreateAttendanceRequest(
    int ShiftId,
    DateTime ClockInTime,
    DateTime ClockOutTime,
    int BreakTimeMinutes,
    string ArrivalTime);

public sealed record UpdateAttendanceRequest(
    DateTime ClockInTime,
    DateTime ClockOutTime,
    int BreakTimeMinutes,
    string ArrivalTime);
public sealed record CalendarDay(int DayNumber, decimal Earned, IReadOnlyList<ShiftAssignment> Shifts, bool IsToday = false, bool IsPreferredDay = false);
public sealed record HomeData(
    string MonthLabel,
    decimal HourlyRate,
    decimal MyHours,
    decimal MyEarnings,
    IReadOnlyList<CalendarFilter> Filters,
    IReadOnlyList<CafeLocation> Locations,
    IReadOnlyList<TeamMember> Managers,
    IReadOnlyList<TeamMember> TeamMembers,
    IReadOnlyList<CalendarDay> Days,
    DateTime? SchedulePublishedAt = null);

public sealed record SwapRequest(int Id, string Person, string FromShift, string ToShift, string Status, string RequestedOn);
public sealed record SwapHistoryItem(string FromShift, string ToShift, string Status, string? AcceptedBy, string RequestedOn);
public sealed record RequestsData(
    IReadOnlyList<SwapRequest> NeedsAction,
    IReadOnlyList<SwapRequest> Submitted,
    IReadOnlyList<SwapRequest> AdminQueue,
    IReadOnlyList<SwapHistoryItem> History);

public sealed record AvailabilityShortcut(string Title, string Description, string Tone);
public sealed record AvailabilityItem(int Id, string Type, string DateRange, string Status, bool IsEducationalLeave = false);
public sealed record PreferredDay(string Label, string TimeWindow);
public sealed record AvailabilityData(
    bool CanSelectPreferredDays,
    IReadOnlyList<AvailabilityShortcut> Shortcuts,
    IReadOnlyList<AvailabilityItem> Pending,
    IReadOnlyList<AvailabilityItem> Accepted,
    IReadOnlyList<PreferredDay> PreferredDays);

public sealed record SalaryLine(string Label, decimal Amount, string Tone = "default");
public sealed record SalaryInsight(string Title, string Description, string Tone = "default");
public sealed record SalaryBreakdown(
    string Month,
    decimal TaxRate,
    decimal NetSalary,
    int HoursWorked,
    int OvertimeHours,
    int VacationDaysUsed,
    int SickDaysUsed,
    int StudyLeaveDaysUsed,
    int DaysWorked,
    int NightShiftHours,
    decimal VacationDailyRate,
    decimal SickDailyRate,
    decimal HealthInsuranceSickPay,
    IReadOnlyList<SalaryLine> Lines,
    IReadOnlyList<SalaryInsight> Insights);

public sealed record AnalysisMetric(string Label, string Value, string Subtext, string Tone = "primary");
public sealed record MonthHours(string Month, int Hours, decimal Gross, decimal Net);
public sealed record ChartSlice(string Label, int Value, string Tone = "primary");
public sealed record AnalysisData(
    IReadOnlyList<AnalysisMetric> Metrics,
    IReadOnlyList<MonthHours> MonthlyHours,
    IReadOnlyList<ChartSlice> LeaveBalance,
    IReadOnlyList<ChartSlice> ShiftLocations);

public sealed record ProfileData(
    string FullName,
    string Position,
    string EmployeeId,
    string PersonalCode,
    string Email,
    string Phone,
    string Address,
    string BirthDate,
    string Gender,
    bool IsStudent,
    string HomeCafe,
    string HomeCafeAddress,
    string Groups,
    string StartDate,
    string ContractEnd,
    string ContractType,
    string WorkLoad,
    bool IsActive,
    bool OvertimeCompensation,
    string HourlyRate,
    string BankAccount,
    string BankAccountOwner = "",
    string Language = "en",
    string? ProfilePictureUrl = null);

public sealed record UpdateProfileRequest(
    string? Phone,
    string? Address,
    string? BankAccount,
    string? BankAccountOwner,
    string? Language,
    string? ProfilePictureDataUrl);

public sealed record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword,
    string ConfirmPassword);

public sealed record ProfileUpdateResult(bool Success, string Message);

public sealed record WorkerData(
    int Id,
    string FullName,
    string Initials,
    string Role,
    string Position,
    string HomeCafe,
    string Email,
    string Phone,
    string EmployeeId,
    string StartDate,
    string HourlyRate,
    int HoursThisMonth,
    int HoursThisYear,
    int VacationTotal,
    int VacationUsed,
    int SickDaysUsed,
    bool PreferredDaysSubmitted,
    int ShiftsThisMonth,
    string ContractType);

// ── Admin Schedule ─────────────────────────────────────────────────────────

public enum ScheduleStatus { None, Draft, Published }

public sealed record AdminScheduleInfo(
    int            Id,
    int            Year,
    int            Month,
    ScheduleStatus Status,
    DateTime?      GeneratedAt,
    DateTime?      PublishedAt,
    string?        PublishedBy);

public sealed record AdminShift(
    int    Id,
    string EmployeeName,
    string Initials,
    string StartTime,
    string EndTime,
    string Location,
    string Role);

public sealed record AdminDayData(
    int              DayNumber,
    string           DayName,
    bool             IsToday,
    List<AdminShift> Shifts);

public sealed record AdminScheduleData(
    AdminScheduleInfo?          Schedule,
    IReadOnlyList<AdminDayData> Days,
    IReadOnlyList<string>       Workers,
    IReadOnlyList<string>       Locations);

public sealed record AdminShiftEdit(
    int?   Id,
    string Worker,
    int    DayNumber,
    string Start,
    string End,
    string Location,
    string Role,
    string Note);

public sealed record AdminShiftSwap(int Id, string PersonA, string InitialsA, string PersonB, string InitialsB, string ShiftA, string ShiftB, string RequestedOn);
public sealed record AdminLeaveRequest(int Id, string FullName, string Initials, string Type, string DateRange, int Days, string RequestedOn);
public sealed record AdminDataChangeRequest(int Id, string FullName, string Initials, string Field, string OldValue, string NewValue, string RequestedOn);

public sealed record WorkersData(
    IReadOnlyList<WorkerData> Workers,
    IReadOnlyList<JoinRequestSummary> JoinRequests,
    IReadOnlyList<AdminShiftSwap> ShiftSwaps,
    IReadOnlyList<AdminLeaveRequest> LeaveRequests,
    IReadOnlyList<AdminDataChangeRequest> DataChangeRequests,
    string InviteCode);

public sealed class EstablishmentSettings
{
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
    public int MaxDaysOffPerDay { get; set; } = 3;
    public int MaxVacationsPerMonth { get; set; } = 3;
    public string FreeShiftAllocationMode { get; set; } = "percent";
    public int FreeShiftAllocationPercent { get; set; } = 30;
    public int FreeShiftAllocationDays { get; set; } = 5;
    public bool VacationCarryOver { get; set; }
    public int FreeDaysPickPeriodStart { get; set; } = 1;
    public int FreeDaysPickPeriodEnd { get; set; } = 10;
    public int MaxFreeDaysPerEmployee { get; set; } = 3;
}

public sealed class CompanyInfoUpdate
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public string TimeZone { get; set; } = string.Empty;
    public int PayDay { get; set; }
    public string Country { get; set; } = string.Empty;
    public string County { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string StateRegion { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string HouseNo { get; set; } = string.Empty;
    public string Apartment { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public List<OperatingDayUpdate> OperatingDays { get; set; } = [];
}

public sealed class OperatingDayUpdate
{
    public string Key { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public string Open { get; set; } = string.Empty;
    public string Close { get; set; } = string.Empty;
}
