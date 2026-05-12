using Graafikud.Api.Models;
using Graafikud.Api.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Graafikud.Api.Data;

public class GraafikudDbContext : IdentityDbContext<AppUser>
{
    public GraafikudDbContext(DbContextOptions<GraafikudDbContext> options) : base(options)
    {
    }

    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<AppUserNotification> AppUserNotifications => Set<AppUserNotification>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<AvailabilityException> AvailabilityExceptions => Set<AvailabilityException>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeRole> EmployeeRoles => Set<EmployeeRole>();
    public DbSet<Establishment> Establishments => Set<Establishment>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<ExternalLogin> ExternalLogins => Set<ExternalLogin>();
    public DbSet<EmailConfirmationChallenge> EmailConfirmationChallenges => Set<EmailConfirmationChallenge>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<OperatingHours> OperatingHours => Set<OperatingHours>();
    public DbSet<PayrollItems> PayrollItems => Set<PayrollItems>();
    public DbSet<PayrollPeriod> PayrollPeriods => Set<PayrollPeriod>();
    public DbSet<Request> Requests => Set<Request>();
    public DbSet<JobRole> JobRoles => Set<JobRole>();
    public DbSet<Shift> Shifts => Set<Shift>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUserNotification>()
            .HasKey(aun => new { aun.AppUserId, aun.NotificationId });
        
        builder.Entity<EmployeeRole>()
            .HasKey(er => new { er.EmployeeId, er.RoleId });

