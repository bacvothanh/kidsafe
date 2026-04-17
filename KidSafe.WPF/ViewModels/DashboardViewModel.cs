using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KidSafe.WPF.Domain.Interfaces;
using Serilog;
using AppEntity = KidSafe.WPF.Domain.Entities.App;

namespace KidSafe.WPF.ViewModels;

/// <summary>
/// View model for the main dashboard
/// </summary>
public partial class DashboardViewModel : ViewModelBase
{
    private readonly IUsageTrackerService _usageTracker;
    private readonly IAppRepository _appRepository;
    
    [ObservableProperty]
    private int todayTotalMinutes;
    
    [ObservableProperty]
    private int weekTotalMinutes;
    
    [ObservableProperty]
    private ObservableCollection<AppUsageSummary> topApps = new();
    
    [ObservableProperty]
    private ObservableCollection<UsageSessionDisplay> recentSessions = new();

    public DashboardViewModel(
        IUsageTrackerService usageTracker,
        IAppRepository appRepository)
    {
        _usageTracker = usageTracker;
        _appRepository = appRepository;
    }

    [RelayCommand]
    private async Task LoadDashboardAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;

            // Load today's total usage
            TodayTotalMinutes = await _usageTracker.GetTodayTotalUsageMinutesAsync();
            
            // Load week's total usage
            WeekTotalMinutes = await _usageTracker.GetWeekTotalUsageMinutesAsync();
            
            // Load top apps
            await LoadTopAppsAsync();
            
            // Load recent sessions
            await LoadRecentSessionsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error loading dashboard");
            ErrorMessage = "Failed to load dashboard data";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadTopAppsAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        
        var sessions = await _usageTracker.GetUsageHistoryAsync(today, tomorrow);
        
        var appUsage = sessions
            .GroupBy(s => s.AppId)
            .Select(g => new
            {
                AppId = g.Key,
                TotalMinutes = g.Sum(s => s.DurationMinutes)
            })
            .OrderByDescending(x => x.TotalMinutes)
            .Take(5);
        
        TopApps.Clear();
        
        foreach (var usage in appUsage)
        {
            var app = await _appRepository.GetByIdAsync(usage.AppId);
            if (app != null)
            {
                TopApps.Add(new AppUsageSummary
                {
                    AppName = app.Name,
                    TotalMinutes = usage.TotalMinutes,
                    PercentageOfDay = (usage.TotalMinutes / 1440.0) * 100 // 1440 minutes in a day
                });
            }
        }
    }

    private async Task LoadRecentSessionsAsync()
    {
        var today = DateTime.Today;
        var sessions = await _usageTracker.GetUsageHistoryAsync(today, DateTime.Now);
        
        RecentSessions.Clear();
        
        foreach (var session in sessions.OrderByDescending(s => s.StartTime).Take(10))
        {
            RecentSessions.Add(new UsageSessionDisplay
            {
                AppName = session.App?.Name ?? "Unknown",
                StartTime = session.StartTime,
                EndTime = session.EndTime,
                DurationMinutes = session.DurationMinutes,
                WindowTitle = session.WindowTitle ?? ""
            });
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadDashboardAsync();
    }
}

public class AppUsageSummary
{
    public string AppName { get; set; } = string.Empty;
    public int TotalMinutes { get; set; }
    public double PercentageOfDay { get; set; }
    
    public string DisplayTime => $"{TotalMinutes / 60}h {TotalMinutes % 60}m";
}

public class UsageSessionDisplay
{
    public string AppName { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int DurationMinutes { get; set; }
    public string WindowTitle { get; set; } = string.Empty;
    
    public string DisplayDuration => $"{DurationMinutes / 60}h {DurationMinutes % 60}m";
    public string Status => EndTime.HasValue ? "Completed" : "Active";
}
