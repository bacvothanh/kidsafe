namespace KidSafe.WPF.Domain.Interfaces;

/// <summary>
/// Service for controlling applications (closing, limiting)
/// </summary>
public interface IAppControlService
{
    /// <summary>
    /// Close an application gracefully
    /// </summary>
    Task<bool> CloseApplicationAsync(int processId);
    
    /// <summary>
    /// Force kill an application
    /// </summary>
    Task<bool> KillApplicationAsync(int processId);
    
    /// <summary>
    /// Close application with grace period (try graceful close, then force kill)
    /// </summary>
    Task<bool> CloseApplicationWithGracePeriodAsync(int processId, TimeSpan gracePeriod);
    
    /// <summary>
    /// Show a warning window to the user
    /// </summary>
    Task ShowWarningAsync(string message, int secondsToClose = 0);
}
