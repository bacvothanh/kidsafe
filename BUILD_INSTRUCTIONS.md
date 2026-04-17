# KidSafe - Build Instructions

## Current Status

The application structure is complete with all layers implemented:
- ? Domain Layer (Entities & Interfaces)
- ? Infrastructure Layer (Repositories & Database)
- ? Application Layer (Services & Background Monitoring)
- ? UI Layer (Views & ViewModels with MVVM)

## Known Issue

The CommunityToolkit.Mvvm source generator requires a successful compilation to generate properties from `[ObservableProperty]` attributes. This creates a chicken-and-egg problem where:
1. The code references properties that don't exist yet (e.g., `IsBusy`, `ErrorMessage`)
2. The source generator can't run until compilation succeeds
3. Compilation fails because those properties don't exist

## Solution Steps

### Step 1: Temporarily Comment Out Property Usages

The source generator will create these properties:
- In `ViewModelBase`: `IsBusy`, `ErrorMessage`
- In ViewModels: Properties like `TodayTotalMinutes`, `Apps`, `Rules`, etc.

### Step 2: Build to Generate Properties

```bash
dotnet build
```

This will trigger the source generators to create the properties.

### Step 3: Uncomment and Rebuild

Once the source generator has run, the properties will exist and the code will compile successfully.

## Alternative: Manual Property Definition

If the source generator continues to have issues, you can manually define properties instead of using `[ObservableProperty]`:

```csharp
// Instead of:
[ObservableProperty]
private bool isBusy;

// Use:
private bool _isBusy;
public bool IsBusy
{
    get => _isBusy;
    set => SetProperty(ref _isBusy, value);
}
```

## Database Migration

Once the build succeeds:

```bash
cd KidSafe.WPF
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Running the Application

```bash
dotnet run
```

## Testing Checklist

After successful build:
1. ? Application starts without errors
2. ? Database is created in `%LOCALAPPDATA%\KidSafe\`
3. ? Dashboard loads
4. ? Can add new applications
5. ? Can create rules
6. ? Process monitoring works
7. ? Usage tracking functions
8. ? Time limits are enforced

## File Structure Summary

```
KidSafe.WPF/
??? Domain/
?   ??? Entities/
?   ?   ??? App.cs
?   ?   ??? UsageSession.cs
?   ?   ??? AppRule.cs
?   ?   ??? AppSettings.cs
?   ??? Interfaces/
?       ??? IProcessMonitorService.cs
?       ??? IUsageTrackerService.cs
?       ??? IRuleEngineService.cs
?       ??? IAppControlService.cs
?       ??? IAppRepository.cs
?       ??? IUsageSessionRepository.cs
?       ??? IAppRuleRepository.cs
??? Infrastructure/
?   ??? Data/
?   ?   ??? KidSafeDbContext.cs
?   ?   ??? DatabaseInitializer.cs
?   ??? Repositories/
?       ??? AppRepository.cs
?       ??? UsageSessionRepository.cs
?       ??? AppRuleRepository.cs
??? Application/
?   ??? Services/
?       ??? ProcessMonitorService.cs
?       ??? UsageTrackerService.cs
?       ??? RuleEngineService.cs
?       ??? AppControlService.cs
?       ??? AppMonitoringCoordinator.cs
??? ViewModels/
?   ??? ViewModelBase.cs
?   ??? MainViewModel.cs
?   ??? DashboardViewModel.cs
?   ??? AppManagementViewModel.cs
?   ??? RulesManagementViewModel.cs
?   ??? UsageHistoryViewModel.cs
??? Views/
?   ??? DashboardView.xaml(.cs)
?   ??? AppManagementView.xaml(.cs)
?   ??? RulesManagementView.xaml(.cs)
?   ??? UsageHistoryView.xaml(.cs)
??? Converters/
?   ??? MinutesToHoursConverter.cs
??? MainWindow.xaml(.cs)
??? App.xaml(.cs)
```

## Key Features Implemented

1. **Process Monitoring** - Real-time detection of running applications
2. **Usage Tracking** - Session-based tracking with start/end times
3. **Rule Engine** - Daily/weekly time limits with warning thresholds
4. **App Control** - Graceful closing with force-kill fallback
5. **Dashboard** - Visual overview of usage statistics
6. **App Management** - Add/remove/configure applications
7. **Rules Management** - Create and manage time limit rules
8. **Usage History** - Detailed session history with filtering
9. **Background Service** - Continuous monitoring via hosted service
10. **Logging** - Comprehensive logging with Serilog

## Technologies Used

- .NET 8
- WPF
- Entity Framework Core 8.0
- SQLite
- CommunityToolkit.Mvvm 8.4.2
- Serilog
- Microsoft.Extensions.Hosting

## Next Steps

1. Fix the source generator issue
2. Run database migrations
3. Test all features
4. Add unit tests
5. Implement password protection
6. Add export functionality
7. Create installer package