        builder.Entity<Establishment>()
            .HasOne(e => e.Address)
            .WithOne(a => a.Establishment)
            .HasForeignKey<Address>(a => a.EstablishmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Establishment>()
            .HasMany(e => e.OperatingHours)
            .WithOne()
            .HasForeignKey(o => o.EstablishmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Establishment>()
            .HasMany(e => e.Employees)
            .WithOne(e => e.Establishment)
            .HasForeignKey(e => e.EstablishmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Employee>()
            .HasOne(e => e.AppUser)
            .WithMany()
            .HasForeignKey(e => e.AppUserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Employee>()
            .HasQueryFilter(e => e.DeletedAt == null);

        builder.Entity<Employee>()
            .HasOne(e => e.PayrollItems)
            .WithOne(pi => pi.Employee)
            .HasForeignKey<PayrollItems>(pi => pi.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Shift>()
            .HasOne(s => s.Employee)
            .WithMany(e => e.Shifts)
            .HasForeignKey(s => s.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Shift>()
            .HasOne(s => s.Establishment)
            .WithMany()
            .HasForeignKey(s => s.EstablishmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Shift>()
            .HasQueryFilter(s => s.DeletedAt == null);

        builder.Entity<Shift>()
            .ToTable(t => t.HasCheckConstraint("CK_Shift_EndTime", "\"EndTime\" > \"StartTime\""));

        builder.Entity<AttendanceRecord>()
            .HasOne(ar => ar.Shift)
            .WithOne(s => s.AttendanceRecord)
            .HasForeignKey<AttendanceRecord>(ar => ar.ShiftId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<AvailabilityException>()
            .HasOne(ae => ae.Employee)
            .WithMany(e => e.AvailabilityExceptions)
            .HasForeignKey(ae => ae.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<AvailabilityException>()
            .HasOne(ae => ae.Establishment)
            .WithMany(e => e.AvailabilityExceptions)
            .HasForeignKey(ae => ae.EstablishmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Request>()
            .HasOne(r => r.Requester)
            .WithMany(e => e.Requests)
            .HasForeignKey(r => r.RequesterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Request>()
            .HasOne(r => r.Establishment)
            .WithMany(e => e.Requests)
            .HasForeignKey(r => r.EstablishmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Request>()
            .HasMany(r => r.TargetEmployees)
            .WithMany()
            .UsingEntity("RequestTargetEmployee");

        builder.Entity<PayrollItems>()
            .HasOne(pi => pi.PayrollPeriod)
            .WithMany(pp => pp.PayrollItems)
            .HasForeignKey(pi => pi.PayrollPeriodId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Establishment>()
            .HasOne(e => e.PayrollPeriod)
            .WithMany()
            .HasForeignKey(e => e.PayrollPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<AttendanceRecord>()
            .Property(ar => ar.ArrivalTime)
            .HasConversion<string>();

        builder.Entity<AvailabilityException>()
            .Property(ae => ae.Recurring)
            .HasConversion<string>();

        builder.Entity<AvailabilityException>()
            .Property(ae => ae.Status)
            .HasConversion<string>();

        builder.Entity<Establishment>()
            .Property(e => e.SchedulingPeriod)
            .HasConversion<string>();

        builder.Entity<Establishment>()
            .Property(e => e.Status)
            .HasConversion<string>();

        builder.Entity<Notification>()
            .Property(n => n.Type)
            .HasConversion<string>();

        builder.Entity<OperatingHours>()
            .Property(oh => oh.DayOfWeek)
            .HasConversion<string>();

        builder.Entity<PayrollItems>()
            .Property(pi => pi.SalaryType)
            .HasConversion<string>();

        builder.Entity<PayrollItems>()
            .Property(pi => pi.PensionIIIFundContributionType)
            .HasConversion<string>();

        builder.Entity<PayrollPeriod>()
            .Property(pp => pp.Status)
            .HasConversion<string>();

        builder.Entity<Request>()
            .Property(r => r.Type)
            .HasConversion<string>();

        builder.Entity<Request>()
            .Property(r => r.Status)
            .HasConversion<string>();
            
        builder.Entity<Shift>()
            .Property(s => s.Status)
            .HasConversion<string>();

        builder.Entity<AppUser>(entity =>
        {
            entity.Property(u => u.FirstName)
                .HasMaxLength(100);

            entity.Property(u => u.LastName)
                .HasMaxLength(100);

            entity.Property(u => u.PasswordHash)
                .IsRequired(false);

            entity.Property(u => u.Status)
                .HasConversion<int>()
                .HasDefaultValue(AppUserStatus.PendingVerification);

            entity.Property(u => u.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.HasMany(u => u.ExternalLogins)
                .WithOne(l => l.AppUser)
                .HasForeignKey(l => l.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(u => u.EmailConfirmationChallenges)
                .WithOne(c => c.AppUser)
                .HasForeignKey(c => c.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ExternalLogin>(entity =>
        {
            entity.Property(e => e.Provider)
                .HasConversion<int>();

            entity.Property(e => e.ProviderUserId)
                .HasMaxLength(200);

            entity.Property(e => e.ProviderEmail)
                .HasMaxLength(320);

            entity.HasIndex(e => new { e.Provider, e.ProviderUserId })
                .IsUnique();

            entity.HasIndex(e => e.AppUserId);
        });

        builder.Entity<EmailConfirmationChallenge>(entity =>
        {
            entity.Property(e => e.Purpose)
                .HasConversion<int>();

            entity.Property(e => e.Email)
                .HasMaxLength(320);

            entity.Property(e => e.CodeHash)
                .HasMaxLength(200);

            entity.HasIndex(e => e.AppUserId);
            entity.HasIndex(e => new { e.AppUserId, e.Purpose, e.CreatedAt });
            entity.HasIndex(e => new { e.AppUserId, e.Purpose, e.ExpireDate });
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(e => e.TokenHash)
                .IsUnique();

            entity.HasIndex(e => e.AppUserId);

            entity.HasOne(e => e.AppUser)
                .WithMany()
                .HasForeignKey(e => e.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        List<IdentityRole> roles = new List<IdentityRole>
        {
            new IdentityRole
            {
                Id = "7d9b7113-a8f8-4035-99a7-a20dd400f6a3",
                Name = "Admin",
                NormalizedName = "ADMIN"
            },
            new IdentityRole
            {
                Id = "bd2bcf0c-20db-474f-8407-5a6b159518bb",
                Name = "User",
                NormalizedName = "USER"
            },
        };
        builder.Entity<IdentityRole>().HasData(roles);
    }
}
