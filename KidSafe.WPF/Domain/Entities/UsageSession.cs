namespace KidSafe.WPF.Domain.Entities;

/// <summary>
/// Represents a single usage session of an application
/// </summary>
public class UsageSession
{
    public int Id { get; set; }
    
    public int AppId { get; set; }
    
    /// <summary>
    /// Window title at the time of monitoring
    /// </summary>
    public string? WindowTitle { get; set; }
    
    /// <summary>
    /// Process ID when session started
    /// </summary>
    public int ProcessId { get; set; }
    
    public DateTime StartTime { get; set; }
    
    public DateTime? EndTime { get; set; }
    
    /// <summary>
    /// Duration in minutes
    /// </summary>
    public int DurationMinutes { get; set; }
    
    /// <summary>
    /// Whether the session was forcefully closed due to limit reached
    /// </summary>
    public bool WasForceClosed { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public App App { get; set; } = null!;
}
