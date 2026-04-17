using KidSafe.WPF.Domain.Interfaces;
using Microsoft.Extensions.Hosting;
using Serilog;
using AppEntity = KidSafe.WPF.Domain.Entities.App;

namespace KidSafe.WPF.Application.Services;

/// <summary>
/// Background service that coordinates monitoring, tracking, and rule enforcement
/// </summary>
public class AppMonitoringCoordinator : BackgroundService
{
    private readonly IProcessMonitorService _processMonitor;
    private readonly IUsageTrackerService _usageTracker;
    private readonly IRuleEngineService _ruleEngine;
    private readonly IAppControlService _appControl;
    private readonly IAppRepository _appRepository;
    
    // Track session IDs by process ID
    private readonly Dictionary<int, int> _processSessionMap = new();
    
    // Track apps that have been warned today
    private readonly Dictionary<int, DateTime> _warningsShown = new();

    public AppMonitoringCoordinator(
        IProcessMonitorService processMonitor,
        IUsageTrackerService usageTracker,
        IRuleEngineService ruleEngine,
        IAppControlService appControl,
        IAppRepository appRepository)
    {
        _processMonitor = processMonitor;
        _usageTracker = usageTracker;
        _ruleEngine = ruleEngine;
        _appControl = appControl;
        _appRepository = appRepository;

        // Subscribe to events
        _processMonitor.ProcessDetected += OnProcessDetected;
        _processMonitor.ProcessExited += OnProcessExited;
        _ruleEngine.LimitReached += OnLimitReached;
        _ruleEngine.WarningThresholdReached += OnWarningThresholdReached;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Log.Information("App Monitoring Coordinator started");

        try
        {
            // Start process monitoring
            await _processMonitor.StartMonitoringAsync(stoppingToken);

            // Keep running until cancelled
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(5000, stoppingToken); // Check every 5 seconds
                
                // Periodic check for time limits on active sessions
                await CheckActiveSessions();
            }
        }
        catch (OperationCanceledException)
        {
            Log.Information("App Monitoring Coordinator stopping");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error in App Monitoring Coordinator");
        }
        finally
        {
            await _processMonitor.StopMonitoringAsync();
        }
    }

    private async void OnProcessDetected(object? sender, ProcessDetectedEventArgs e)
    {
        try
        {
            Log.Information("Process detected: {ProcessName} (PID: {ProcessId})", 
                e.Process.ProcessName, e.Process.ProcessId);

            // Check if this app is in our database
            var app = await _appRepository.GetByProcessNameAsync(e.Process.ProcessName);
            
            if (app == null)
            {
                // Auto-add new apps as monitored and allowed by default
                app = await _appRepository.AddAsync(new AppEntity
                {
                    Name = e.Process.ProcessName,
                    ProcessName = e.Process.ProcessName,
                    ExecutablePath = e.Process.ExecutablePath,
                    IsAllowed = true,
                    IsMonitored = true
                });

                Log.Information("Auto-added new app: {AppName}", app.Name);
            }

            if (!app.IsMonitored)
            {
                Log.Debug("App {AppName} is not monitored, skipping", app.Name);
                return;
            }

            // Check if app is allowed
            var allowedCheck = await _ruleEngine.CheckAppAllowedAsync(app.Id);
            if (!allowedCheck.IsAllowed)
            {
                Log.Warning("App {AppName} is not allowed, closing", app.Name);
                await _appControl.ShowWarningAsync($"{app.Name} is blocked by parent controls.", 5);
                await _appControl.CloseApplicationWithGracePeriodAsync(e.Process.ProcessId, TimeSpan.FromSeconds(5));
                return;
            }

            // Check time limits
            var timeLimitCheck = await _ruleEngine.CheckTimeLimitAsync(app.Id);
            if (!timeLimitCheck.IsAllowed)
            {
                Log.Warning("App {AppName} has reached time limit, closing", app.Name);
                await _appControl.ShowWarningAsync(
                    $"Time limit reached for {app.Name}.\n{timeLimitCheck.Reason}", 5);
                await _appControl.CloseApplicationWithGracePeriodAsync(e.Process.ProcessId, TimeSpan.FromSeconds(5));
                return;
            }

            // Start tracking session
            var session = await _usageTracker.StartSessionAsync(
                app.Id, 
                e.Process.ProcessId, 
                e.Process.WindowTitle);

            _processSessionMap[e.Process.ProcessId] = session.Id;

            Log.Information("Started tracking session for {AppName}", app.Name);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error handling process detection");
        }
    }

    private async void OnProcessExited(object? sender, ProcessExitedEventArgs e)
    {
        try
        {
            Log.Information("Process exited: {ProcessName} (PID: {ProcessId})", 
                e.ProcessName, e.ProcessId);

            if (_processSessionMap.TryGetValue(e.ProcessId, out var sessionId))
            {
                await _usageTracker.EndSessionAsync(sessionId);
                _processSessionMap.Remove(e.ProcessId);
                
                Log.Information("Ended tracking session for process {ProcessId}", e.ProcessId);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error handling process exit");
        }
    }

    private async void OnLimitReached(object? sender, LimitReachedEventArgs e)
    {
        try
        {
            Log.Warning("Limit reached for app {AppName}", e.AppName);
            
            // Find all running processes for this app and close them
            var runningProcesses = await _processMonitor.GetRunningProcessesAsync();
            var appProcesses = runningProcesses.Where(p => 
                p.ProcessName.Equals(e.AppName, StringComparison.OrdinalIgnoreCase));

            foreach (var process in appProcesses)
            {
                await _appControl.CloseApplicationWithGracePeriodAsync(
                    process.ProcessId, 
                    TimeSpan.FromSeconds(10));
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error handling limit reached");
        }
    }

    private async void OnWarningThresholdReached(object? sender, WarningThresholdEventArgs e)
    {
        try
        {
            // Only show warning once per day per app
            if (_warningsShown.TryGetValue(e.AppId, out var lastWarning))
            {
                if (lastWarning.Date == DateTime.Today)
                {
                    return; // Already shown today
                }
            }

            _warningsShown[e.AppId] = DateTime.Now;

            var message = $"Warning: You have used {e.UsedMinutes} minutes of {e.TotalMinutes} minutes " +
                         $"allowed for {e.AppName} today.\n\n" +
                         $"Remaining time: {e.RemainingMinutes} minutes.";

            await _appControl.ShowWarningAsync(message);
            
            Log.Information("Showed warning for app {AppName}", e.AppName);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error handling warning threshold");
        }
    }

    private async Task CheckActiveSessions()
    {
        try
        {
            var activeSessions = await _usageTracker.GetActiveSessionsAsync();
            
            foreach (var session in activeSessions)
            {
                // Check if time limit has been reached
                var timeLimitCheck = await _ruleEngine.CheckTimeLimitAsync(session.AppId);
                
                if (!timeLimitCheck.IsAllowed)
                {
                    Log.Warning("Time limit reached during session for app {AppId}", session.AppId);
                    
                    // Close the application
                    await _appControl.ShowWarningAsync(
                        $"Time limit reached.\n{timeLimitCheck.Reason}", 10);
                    
                    await _appControl.CloseApplicationWithGracePeriodAsync(
                        session.ProcessId, 
                        TimeSpan.FromSeconds(10));
                    
                    // End session as force closed
                    await _usageTracker.EndSessionAsync(session.Id, wasForceClosed: true);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error checking active sessions");
        }
    }
}
