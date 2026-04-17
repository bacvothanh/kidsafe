using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KidSafe.WPF.Domain.Entities;
using KidSafe.WPF.Domain.Interfaces;
using Serilog;
using AppEntity = KidSafe.WPF.Domain.Entities.App;

namespace KidSafe.WPF.ViewModels;

/// <summary>
/// View model for managing rules and time limits
/// </summary>
public partial class RulesManagementViewModel : ViewModelBase
{
    private readonly IAppRuleRepository _ruleRepository;
    private readonly IAppRepository _appRepository;
    
    [ObservableProperty]
    private ObservableCollection<RuleDisplay> rules = new();
    
    [ObservableProperty]
    private ObservableCollection<AppDisplay> availableApps = new();
    
    [ObservableProperty]
    private RuleDisplay? selectedRule;
    
    [ObservableProperty]
    private int? selectedAppId;
    
    [ObservableProperty]
    private int dailyLimitMinutes;
    
    [ObservableProperty]
    private int weeklyLimitMinutes;
    
    [ObservableProperty]
    private int warningThresholdPercent = 80;

    public RulesManagementViewModel(
        IAppRuleRepository ruleRepository,
        IAppRepository appRepository)
    {
        _ruleRepository = ruleRepository;
        _appRepository = appRepository;
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;

            // Load rules
            var rules = await _ruleRepository.GetAllAsync();
            Rules.Clear();
            
            foreach (var rule in rules)
            {
                Rules.Add(new RuleDisplay
                {
                    Id = rule.Id,
                    AppId = rule.AppId,
                    AppName = rule.App?.Name ?? "Global Rule",
                    DailyLimitMinutes = rule.DailyLimitMinutes,
                    WeeklyLimitMinutes = rule.WeeklyLimitMinutes,
                    IsEnabled = rule.IsEnabled,
                    WarningThresholdPercent = rule.WarningThresholdPercent
                });
            }

            // Load available apps
            var apps = await _appRepository.GetAllAsync();
            AvailableApps.Clear();
            
            foreach (var app in apps)
            {
                AvailableApps.Add(new AppDisplay
                {
                    Id = app.Id,
                    Name = app.Name,
                    ProcessName = app.ProcessName
                });
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error loading rules");
            ErrorMessage = "Failed to load rules";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddRuleAsync()
    {
        try
        {
            if (DailyLimitMinutes <= 0 && WeeklyLimitMinutes <= 0)
            {
                ErrorMessage = "Please set at least one limit (daily or weekly)";
                return;
            }

            IsBusy = true;
            ErrorMessage = null;

            var rule = new AppRule
            {
                AppId = SelectedAppId,
                DailyLimitMinutes = DailyLimitMinutes,
                WeeklyLimitMinutes = WeeklyLimitMinutes,
                IsEnabled = true,
                WarningThresholdPercent = WarningThresholdPercent
            };

            await _ruleRepository.AddAsync(rule);
            
            // Clear form
            SelectedAppId = null;
            DailyLimitMinutes = 0;
            WeeklyLimitMinutes = 0;
            WarningThresholdPercent = 80;
            
            // Reload list
            await LoadDataAsync();
            
            Log.Information("Added new rule");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error adding rule");
            ErrorMessage = "Failed to add rule";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ToggleRuleAsync(RuleDisplay ruleDisplay)
    {
        try
        {
            var rule = await _ruleRepository.GetByIdAsync(ruleDisplay.Id);
            if (rule == null) return;

            rule.IsEnabled = !rule.IsEnabled;
            await _ruleRepository.UpdateAsync(rule);
            
            ruleDisplay.IsEnabled = rule.IsEnabled;
            
            Log.Information("Toggled rule {RuleId} to {IsEnabled}", rule.Id, rule.IsEnabled);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error toggling rule");
            ErrorMessage = "Failed to update rule";
        }
    }

    [RelayCommand]
    private async Task DeleteRuleAsync(RuleDisplay ruleDisplay)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = null;

            await _ruleRepository.DeleteAsync(ruleDisplay.Id);
            
            Rules.Remove(ruleDisplay);
            
            Log.Information("Deleted rule {RuleId}", ruleDisplay.Id);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error deleting rule");
            ErrorMessage = "Failed to delete rule";
        }
        finally
        {
            IsBusy = false;
        }
    }
}

public partial class RuleDisplay : ObservableObject
{
    public int Id { get; set; }
    public int? AppId { get; set; }
    
    [ObservableProperty]
    private string appName = string.Empty;
    
    [ObservableProperty]
    private int dailyLimitMinutes;
    
    [ObservableProperty]
    private int weeklyLimitMinutes;
    
    [ObservableProperty]
    private bool isEnabled;
    
    [ObservableProperty]
    private int warningThresholdPercent;
    
    public string DailyLimit => DailyLimitMinutes > 0 
        ? $"{DailyLimitMinutes / 60}h {DailyLimitMinutes % 60}m" 
        : "No limit";
    
    public string WeeklyLimit => WeeklyLimitMinutes > 0 
        ? $"{WeeklyLimitMinutes / 60}h {WeeklyLimitMinutes % 60}m" 
        : "No limit";
    
    public string Status => IsEnabled ? "Active" : "Inactive";
}
