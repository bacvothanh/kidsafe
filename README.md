# KidSafe - Parental App Usage Control

A production-ready Windows desktop application for parental control that monitors, limits, and controls children's application usage.

## ?? Features

### Core Functionality
- ? **Real-time Process Monitoring** - Detects and tracks running applications
- ? **App Whitelist/Blacklist** - Allow or block specific applications
- ? **Time Limit Rules** - Set daily/weekly usage limits per app or globally
- ? **Usage History** - View detailed session history with filtering
- ? **Automatic Enforcement** - Gracefully closes apps when limits are reached
- ? **Warning Notifications** - Alerts users when approaching time limits

### Technical Features
- Clean Architecture (Domain, Application, Infrastructure, UI layers)
- MVVM pattern with CommunityToolkit.Mvvm
- Entity Framework Core with SQLite
- Dependency Injection with Microsoft.Extensions.Hosting
- Comprehensive logging with Serilog
- Background service for continuous monitoring

## ??? Architecture

```
KidSafe.WPF/
??? Domain/
?   ??? Entities/          # Core business entities
?   ??? Interfaces/        # Service and repository contracts
??? Infrastructure/
?   ??? Data/             # Database context and initialization
?   ??? Repositories/     # Data access implementations
??? Application/
?   ??? Services/         # Business logic and background services
??? ViewModels/           # MVVM view models
??? Views/                # WPF user controls
??? Converters/           # Value converters for UI binding
```

## ?? Prerequisites

- Windows 10/11
- .NET 8 SDK
- Visual Studio 2022 (recommended) or VS Code

## ?? Setup Instructions

### 1. Clone the Repository
```bash
git clone https://github.com/bacvothanh/kidsafe
cd kidsafe
```

### 2. Restore NuGet Packages
```bash
cd KidSafe.WPF
dotnet restore
```

### 3. Create Database Migration
```bash
dotnet ef migrations add InitialCreate
```

### 4. Build the Application
```bash
dotnet build
```

### 5. Run the Application
```bash
dotnet run
```

## ?? Database

- **Type**: SQLite
- **Location**: `%LOCALAPPDATA%\KidSafe\kidsafe.db`
- **Logs**: `%LOCALAPPDATA%\KidSafe\Logs\`

The database is automatically created and migrated on first run.

## ?? Usage Guide

### Dashboard
- View today's and this week's total usage
- See top 5 most used apps
- Monitor recent activity sessions

### App Management
1. Click "Apps" in the navigation
2. Add new apps by entering:
   - App Name (display name)
   - Process Name (e.g., `chrome.exe`)
3. Toggle apps between Allowed/Blocked
4. Enable/disable monitoring per app

### Rules Management
1. Click "Rules" in the navigation
2. Create rules:
   - Select an app (or leave empty for global rule)
   - Set daily limit in minutes
   - Set weekly limit in minutes
   - Configure warning threshold (default 80%)
3. Toggle rules active/inactive
4. Delete rules when no longer needed

### Usage History
1. Click "History" in the navigation
2. Filter by:
   - Date range
   - Specific application
3. Use quick filters (Today, This Week, This Month)
4. View total sessions and time

## ?? Configuration

### Default Settings
- **Monitoring**: Enabled by default
- **Warning Threshold**: 80% of limit
- **Grace Period**: 10 seconds before force-closing apps
- **Log Retention**: 30 days

### System Processes Ignored
The application automatically ignores critical system processes like:
- svchost, csrss, wininit, services, lsass
- explorer, dwm, taskhostw
- And other Windows system processes

## ?? Security Considerations

- Runs with normal user privileges (no elevation required)
- Does not interfere with system-critical processes
- Graceful shutdown with 10-second grace period
- All data stored locally (no cloud sync)

## ?? Database Schema

### Tables
- **Apps**: Application definitions
- **UsageSessions**: Tracking sessions with start/end times
- **AppRules**: Time limit rules
- **AppSettings**: Application configuration

## ??? Development

### Key Technologies
- **UI Framework**: WPF with .NET 8
- **MVVM Toolkit**: CommunityToolkit.Mvvm 8.4.2
- **ORM**: Entity Framework Core 8.0
- **Database**: SQLite
- **Logging**: Serilog
- **DI Container**: Microsoft.Extensions.Hosting

### Project Structure
```
Domain Layer (Business Logic)
    ?
Application Layer (Use Cases)
    ?
Infrastructure Layer (Data Access)
    ?
UI Layer (WPF Views & ViewModels)
```

### Adding New Features
1. Define entities in `Domain/Entities`
2. Create interfaces in `Domain/Interfaces`
3. Implement services in `Application/Services`
4. Create repositories in `Infrastructure/Repositories`
5. Build ViewModels in `ViewModels`
6. Design Views in `Views`

## ?? Logging

Logs are written to: `%LOCALAPPDATA%\KidSafe\Logs\kidsafe-{date}.log`

Log levels:
- Debug: Detailed process tracking
- Information: Key operations
- Warning: Limit warnings and blocks
- Error: Exceptions and failures

## ?? Troubleshooting

### Database Issues
```bash
# Delete and recreate database
cd KidSafe.WPF
dotnet ef database drop
dotnet ef migrations add InitialCreate
dotnet run
```

### Process Not Detected
- Check if app has a main window (background services are ignored)
- Verify process name in Task Manager
- Ensure monitoring is enabled in settings

### App Won't Close
- Application tries graceful close first (10 second timeout)
- Then force kills the process
- Check logs for errors

## ?? API Reference

### Key Services

#### IProcessMonitorService
- `StartMonitoringAsync()` - Begin process monitoring
- `StopMonitoringAsync()` - Stop monitoring
- `GetRunningProcessesAsync()` - Get currently tracked processes

#### IUsageTrackerService
- `StartSessionAsync()` - Begin tracking a session
- `EndSessionAsync()` - End a session
- `GetTodayUsageMinutesAsync()` - Get today's usage for an app
- `GetWeekUsageMinutesAsync()` - Get week's usage for an app

#### IRuleEngineService
- `CheckAppAllowedAsync()` - Verify if app is allowed
- `CheckTimeLimitAsync()` - Check if time limit reached
- `GetEffectiveRuleAsync()` - Get applicable rule for an app

## ?? Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## ?? License

This project is licensed under the MIT License.

## ?? Authors

- **BacVo** - Initial work - [bacvothanh](https://github.com/bacvothanh)

## ?? Acknowledgments

- CommunityToolkit.Mvvm for excellent MVVM support
- Serilog for comprehensive logging
- Entity Framework Core team

## ?? Support

For issues, questions, or contributions, please open an issue on GitHub.

---

**Note**: This application is designed for parental control purposes. Always communicate openly with children about monitoring and set clear expectations.
