using Microsoft.EntityFrameworkCore;
using VanguardATS.Domain.Entities;

namespace VanguardATS.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ApplicationUser> Users => Set<ApplicationUser>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<ApplicantProfile> ApplicantProfiles => Set<ApplicantProfile>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Company>()
            .HasOne(c => c.User)
            .WithOne(u => u.Company)
            .HasForeignKey<Company>(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ApplicantProfile>()
            .HasOne(p => p.User)
            .WithOne(u => u.ApplicantProfile)
            .HasForeignKey<ApplicantProfile>(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Job>()
            .Property(j => j.MinSalary)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Job>()
            .Property(j => j.MaxSalary)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Job>()
            .HasIndex(j => new { j.Title, j.Location, j.IsPublished });

        modelBuilder.Entity<JobApplication>()
            .HasIndex(a => new { a.JobId, a.ApplicantProfileId })
            .IsUnique();

        modelBuilder.Entity<JobApplication>()
            .HasOne(a => a.ApplicantProfile)
            .WithMany(p => p.Applications)
            .HasForeignKey(a => a.ApplicantProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}