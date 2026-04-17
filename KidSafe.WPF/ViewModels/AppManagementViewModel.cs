using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KidSafe.WPF.Domain.Interfaces;
using Serilog;
using AppEntity = KidSafe.WPF.Domain.Entities.App;

namespace KidSafe.WPF.ViewModels;

/// <summary>
/// View model for managing applications
/// </summary>
public partial class AppManagementViewModel : ViewModelBase
{
    private readonly IAppRepository _appRepository;
    
    [ObservableProperty]
    private ObservableCollection<AppDisplay> apps = new();
    
    [ObservableProperty]
    private AppDisplay? selectedApp;
    
    [ObservableProperty]
    private string newAppName = string.Empty;
    
    [ObservableProperty]
    private string newAppProcessName = string.Empty;

    public AppManagementViewModel(IAppRepository appRepository)
    {
        _appRepository = appRepository;
    }

    [RelayCommand]
    private async Task LoadAppsAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var apps = await _appRepository.GetAllAsync();
            
            Apps.Clear();
            foreach (var app in apps)
            {
                Apps.Add(new AppDisplay
                {
                    Id = app.Id,
                    Name = app.Name,
                    ProcessName = app.ProcessName,
                    IsAllowed = app.IsAllowed,
                    IsMonitored = app.IsMonitored,
                    ExecutablePath = app.ExecutablePath ?? ""
                });
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error loading apps");
            ErrorMessage = "Failed to load applications";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddAppAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(NewAppName) || string.IsNullOrWhiteSpace(NewAppProcessName))
            {
                ErrorMessage = "Please enter app name and process name";
                return;
            }

            IsBusy = true;
            ErrorMessage = null;

            var app = new AppEntity
            {
                Name = NewAppName,
                ProcessName = NewAppProcessName,
                IsAllowed = true,
                IsMonitored = true
            };

            await _appRepository.AddAsync(app);
            
            // Clear form
            NewAppName = string.Empty;
            NewAppProcessName = string.Empty;
            
            // Reload list
            await LoadAppsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error adding app");
            ErrorMessage = "Failed to add application";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ToggleAllowedAsync(AppDisplay appDisplay)
    {
        try
        {
            var app = await _appRepository.GetByIdAsync(appDisplay.Id);
            if (app == null) return;

            app.IsAllowed = !app.IsAllowed;
            await _appRepository.UpdateAsync(app);
            
            appDisplay.IsAllowed = app.IsAllowed;
            
            Log.Information("Toggled allowed status for {AppName} to {IsAllowed}", app.Name, app.IsAllowed);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error toggling app allowed status");
            ErrorMessage = "Failed to update application";
        }
    }

    [RelayCommand]
    private async Task ToggleMonitoredAsync(AppDisplay appDisplay)
    {
        try
        {
            var app = await _appRepository.GetByIdAsync(appDisplay.Id);
            if (app == null) return;

            app.IsMonitored = !app.IsMonitored;
            await _appRepository.UpdateAsync(app);
            
            appDisplay.IsMonitored = app.IsMonitored;
            
            Log.Information("Toggled monitored status for {AppName} to {IsMonitored}", app.Name, app.IsMonitored);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error toggling app monitored status");
            ErrorMessage = "Failed to update application";
        }
    }

    [RelayCommand]
    private async Task DeleteAppAsync(AppDisplay appDisplay)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;

            await _appRepository.DeleteAsync(appDisplay.Id);
            
            Apps.Remove(appDisplay);
            
            Log.Information("Deleted app {AppName}", appDisplay.Name);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error deleting app");
            ErrorMessage = "Failed to delete application";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public partial class AppDisplay : ObservableObject
{
    public int Id { get; set; }
    
    [ObservableProperty]
    private string name = string.Empty;
    
    [ObservableProperty]
    private string processName = string.Empty;
    
    [ObservableProperty]
    private bool isAllowed;
    
    [ObservableProperty]
    private bool isMonitored;
    
    [ObservableProperty]
    private string executablePath = string.Empty;
    
    public string Status => IsAllowed ? "Allowed" : "Blocked";
    public string MonitorStatus => IsMonitored ? "Monitored" : "Not Monitored";
}
