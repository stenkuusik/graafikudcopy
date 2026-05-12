using Graafikud.Api.Models;
using Graafikud.Api.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Data;

public static class DbSeeder
{
    // Login credentials for the seeded owner account
    public const string OwnerEmail = "owner@graafikud.test";
    public const string OwnerPassword = "Test1234!@#$";

    public static async Task SeedAsync(GraafikudDbContext context, UserManager<AppUser> userManager)
    {
        // Migration: legacy "Test Kohvik" → "Volta" (matches Demi mock UI naming)
        var legacy = await context.Establishments.FirstOrDefaultAsync(e => e.Name == "Test Kohvik");
        if (legacy is not null)
        {
            legacy.Name = "Volta";
            await context.SaveChangesAsync();
        }

        var existing = await context.Establishments
            .Include(e => e.Employees)
            .Include(e => e.PayrollPeriod)
            .FirstOrDefaultAsync(e => e.Name == "Volta");

        if (existing is not null)
        {
            // Establishment exists — seed workers if none present yet
            if (!existing.Employees.Any(e => e.AppUserId == null))
                await SeedWorkersAsync(context, existing);
            else
                await MigrateLegacyWorkerNamesAsync(context, existing);

            // Sister cafes (idempotent — skipped if they already exist)
            var ownerForSisters = await context.Users.FirstOrDefaultAsync(u => u.Email == OwnerEmail);
            if (ownerForSisters is not null)
                await SeedSisterCafesAsync(context, ownerForSisters);
            return;
        }

        // ── AppUser (owner) ───────────────────────────────────────────────
        var owner = new AppUser
        {
            UserName = OwnerEmail,
            Email = OwnerEmail,
            EmailConfirmed = true,
            EmailConfirmedAt = DateTime.UtcNow,
            FirstName = "Kaarel",
            LastName = "Kask",
            HasPassword = true,
            Status = AppUserStatus.Active,
            CreatedAt = DateTime.UtcNow,
            LastLoginAt = DateTime.UtcNow,
        };

        var createResult = await userManager.CreateAsync(owner, OwnerPassword);
        if (!createResult.Succeeded)
            throw new InvalidOperationException(
                $"Seeder: failed to create owner user — {string.Join(", ", createResult.Errors.Select(e => e.Description))}");

        // ── Establishment ─────────────────────────────────────────────────
        var establishment = new Establishment
        {
            Name = "Volta",
            Type = "Cafe",
            ContactEmail = OwnerEmail,
            Currency = "EUR",
            TimeZone = "Europe/Tallinn",
            Status = EstablishmentStatus.Active,
            CreatedAt = DateTime.UtcNow,
        };
        context.Establishments.Add(establishment);
        await context.SaveChangesAsync();

        // ── PayrollPeriod ─────────────────────────────────────────────────
        var payrollPeriod = new PayrollPeriod
        {
            EstablishmentId = establishment.Id,
            PeriodStart = 1,
            PeriodEnd = 31,
            Status = PayrollPeriodStatus.Open,
            ClosedAt = DateTime.UtcNow.AddMonths(1),
        };
        context.PayrollPeriods.Add(payrollPeriod);
        await context.SaveChangesAsync();

        establishment.PayrollPeriodId = payrollPeriod.Id;
        await context.SaveChangesAsync();

        // ── Operating hours (Mon–Fri 08:00–22:00, Sat 10:00–20:00) ───────
        var weekdays = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };
        foreach (var day in weekdays)
        {
            context.OperatingHours.Add(new OperatingHours
            {
                EstablishmentId = establishment.Id,
                DayOfWeek = day,
                OpeningTime = new TimeOnly(8, 0),
                ClosingTime = new TimeOnly(22, 0),
                IsClosed = false,
            });
        }
        context.OperatingHours.Add(new OperatingHours
        {
            EstablishmentId = establishment.Id,
            DayOfWeek = DayOfWeek.Saturday,
            OpeningTime = new TimeOnly(10, 0),
            ClosingTime = new TimeOnly(20, 0),
            IsClosed = false,
        });
        context.OperatingHours.Add(new OperatingHours
        {
            EstablishmentId = establishment.Id,
            DayOfWeek = DayOfWeek.Sunday,
            OpeningTime = new TimeOnly(0, 0),
            ClosingTime = new TimeOnly(0, 0),
            IsClosed = true,
        });
        await context.SaveChangesAsync();

