using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using KidSafe.WPF.Application.Services;
using KidSafe.WPF.Domain.Interfaces;
using KidSafe.WPF.Infrastructure.Data;
using KidSafe.WPF.Infrastructure.Repositories;
using KidSafe.WPF.ViewModels;

namespace KidSafe.WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private IHost? _host;

        public App()
        {
            // Configure Serilog
            var logPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "KidSafe",
                "Logs",
                "kidsafe-.log");

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(logPath, 
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30)
                .CreateLogger();

            Log.Information("KidSafe Application Starting...");
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                // Build the host
                _host = Host.CreateDefaultBuilder()
                    .ConfigureServices((context, services) =>
                    {
                        // Database
                        services.AddDbContext<KidSafeDbContext>(options =>
                        {
                            var dbPath = DatabaseInitializer.GetDatabasePath();
                            options.UseSqlite($"Data Source={dbPath}");
                        });

                        // Repositories
                        services.AddScoped<IAppRepository, AppRepository>();
                        services.AddScoped<IUsageSessionRepository, UsageSessionRepository>();
                        services.AddScoped<IAppRuleRepository, AppRuleRepository>();

                        // Services
                        services.AddSingleton<IProcessMonitorService, ProcessMonitorService>();
                        services.AddScoped<IUsageTrackerService, UsageTrackerService>();
                        services.AddScoped<IRuleEngineService, RuleEngineService>();
                        services.AddSingleton<IAppControlService, AppControlService>();

                        // Background service
                        services.AddHostedService<AppMonitoringCoordinator>();

                        // ViewModels
                        services.AddSingleton<MainViewModel>();
                        services.AddTransient<DashboardViewModel>();
                        services.AddTransient<AppManagementViewModel>();
                        services.AddTransient<RulesManagementViewModel>();
                        services.AddTransient<UsageHistoryViewModel>();

                        // Windows
                        services.AddTransient<MainWindow>();
                    })
                    .Build();

                // Initialize database
                await DatabaseInitializer.InitializeAsync(_host.Services);

                // Start the host (this starts background services)
                await _host.StartAsync();

                // Show main window
                var mainWindow = _host.Services.GetRequiredService<MainWindow>();
                var mainViewModel = _host.Services.GetRequiredService<MainViewModel>();
                mainWindow.DataContext = mainViewModel;
                mainWindow.Show();

                await mainViewModel.InitializeAsync();

                Log.Information("KidSafe Application Started Successfully");
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application failed to start");
                MessageBox.Show($"Failed to start application: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            try
            {
                if (_host != null)
                {
                    await _host.StopAsync(TimeSpan.FromSeconds(5));
                    _host.Dispose();
                }

                Log.Information("KidSafe Application Stopped");
                Log.CloseAndFlush();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error during application shutdown");
            }

            base.OnExit(e);
        }
    }
}
