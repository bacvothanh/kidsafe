using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using System.IO;

namespace KidSafe.WPF.Infrastructure.Data;

/// <summary>
/// Database initializer and migration handler
/// </summary>
public static class DatabaseInitializer
{
    /// <summary>
    /// Initialize the database, apply migrations, and seed data
    /// </summary>
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        try
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<KidSafeDbContext>();

            Log.Information("Starting database initialization...");

            // Create database if it doesn't exist and apply migrations
            await context.Database.MigrateAsync();

            Log.Information("Database initialized successfully");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "An error occurred while initializing the database");
            throw;
        }
    }

    /// <summary>
    /// Get the database file path
    /// </summary>
    public static string GetDatabasePath()
    {
        var appDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var kidSafeFolder = Path.Combine(appDataFolder, "KidSafe");
        
        if (!Directory.Exists(kidSafeFolder))
        {
            Directory.CreateDirectory(kidSafeFolder);
        }

        return Path.Combine(kidSafeFolder, "kidsafe.db");
    }
}
