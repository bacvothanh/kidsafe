using Microsoft.EntityFrameworkCore;
using KidSafe.WPF.Domain.Entities;
using AppEntity = KidSafe.WPF.Domain.Entities.App;

namespace KidSafe.WPF.Infrastructure.Data;

/// <summary>
/// Database context for KidSafe application
/// </summary>
public class KidSafeDbContext : DbContext
{
    public KidSafeDbContext(DbContextOptions<KidSafeDbContext> options) : base(options)
    {
    }

    public DbSet<AppEntity> Apps { get; set; }
    public DbSet<UsageSession> UsageSessions { get; set; }
    public DbSet<AppRule> AppRules { get; set; }
    public DbSet<AppSettings> AppSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // App configuration
        modelBuilder.Entity<AppEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ProcessName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ExecutablePath).HasMaxLength(500);
            entity.Property(e => e.IconPath).HasMaxLength(500);
            entity.HasIndex(e => e.ProcessName);
            
            entity.HasMany(e => e.UsageSessions)
                .WithOne(e => e.App)
                .HasForeignKey(e => e.AppId)
                .OnDelete(DeleteBehavior.Cascade);
                
            entity.HasMany(e => e.Rules)
                .WithOne(e => e.App)
                .HasForeignKey(e => e.AppId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UsageSession configuration
        modelBuilder.Entity<UsageSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.WindowTitle).HasMaxLength(500);
            entity.HasIndex(e => e.StartTime);
            entity.HasIndex(e => new { e.AppId, e.StartTime });
        });

        // AppRule configuration
        modelBuilder.Entity<AppRule>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.AppId);
            entity.HasIndex(e => e.IsEnabled);
        });

        // AppSettings configuration
        modelBuilder.Entity<AppSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Value).IsRequired();
            entity.HasIndex(e => e.Key).IsUnique();
        });

        // Seed initial data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed a global rule (no specific app, applies to all)
        modelBuilder.Entity<AppRule>().HasData(
            new AppRule
            {
                Id = 1,
                AppId = null,
                DailyLimitMinutes = 0, // No limit by default
                WeeklyLimitMinutes = 0,
                IsEnabled = false,
                WarningThresholdPercent = 80,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed default settings
        modelBuilder.Entity<AppSettings>().HasData(
            new AppSettings
            {
                Id = 1,
                Key = "MonitoringEnabled",
                Value = "true",
                UpdatedAt = DateTime.UtcNow
            },
            new AppSettings
            {
                Id = 2,
                Key = "ParentPasswordHash",
                Value = "",
                UpdatedAt = DateTime.UtcNow
            }
        );
    }
}
