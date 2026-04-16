namespace KidSafe.WPF.Domain.Entities;

/// <summary>
/// Represents time limit rules for applications
/// </summary>
public class AppRule
{
    public int Id { get; set; }
    
    /// <summary>
    /// Specific app to apply rule to. Null means global rule.
    /// </summary>
    public int? AppId { get; set; }
    
    /// <summary>
    /// Daily limit in minutes (0 = no limit)
    /// </summary>
    public int DailyLimitMinutes { get; set; }
    
    /// <summary>
    /// Weekly limit in minutes (0 = no limit)
    /// </summary>
    public int WeeklyLimitMinutes { get; set; }
    
    /// <summary>
    /// Whether this rule is currently active
    /// </summary>
    public bool IsEnabled { get; set; } = true;
    
    /// <summary>
    /// Warning threshold percentage (e.g., 80 means warn at 80% usage)
    /// </summary>
    public int WarningThresholdPercent { get; set; } = 80;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public App? App { get; set; }
}
