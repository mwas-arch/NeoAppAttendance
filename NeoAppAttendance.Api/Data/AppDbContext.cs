using Microsoft.EntityFrameworkCore;
using NeoAppAttendance.Api.Models.Entities;

namespace NeoAppAttendance.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Station> Stations => Set<Station>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Company>()
            .HasIndex(x => x.RegistrationNumber)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(x => new { x.CompanyId, x.EmployeeNumber })
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasOne(x => x.ManagerUser)
            .WithMany()
            .HasForeignKey(x => x.ManagerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Station>()
            .HasOne(x => x.CreatedByUser)
            .WithMany()
            .HasForeignKey(x => x.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Attendance>()
            .HasOne(x => x.Employee)
           .WithMany()
           .HasForeignKey(x => x.EmployeeId)
           .OnDelete(DeleteBehavior.Restrict);

       modelBuilder.Entity<Attendance>()
           .HasOne(x => x.ClockInStation)
            .WithMany()
            .HasForeignKey(x => x.ClockInStationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Attendance>()
            .HasOne(x => x.ClockOutStation)
            .WithMany()
            .HasForeignKey(x => x.ClockOutStationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Attendance>()
            .HasIndex(x => new { x.EmployeeId, x.ClockInUtc });

        modelBuilder.Entity<Attendance>()
            .HasIndex(x => new { x.CompanyId, x.ClockInUtc });
    }
}