        // ── Employees + payroll + exceptions ─────────────────────────────
        await SeedWorkersAsync(context, establishment);

        // ── Sister cafes — Demi mock UI's multi-cafe filter expects these ─
        await SeedSisterCafesAsync(context, owner);
    }

    /// <summary>
    /// One-shot migration: dev databases seeded with the old "Katrin Mägi" / "Markus Tamm" /
    /// etc. names get renamed to match Demi mock UI's hardcoded _workerPersonalData /
    /// _workerDocuments dictionaries (Kreete Koppel, Anna Laas, Priit Sepp, Liis Rebane,
    /// Mart Tamm, Kati Vaher, Maria Kuusk, Jaan Mets, plus Markus Mets / Katrit Kask managers).
    /// Idempotent — once renamed, the rename map will not match again.
    /// </summary>
    public static async Task MigrateLegacyWorkerNamesAsync(GraafikudDbContext context, Establishment volta)
    {
        var renames = new Dictionary<string, (string F, string L, string Title, decimal Rate, SalaryType Kind, int Hours, string? Email, string? Code, DateTime Start)>(StringComparer.Ordinal)
        {
            ["Katrin Mägi"]    = ("Markus", "Mets",   "Shift Manager",  2400m, SalaryType.Monthly, 40, "markus.mets@example.com",   "EMP-2023-0001", new DateTime(2023, 3, 1, 0, 0, 0, DateTimeKind.Utc)),
            ["Markus Tamm"]    = ("Katrit", "Kask",   "Shift Manager",  2200m, SalaryType.Monthly, 40, "katrit.kask@example.com",   "EMP-2023-0002", new DateTime(2023, 1, 15, 0, 0, 0, DateTimeKind.Utc)),
            ["Liis Kask"]      = ("Kreete", "Koppel", "Senior Barista",  9.0m, SalaryType.Hourly,  40, "kreete.koppel@example.com", "EMP-2023-0089", new DateTime(2023, 6, 1, 0, 0, 0, DateTimeKind.Utc)),
            ["Jaan Saar"]      = ("Anna",   "Laas",   "Senior Barista",  8.75m,SalaryType.Hourly,  32, "anna.laas@example.com",     "EMP-2023-0102", new DateTime(2023, 9, 15, 0, 0, 0, DateTimeKind.Utc)),
            ["Mari Lepp"]      = ("Priit",  "Sepp",   "Cashier",         7.5m, SalaryType.Hourly,  40, "priit.sepp@example.com",    "EMP-2024-0056", new DateTime(2024, 1, 10, 0, 0, 0, DateTimeKind.Utc)),
            ["Peeter Veski"]   = ("Liis",   "Rebane", "Cashier",         7.5m, SalaryType.Hourly,  40, "liis.rebane@example.com",   "EMP-2024-0078", new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc)),
            ["Anna Rebane"]    = ("Mart",   "Tamm",   "Cashier",         7.25m,SalaryType.Hourly,  40, "mart.tamm@example.com",     "EMP-2024-0095", new DateTime(2024, 5, 15, 0, 0, 0, DateTimeKind.Utc)),
            ["Priit Lõhmus"]   = ("Kati",   "Vaher",  "Junior Barista",  7.0m, SalaryType.Hourly,  20, "kati.vaher@example.com",    "EMP-2024-0128", new DateTime(2024, 8, 1, 0, 0, 0, DateTimeKind.Utc)),
            ["Kati Järv"]      = ("Maria",  "Kuusk",  "Cashier",         7.25m,SalaryType.Hourly,  24, "maria.kuusk@example.com",   "EMP-2024-0145", new DateTime(2024, 10, 1, 0, 0, 0, DateTimeKind.Utc)),
            ["Maris Pärn"]     = ("Jaan",   "Mets",   "Junior Barista",  7.0m, SalaryType.Hourly,  20, "jaan.mets@example.com",     "EMP-2025-0011", new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc)),
        };

        var employees = await context.Employees
            .Where(e => e.EstablishmentId == volta.Id && e.AppUserId == null && e.DeletedAt == null)
            .ToListAsync();

        var changed = false;
        foreach (var emp in employees)
        {
            var key = $"{emp.FirstName} {emp.LastName}";
            if (!renames.TryGetValue(key, out var t)) continue;

            emp.FirstName       = t.F;
            emp.LastName        = t.L;
            emp.JobTitle        = t.Title;
            emp.MaxHoursPerWeek = t.Hours;
            emp.EmploymentDate  = t.Start;
            emp.InviteEmail     = t.Email ?? string.Empty;
            emp.EmployeeCode    = t.Code  ?? emp.EmployeeCode;

            var pi = await context.PayrollItems.FirstOrDefaultAsync(p => p.EmployeeId == emp.Id);
            if (pi is not null)
            {
                pi.BaseSalary = t.Rate;
                pi.SalaryType = t.Kind;
            }
            changed = true;
        }

        if (changed) await context.SaveChangesAsync();
    }

    /// <summary>
    /// Seeds the additional cafes referenced by Demi's UI mock data:
    /// Viru and Harju as additional cafes the same owner runs (so they show
    /// up in /my-businesses and the multi-cafe filter), plus Kriisu,
    /// Telliskivi and Rotermann as separate cafes the owner does NOT own
    /// (visible in marketplace-style views, no employee link).
    /// Idempotent — skips any cafe that already exists by name.
    /// </summary>
    public static async Task SeedSisterCafesAsync(GraafikudDbContext context, AppUser owner)
    {
        // Owned cafes (owner gets an Owner-Employee record + payroll period seeded)
        var ownedCafes = new[]
        {
            ("Viru",  "Cafe", new (string First, string Last, string Title, int Hours, decimal Rate, SalaryType Kind)[]
            {
                ("Toomas", "Reek",  "Shift Manager",  40, 2200m, SalaryType.Monthly),
                ("Jaan",   "Mets",  "Senior Barista", 32, 11.5m, SalaryType.Hourly),
                ("Maris",  "Põld",  "Barista",        24, 10.0m, SalaryType.Hourly),
                ("Kadri",  "Lill",  "Cashier",        20,  9.5m, SalaryType.Hourly),
            }),
            ("Harju", "Cafe", new (string First, string Last, string Title, int Hours, decimal Rate, SalaryType Kind)[]
            {
                ("Liina",  "Kuusk", "Shift Manager",  40, 2200m, SalaryType.Monthly),
                ("Tiina",  "Saar",  "Senior Barista", 40, 12.0m, SalaryType.Hourly),
                ("Kadri",  "Hein",  "Barista",        32, 10.5m, SalaryType.Hourly),
            }),
        };

        // Unowned cafes — exist in DB so the marketplace view can list them, but
        // the owner has no Employee record there.
        var unownedCafes = new[] { "Kriisu", "Telliskivi", "Rotermann" };

        foreach (var (name, type, staff) in ownedCafes)
        {
            if (await context.Establishments.AnyAsync(e => e.Name == name)) continue;

            var cafe = new Establishment
            {
                Name = name,
                Type = type,
                ContactEmail = owner.Email ?? OwnerEmail,
                Currency = "EUR",
                TimeZone = "Europe/Tallinn",
                Status = EstablishmentStatus.Active,
                CreatedAt = DateTime.UtcNow,
            };
            context.Establishments.Add(cafe);
            await context.SaveChangesAsync();

            // Per-cafe payroll period (so each cafe's payroll is independent)
            var pp = new PayrollPeriod
            {
                EstablishmentId = cafe.Id,
                PeriodStart = 1,
                PeriodEnd = 31,
                Status = PayrollPeriodStatus.Open,
                ClosedAt = DateTime.UtcNow.AddMonths(1),
            };
            context.PayrollPeriods.Add(pp);
            await context.SaveChangesAsync();
            cafe.PayrollPeriodId = pp.Id;
            await context.SaveChangesAsync();

            // Mon–Fri 08–22, Sat 10–20, Sun closed (mirrors Volta default)
            foreach (var d in new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday })
                context.OperatingHours.Add(new OperatingHours { EstablishmentId = cafe.Id, DayOfWeek = d, OpeningTime = new TimeOnly(8, 0), ClosingTime = new TimeOnly(22, 0), IsClosed = false });
            context.OperatingHours.Add(new OperatingHours { EstablishmentId = cafe.Id, DayOfWeek = DayOfWeek.Saturday, OpeningTime = new TimeOnly(10, 0), ClosingTime = new TimeOnly(20, 0), IsClosed = false });
            context.OperatingHours.Add(new OperatingHours { EstablishmentId = cafe.Id, DayOfWeek = DayOfWeek.Sunday, OpeningTime = new TimeOnly(0, 0), ClosingTime = new TimeOnly(0, 0), IsClosed = true });
            await context.SaveChangesAsync();

            // Owner gets an "Owner" Employee record so /my-businesses lists this cafe
            var ownerEmp = CreateEmployee(cafe.Id, owner.Id, owner.FirstName, owner.LastName, "Owner", 40);
            context.Employees.Add(ownerEmp);
            await context.SaveChangesAsync();
            AddPayroll(context, ownerEmp.Id, pp.Id, 0m, SalaryType.Monthly);

            // Staff
            var addedEmployees = new List<Employee>();
            foreach (var s in staff)
            {
                var emp = CreateEmployee(cafe.Id, null, s.First, s.Last, s.Title, s.Hours);
                context.Employees.Add(emp);
                addedEmployees.Add(emp);
            }
            await context.SaveChangesAsync();

            for (var i = 0; i < addedEmployees.Count; i++)
                AddPayroll(context, addedEmployees[i].Id, pp.Id, staff[i].Rate, staff[i].Kind);
            await context.SaveChangesAsync();
        }

        foreach (var name in unownedCafes)
        {
            if (await context.Establishments.AnyAsync(e => e.Name == name)) continue;

            context.Establishments.Add(new Establishment
            {
                Name = name,
                Type = "Cafe",
                ContactEmail = string.Empty,
                Currency = "EUR",
                TimeZone = "Europe/Tallinn",
                Status = EstablishmentStatus.Active,
                CreatedAt = DateTime.UtcNow,
            });
        }
        await context.SaveChangesAsync();
    }

    public static async Task SeedWorkersAsync(GraafikudDbContext context, Establishment establishment)
    {
        var payrollPeriodId = establishment.PayrollPeriodId;

        // Ensure there is a payroll period to attach to
        if (payrollPeriodId is null)
        {
            var pp = new PayrollPeriod
            {
                EstablishmentId = establishment.Id,
                PeriodStart = 1,
                PeriodEnd = 31,
                Status = PayrollPeriodStatus.Open,
                ClosedAt = DateTime.UtcNow.AddMonths(1),
            };
            context.PayrollPeriods.Add(pp);
            await context.SaveChangesAsync();
            establishment.PayrollPeriodId = pp.Id;
            await context.SaveChangesAsync();
            payrollPeriodId = pp.Id;
        }

        // ── Workers: identical to Demi mock UI's WorkersData (8 staff + 2 managers) ──
        // Names, hourly rates, hours, employment dates and emails all match the mock
        // so Demi UI's hardcoded _workerPersonalData/_workerDocuments dictionaries align.
        var workers = new[]
        {
            // Volta team — Demi mock IDs 1, 2, 3, 5 + 2 managers
            CreateEmployee(establishment.Id, null, "Kreete", "Koppel", "Senior Barista", 40,
                new DateTime(2023, 6, 1, 0, 0, 0, DateTimeKind.Utc), "kreete.koppel@example.com", "EMP-2023-0089"),
            CreateEmployee(establishment.Id, null, "Anna",   "Laas",   "Senior Barista", 32,
                new DateTime(2023, 9, 15, 0, 0, 0, DateTimeKind.Utc), "anna.laas@example.com",    "EMP-2023-0102"),
            CreateEmployee(establishment.Id, null, "Priit",  "Sepp",   "Cashier",        40,
                new DateTime(2024, 1, 10, 0, 0, 0, DateTimeKind.Utc), "priit.sepp@example.com",   "EMP-2024-0056"),
            CreateEmployee(establishment.Id, null, "Liis",   "Rebane", "Cashier",        40,
                new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc),  "liis.rebane@example.com",  "EMP-2024-0078"),
            CreateEmployee(establishment.Id, null, "Mart",   "Tamm",   "Cashier",        40,
                new DateTime(2024, 5, 15, 0, 0, 0, DateTimeKind.Utc), "mart.tamm@example.com",    "EMP-2024-0095"),
            CreateEmployee(establishment.Id, null, "Kati",   "Vaher",  "Junior Barista", 20,
                new DateTime(2024, 8, 1, 0, 0, 0, DateTimeKind.Utc),  "kati.vaher@example.com",   "EMP-2024-0128"),
            CreateEmployee(establishment.Id, null, "Maria",  "Kuusk",  "Cashier",        24,
                new DateTime(2024, 10, 1, 0, 0, 0, DateTimeKind.Utc), "maria.kuusk@example.com",  "EMP-2024-0145"),
            CreateEmployee(establishment.Id, null, "Jaan",   "Mets",   "Junior Barista", 20,
                new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc), "jaan.mets@example.com",    "EMP-2025-0011"),
            // Two managers complete the Volta team (TEAM_BY_CAFE in Home.razor)
            CreateEmployee(establishment.Id, null, "Markus", "Mets",   "Shift Manager",  40,
                new DateTime(2023, 3, 1, 0, 0, 0, DateTimeKind.Utc),  "markus.mets@example.com",  "EMP-2023-0001"),
            CreateEmployee(establishment.Id, null, "Katrit", "Kask",   "Shift Manager",  40,
                new DateTime(2023, 1, 15, 0, 0, 0, DateTimeKind.Utc), "katrit.kask@example.com",  "EMP-2023-0002"),
        };

        context.Employees.AddRange(workers);
        await context.SaveChangesAsync();

        var ppId = payrollPeriodId.Value;
        // Hourly rates match Demi WorkersData exactly
        AddPayroll(context, workers[0].Id, ppId,  9.0m,  SalaryType.Hourly); // Kreete
        AddPayroll(context, workers[1].Id, ppId,  8.75m, SalaryType.Hourly); // Anna
        AddPayroll(context, workers[2].Id, ppId,  7.5m,  SalaryType.Hourly); // Priit
        AddPayroll(context, workers[3].Id, ppId,  7.5m,  SalaryType.Hourly); // Liis
        AddPayroll(context, workers[4].Id, ppId,  7.25m, SalaryType.Hourly); // Mart
        AddPayroll(context, workers[5].Id, ppId,  7.0m,  SalaryType.Hourly); // Kati
        AddPayroll(context, workers[6].Id, ppId,  7.25m, SalaryType.Hourly); // Maria
        AddPayroll(context, workers[7].Id, ppId,  7.0m,  SalaryType.Hourly); // Jaan
        AddPayroll(context, workers[8].Id, ppId, 2400m,  SalaryType.Monthly); // Markus M.
        AddPayroll(context, workers[9].Id, ppId, 2200m,  SalaryType.Monthly); // Katrit K.
        await context.SaveChangesAsync();

        var thisMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        // A couple of availability exceptions so the schedule looks realistic
        context.AvailabilityExceptions.Add(new AvailabilityException
        {
            EmployeeId = workers[3].Id, // Jaan Saar
            EstablishmentId = establishment.Id,
            StartDate = thisMonth.AddDays(13),
            EndDate = thisMonth.AddDays(17),
            IsAllDay = true,
            Recurring = RecurringException.None,
            Status = ExceptionStatus.Approved,
            Reason = "Puhkus",
            CreatedAt = DateTime.UtcNow,
        });

        context.AvailabilityExceptions.Add(new AvailabilityException
        {
            EmployeeId = workers[9].Id, // Maris Pärn
            EstablishmentId = establishment.Id,
            StartDate = thisMonth,
            EndDate = thisMonth.AddDays(2),
            IsAllDay = true,
            Recurring = RecurringException.None,
            Status = ExceptionStatus.Approved,
            Reason = "Isiklikud asjad",
            CreatedAt = DateTime.UtcNow,
        });

        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Seeds 3 months of shifts (prev month, current month, next month) and
    /// several leave requests for all non-owner employees in the establishment.
    /// Safe to call multiple times — skips if shifts already exist for the period.
    /// </summary>
    public static async Task SeedShiftsAndRequestsAsync(GraafikudDbContext context, Establishment establishment)
    {
        var employees = await context.Employees
            .Where(e => e.EstablishmentId == establishment.Id && e.DeletedAt == null && e.AppUserId == null)
            .ToListAsync();

        if (!employees.Any()) return;

        var now = DateTime.UtcNow;
        var months = new[]
        {
            new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-1),
            new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc),
            new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(1),
        };

        // Skip if shifts already exist for the current month
        var currentMonthStart = months[1];
        var currentMonthEnd = currentMonthStart.AddMonths(1);
        var exists = await context.Shifts
            .AnyAsync(s => s.EstablishmentId == establishment.Id
                && s.StartTime >= currentMonthStart
                && s.StartTime < currentMonthEnd
                && s.DeletedAt == null);
        if (exists) return;

        // Shift templates: (startHour, endHour, role, breakMinutes)
        (int Start, int End, string Role, int Break)[] templates =
        [
            (8,  16, "Barista", 30),
            (10, 18, "Barista", 30),
            (14, 22, "Barista", 30),
            (9,  17, "Barista", 30),
        ];

        var rng = new Random(42); // deterministic seed for reproducibility
        var shifts = new List<Shift>();

        foreach (var monthStart in months)
        {
            var daysInMonth = DateTime.DaysInMonth(monthStart.Year, monthStart.Month);
            for (var d = 0; d < daysInMonth; d++)
            {
                var date = monthStart.AddDays(d);
                if (date.DayOfWeek == DayOfWeek.Sunday) continue; // closed Sundays

                // Assign 2–3 employees per day, rotating
                var dayEmployees = employees
                    .Skip((d * 2) % employees.Count)
                    .Take(Math.Min(3, employees.Count))
                    .ToList();

                for (var i = 0; i < dayEmployees.Count; i++)
                {
                    var emp = dayEmployees[i];
                    var tmpl = templates[i % templates.Length];

                    // Past shifts are Completed, future are Scheduled
                    var shiftStart = date.AddHours(tmpl.Start);
                    var status = shiftStart < now ? ShiftStatus.Completed : ShiftStatus.Scheduled;
                    var isPublished = shiftStart < now.AddDays(14); // publish up to 2 weeks ahead

                    shifts.Add(new Shift
                    {
                        EstablishmentId = establishment.Id,
                        EmployeeId = emp.Id,
                        StartTime = shiftStart,
                        EndTime = date.AddHours(tmpl.End),
                        UnpaidBreakMinutes = tmpl.Break,
                        ShiftRole = tmpl.Role,
                        Area = establishment.Name,
                        IsPublished = isPublished,
                        Status = status,
                        PayMultiplier = 1.0m,
                    });
                }
            }
        }

        context.Shifts.AddRange(shifts);
        await context.SaveChangesAsync();

        // ── Leave requests ────────────────────────────────────────────────
        // Skip if any requests already exist for this establishment
        var hasRequests = await context.Requests
            .AnyAsync(r => r.EstablishmentId == establishment.Id);
        if (hasRequests) return;

        if (employees.Count < 2) return;

        var emp0 = employees[0];
        var emp1 = employees[1];
        var emp2 = employees.Count > 2 ? employees[2] : employees[0];

        var requests = new List<Request>
        {
            // Approved vacation next month
            new()
            {
                EstablishmentId = establishment.Id,
                RequesterId = emp0.Id,
                Type = RequestType.TimeOff,
                Status = RequestStatus.Approved,
                StartDateTime = months[2].AddDays(5),
                EndDateTime = months[2].AddDays(9),
                Reason = "Puhkus",
                CreatedAt = now.AddDays(-10),
                ProcessedAt = now.AddDays(-8),
            },
            // Pending sick leave this month
            new()
            {
                EstablishmentId = establishment.Id,
                RequesterId = emp1.Id,
                Type = RequestType.SickLeave,
                Status = RequestStatus.Pending,
                StartDateTime = months[1].AddDays(14),
                EndDateTime = months[1].AddDays(16),
                Reason = "Haige",
                CreatedAt = now.AddDays(-3),
            },
            // Approved day off last month
            new()
            {
                EstablishmentId = establishment.Id,
                RequesterId = emp2.Id,
                Type = RequestType.DayOff,
                Status = RequestStatus.Approved,
                StartDateTime = months[0].AddDays(10),
                EndDateTime = months[0].AddDays(10),
                Reason = "Isiklik",
                CreatedAt = months[0].AddDays(5),
                ProcessedAt = months[0].AddDays(6),
            },
            // Declined study leave
            new()
            {
                EstablishmentId = establishment.Id,
                RequesterId = emp0.Id,
                Type = RequestType.StudyLeave,
                Status = RequestStatus.Declined,
                StartDateTime = months[1].AddDays(20),
                EndDateTime = months[1].AddDays(21),
                Reason = "Eksamid",
                CreatedAt = now.AddDays(-7),
                ProcessedAt = now.AddDays(-5),
                ManagerComment = "Ei ole võimalik sel perioodil",
            },
        };

        context.Requests.AddRange(requests);
        await context.SaveChangesAsync();
    }

    private static Employee CreateEmployee(
        int establishmentId, string? appUserId,
        string firstName, string lastName,
        string jobTitle, int maxHoursPerWeek,
        DateTime? employmentDate = null,
        string? inviteEmail = null,
        string? employeeCode = null)
    {
        return new Employee
        {
            EstablishmentId = establishmentId,
            AppUserId = appUserId,
            FirstName = firstName,
            LastName = lastName,
            JobTitle = jobTitle,
            InviteEmail = inviteEmail ?? string.Empty,
            EmploymentDate = employmentDate ?? new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Status = EmployeeStatus.Active,
            MinHoursPerWeek = 0,
            MaxHoursPerWeek = maxHoursPerWeek,
            EmployeeCode = employeeCode ?? Guid.NewGuid().ToString("N")[..8].ToUpper(),
        };
    }

    private static void AddPayroll(
        GraafikudDbContext context,
        int employeeId, int payrollPeriodId,
        decimal baseSalary, SalaryType salaryType)
    {
        context.PayrollItems.Add(new PayrollItems
        {
            EmployeeId = employeeId,
            PayrollPeriodId = payrollPeriodId,
            BaseSalary = baseSalary,
            SalaryType = salaryType,
            OvertimeMultiplier = 1.5m,
            HolidayMultiplier = 1.5m,
            VacationMultiplier = 1.0m,
            StudyLeaveMultiplier = 1.0m,
            SickLeaveMultiplier = 0.7m,
            TaxRate = 22m,
            TaxFreeAmount = 654m,
            HasJoinedPensionIIFund = true,
            PensionIIFundRate = 2m,
            PensionIIIFundContributionType = PensionIIIFundContributionType.FixedSum,
            PensionIIIFundContributionValue = 0m,
        });
    }
}
