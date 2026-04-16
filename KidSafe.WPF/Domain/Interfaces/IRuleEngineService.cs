using KidSafe.WPF.Domain.Entities;

namespace KidSafe.WPF.Domain.Interfaces;

/// <summary>
/// Service for managing and enforcing app rules
/// </summary>
public interface IRuleEngineService
{
    /// <summary>
    /// Check if an app is allowed to run
    /// </summary>
    Task<RuleCheckResult> CheckAppAllowedAsync(int appId);
    
    /// <summary>
    /// Check if time limit has been reached for an app
    /// </summary>
    Task<RuleCheckResult> CheckTimeLimitAsync(int appId);
    
    /// <summary>
    /// Get rule for a specific app (or global rule if app has no specific rule)
    /// </summary>
    Task<AppRule?> GetEffectiveRuleAsync(int appId);
    
    /// <summary>
    /// Check if warning threshold has been reached
    /// </summary>
    Task<bool> ShouldShowWarningAsync(int appId);
    
    /// <summary>
    /// Event fired when a limit is reached
    /// </summary>
    event EventHandler<LimitReachedEventArgs>? LimitReached;
    
    /// <summary>
    /// Event fired when warning threshold is reached
    /// </summary>
    event EventHandler<WarningThresholdEventArgs>? WarningThresholdReached;
}

public class RuleCheckResult
{
    public bool IsAllowed { get; set; }
    public string? Reason { get; set; }
    public int RemainingMinutes { get; set; }
    public AppRule? AppliedRule { get; set; }
}

public class LimitReachedEventArgs : EventArgs
{
    public int AppId { get; set; }
    public string AppName { get; set; } = string.Empty;
    public AppRule Rule { get; set; } = null!;
}

public class WarningThresholdEventArgs : EventArgs
{
    public int AppId { get; set; }
    public string AppName { get; set; } = string.Empty;
    public int UsedMinutes { get; set; }
    public int TotalMinutes { get; set; }
    public int RemainingMinutes { get; set; }
}
