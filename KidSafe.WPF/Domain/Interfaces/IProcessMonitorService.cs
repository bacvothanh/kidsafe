namespace KidSafe.WPF.Domain.Interfaces;

/// <summary>
/// Service for monitoring running processes
/// </summary>
public interface IProcessMonitorService
{
    /// <summary>
    /// Start monitoring processes
    /// </summary>
    Task StartMonitoringAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Stop monitoring processes
    /// </summary>
    Task StopMonitoringAsync();
    
    /// <summary>
    /// Get currently running monitored processes
    /// </summary>
    Task<IEnumerable<RunningProcess>> GetRunningProcessesAsync();
    
    /// <summary>
    /// Event fired when a new process is detected
    /// </summary>
    event EventHandler<ProcessDetectedEventArgs>? ProcessDetected;
    
    /// <summary>
    /// Event fired when a process exits
    /// </summary>
    event EventHandler<ProcessExitedEventArgs>? ProcessExited;
}

public class ProcessDetectedEventArgs : EventArgs
{
    public RunningProcess Process { get; set; } = null!;
}

public class ProcessExitedEventArgs : EventArgs
{
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
}

public class RunningProcess
{
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public string? WindowTitle { get; set; }
    public string? ExecutablePath { get; set; }
    public DateTime StartTime { get; set; }
}
