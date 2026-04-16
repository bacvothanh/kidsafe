using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace KidSafe.WPF.ViewModels;

/// <summary>
/// Main view model for the application window
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase? _currentViewModel;
    
    [ObservableProperty]
    private string _title = "KidSafe - Parental Control";

    public DashboardViewModel DashboardViewModel { get; }
    public AppManagementViewModel AppManagementViewModel { get; }
    public RulesManagementViewModel RulesManagementViewModel { get; }
    public UsageHistoryViewModel UsageHistoryViewModel { get; }

    public MainViewModel(
        DashboardViewModel dashboardViewModel,
        AppManagementViewModel appManagementViewModel,
        RulesManagementViewModel rulesManagementViewModel,
        UsageHistoryViewModel usageHistoryViewModel)
    {
        DashboardViewModel = dashboardViewModel;
        AppManagementViewModel = appManagementViewModel;
        RulesManagementViewModel = rulesManagementViewModel;
        UsageHistoryViewModel = usageHistoryViewModel;

        // Set dashboard as default view
        CurrentViewModel = DashboardViewModel;
    }

    [RelayCommand]
    private async Task ShowDashboardAsync()
    {
        CurrentViewModel = DashboardViewModel;
        await DashboardViewModel.LoadDashboardCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task ShowAppManagementAsync()
    {
        CurrentViewModel = AppManagementViewModel;
        await AppManagementViewModel.LoadAppsCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task ShowRulesManagementAsync()
    {
        CurrentViewModel = RulesManagementViewModel;
        await RulesManagementViewModel.LoadDataCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task ShowUsageHistoryAsync()
    {
        CurrentViewModel = UsageHistoryViewModel;
        await UsageHistoryViewModel.LoadHistoryCommand.ExecuteAsync(null);
    }

    public async Task InitializeAsync()
    {
        await ShowDashboardAsync();
    }
}
