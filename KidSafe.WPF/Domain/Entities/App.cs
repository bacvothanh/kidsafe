namespace KidSafe.WPF.Domain.Entities;

/// <summary>
/// Represents an application that can be monitored and controlled
/// </summary>
public class App
{
    public int Id { get; set; }
    
    /// <summary>
    /// Display name of the application
    /// </summary>
    public string Name { get; set; } = string.Empty;
    
    /// <summary>
    /// Process name (e.g., chrome.exe)
    /// </summary>
    public string ProcessName { get; set; } = string.Empty;
    
    /// <summary>
    /// Optional: Full path to the executable
    /// </summary>
    public string? ExecutablePath { get; set; }
    
    /// <summary>
    /// Whether the app is allowed to run
    /// True = Whitelist mode, False = Blacklist mode
    /// </summary>
    public bool IsAllowed { get; set; } = true;
    
    /// <summary>
    /// Whether this app should be monitored
    /// </summary>
    public bool IsMonitored { get; set; } = true;
    
    /// <summary>
    /// Icon path for UI display
    /// </summary>
    public string? IconPath { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public ICollection<UsageSession> UsageSessions { get; set; } = new List<UsageSession>();
    public ICollection<AppRule> Rules { get; set; } = new List<AppRule>();
}
