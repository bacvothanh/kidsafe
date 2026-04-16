using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using KidSafe.WPF.Domain.Interfaces;
using Serilog;

namespace KidSafe.WPF.Application.Services;

/// <summary>
/// Service for monitoring running processes using Windows APIs
/// </summary>
public class ProcessMonitorService : IProcessMonitorService
{
    private readonly System.Timers.Timer _monitorTimer;
    private readonly Dictionary<int, RunningProcess> _trackedProcesses = new();
    private bool _isMonitoring;
    
    // List of system processes to ignore
    private readonly HashSet<string> _systemProcesses = new(StringComparer.OrdinalIgnoreCase)
    {
        "svchost", "csrss", "wininit", "services", "lsass", "winlogon",
        "system", "smss", "explorer", "dwm", "taskhostw", "conhost",
        "fontdrvhost", "sihost", "runtimebroker", "searchhost"
    };

    public event EventHandler<ProcessDetectedEventArgs>? ProcessDetected;
    public event EventHandler<ProcessExitedEventArgs>? ProcessExited;

    public ProcessMonitorService()
    {
        _monitorTimer = new System.Timers.Timer(2000); // Check every 2 seconds
        _monitorTimer.Elapsed += OnMonitorTimerElapsed;
    }

    public Task StartMonitoringAsync(CancellationToken cancellationToken = default)
    {
        if (_isMonitoring)
        {
            Log.Warning("Process monitoring is already running");
            return Task.CompletedTask;
        }

        Log.Information("Starting process monitoring...");
        _isMonitoring = true;
        _monitorTimer.Start();
        
        return Task.CompletedTask;
    }

    public Task StopMonitoringAsync()
    {
        if (!_isMonitoring)
        {
            return Task.CompletedTask;
        }

        Log.Information("Stopping process monitoring...");
        _isMonitoring = false;
        _monitorTimer.Stop();
        _trackedProcesses.Clear();
        
        return Task.CompletedTask;
    }

    public Task<IEnumerable<RunningProcess>> GetRunningProcessesAsync()
    {
        return Task.FromResult<IEnumerable<RunningProcess>>(_trackedProcesses.Values.ToList());
    }

    private void OnMonitorTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
    {
        try
        {
            ScanProcesses();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error during process monitoring");
        }
    }

    private void ScanProcesses()
    {
        var currentProcessIds = new HashSet<int>();
        var processes = Process.GetProcesses();

        foreach (var process in processes)
        {
            try
            {
                // Skip system processes
                if (_systemProcesses.Contains(process.ProcessName))
                {
                    continue;
                }

                // Skip processes without a main window (background services)
                if (process.MainWindowHandle == IntPtr.Zero)
                {
                    continue;
                }

                currentProcessIds.Add(process.Id);

                // Check if this is a new process
                if (!_trackedProcesses.ContainsKey(process.Id))
                {
                    var runningProcess = new RunningProcess
                    {
                        ProcessId = process.Id,
                        ProcessName = process.ProcessName,
                        WindowTitle = GetWindowTitle(process),
                        ExecutablePath = GetProcessPath(process),
                        StartTime = process.StartTime
                    };

                    _trackedProcesses[process.Id] = runningProcess;
                    
                    Log.Information("New process detected: {ProcessName} (PID: {ProcessId})", 
                        runningProcess.ProcessName, runningProcess.ProcessId);

                    ProcessDetected?.Invoke(this, new ProcessDetectedEventArgs 
                    { 
                        Process = runningProcess 
                    });
                }
            }
            catch (Exception ex)
            {
                // Process may have exited or we don't have permission
                Log.Debug(ex, "Error accessing process {ProcessName}", process.ProcessName);
            }
            finally
            {
                process.Dispose();
            }
        }

        // Check for exited processes
        var exitedProcessIds = _trackedProcesses.Keys.Except(currentProcessIds).ToList();
        foreach (var processId in exitedProcessIds)
        {
            if (_trackedProcesses.TryGetValue(processId, out var exitedProcess))
            {
                Log.Information("Process exited: {ProcessName} (PID: {ProcessId})", 
                    exitedProcess.ProcessName, exitedProcess.ProcessId);

                ProcessExited?.Invoke(this, new ProcessExitedEventArgs
                {
                    ProcessId = exitedProcess.ProcessId,
                    ProcessName = exitedProcess.ProcessName
                });

                _trackedProcesses.Remove(processId);
            }
        }
    }

    private string GetWindowTitle(Process process)
    {
        try
        {
            return process.MainWindowTitle;
        }
        catch
        {
            return string.Empty;
        }
    }

    private string? GetProcessPath(Process process)
    {
        try
        {
            return process.MainModule?.FileName;
        }
        catch
        {
            return null;
        }
    }
}
