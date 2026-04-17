using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KidSafe.WPF.Domain.Interfaces;
using Serilog;
using AppEntity = KidSafe.WPF.Domain.Entities.App;

namespace KidSafe.WPF.ViewModels;

/// <summary>
/// View model for viewing usage history
/// </summary>
public partial class UsageHistoryViewModel : ViewModelBase
{
    private readonly IUsageTrackerService _usageTracker;
    private readonly IAppRepository _appRepository;
    
    [ObservableProperty]
    private ObservableCollection<UsageSessionDisplay> sessions = new();
    
    [ObservableProperty]
    private ObservableCollection<AppDisplay> availableApps = new();
    
    [ObservableProperty]
    private DateTime startDate = DateTime.Today.AddDays(-7);
    
    [ObservableProperty]
    private DateTime endDate = DateTime.Today.AddDays(1);
    
    [ObservableProperty]
    private int? selectedAppId;
    
    [ObservableProperty]
    private int totalMinutes;
    
    [ObservableProperty]
    private int totalSessions;

    public UsageHistoryViewModel(
        IUsageTrackerService usageTracker,
        IAppRepository appRepository)
    {
        _usageTracker = usageTracker;
        _appRepository = appRepository;
    }

    [RelayCommand]
    private async Task LoadHistoryAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;

            // Load available apps for filter
            var apps = await _appRepository.GetAllAsync();
            AvailableApps.Clear();
            AvailableApps.Add(new AppDisplay { Id = 0, Name = "All Applications" });
            
            foreach (var app in apps)
            {
                AvailableApps.Add(new AppDisplay
                {
                    Id = app.Id,
                    Name = app.Name,
                    ProcessName = app.ProcessName
                });
            }

            // Load sessions
            var sessions = await _usageTracker.GetUsageHistoryAsync(
                StartDate, 
                EndDate, 
                SelectedAppId > 0 ? SelectedAppId : null);
            
            Sessions.Clear();
            TotalMinutes = 0;
            
            foreach (var session in sessions.OrderByDescending(s => s.StartTime))
            {
                Sessions.Add(new UsageSessionDisplay
                {
                    AppName = session.App?.Name ?? "Unknown",
                    StartTime = session.StartTime,
                    EndTime = session.EndTime,
                    DurationMinutes = session.DurationMinutes,
                    WindowTitle = session.WindowTitle ?? ""
                });
                
                TotalMinutes += session.DurationMinutes;
            }
            
            TotalSessions = Sessions.Count;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error loading usage history");
            ErrorMessage = "Failed to load usage history";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ApplyFilterAsync()
    {
        await LoadHistoryAsync();
    }

    [RelayCommand]
    private void SetTodayFilter()
    {
        StartDate = DateTime.Today;
        EndDate = DateTime.Today.AddDays(1);
    }

    [RelayCommand]
    private void SetWeekFilter()
    {
        StartDate = DateTime.Today.AddDays(-7);
        EndDate = DateTime.Today.AddDays(1);
    }

    [RelayCommand]
    private void SetMonthFilter()
    {
        StartDate = DateTime.Today.AddMonths(-1);
        EndDate = DateTime.Today.AddDays(1);
    }

    public string TotalTimeDisplay => $"{TotalMinutes / 60}h {TotalMinutes % 60}m";
}
