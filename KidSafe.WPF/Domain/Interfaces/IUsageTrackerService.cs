using KidSafe.WPF.Domain.Entities;

namespace KidSafe.WPF.Domain.Interfaces;

/// <summary>
/// Service for tracking application usage
/// </summary>
public interface IUsageTrackerService
{
    /// <summary>
    /// Start tracking a new usage session
    /// </summary>
    Task<UsageSession> StartSessionAsync(int appId, int processId, string? windowTitle);
    
    /// <summary>
    /// End an active usage session
    /// </summary>
    Task EndSessionAsync(int sessionId, bool wasForceClosed = false);
    
    /// <summary>
    /// Get active sessions
    /// </summary>
    Task<IEnumerable<UsageSession>> GetActiveSessionsAsync();
    
    /// <summary>
    /// Get total usage for today for a specific app
    /// </summary>
    Task<int> GetTodayUsageMinutesAsync(int appId);
    
    /// <summary>
    /// Get total usage for this week for a specific app
    /// </summary>
    Task<int> GetWeekUsageMinutesAsync(int appId);
    
    /// <summary>
    /// Get total usage for today across all apps
    /// </summary>
    Task<int> GetTodayTotalUsageMinutesAsync();
    
    /// <summary>
    /// Get total usage for this week across all apps
    /// </summary>
    Task<int> GetWeekTotalUsageMinutesAsync();
    
    /// <summary>
    /// Get usage history with filtering
    /// </summary>
    Task<IEnumerable<UsageSession>> GetUsageHistoryAsync(
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        int? appId = null);
}
