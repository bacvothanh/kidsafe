using KidSafe.WPF.Domain.Entities;
using KidSafe.WPF.Domain.Interfaces;
using Serilog;

namespace KidSafe.WPF.Application.Services;

/// <summary>
/// Service for tracking application usage sessions
/// </summary>
public class UsageTrackerService : IUsageTrackerService
{
    private readonly IUsageSessionRepository _sessionRepository;
    private readonly System.Timers.Timer _updateTimer;
    private readonly Dictionary<int, UsageSession> _activeSessions = new();

    public UsageTrackerService(IUsageSessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
        
        // Update active sessions every minute
        _updateTimer = new System.Timers.Timer(60000); // 1 minute
        _updateTimer.Elapsed += OnUpdateTimerElapsed;
        _updateTimer.Start();
    }

    public async Task<UsageSession> StartSessionAsync(int appId, int processId, string? windowTitle)
    {
        var session = new UsageSession
        {
            AppId = appId,
            ProcessId = processId,
            WindowTitle = windowTitle,
            StartTime = DateTime.UtcNow,
            DurationMinutes = 0,
            WasForceClosed = false
        };

        await _sessionRepository.AddAsync(session);
        _activeSessions[session.Id] = session;

        Log.Information("Started tracking session {SessionId} for app {AppId}", session.Id, appId);

        return session;
    }

    public async Task EndSessionAsync(int sessionId, bool wasForceClosed = false)
    {
        var session = await _sessionRepository.GetByIdAsync(sessionId);
        if (session == null)
        {
            Log.Warning("Attempted to end non-existent session {SessionId}", sessionId);
            return;
        }

        if (session.EndTime != null)
        {
            Log.Warning("Session {SessionId} already ended", sessionId);
            return;
        }

        session.EndTime = DateTime.UtcNow;
        session.DurationMinutes = (int)(session.EndTime.Value - session.StartTime).TotalMinutes;
        session.WasForceClosed = wasForceClosed;

        await _sessionRepository.UpdateAsync(session);
        _activeSessions.Remove(sessionId);

        Log.Information("Ended session {SessionId} with duration {Duration} minutes", 
            sessionId, session.DurationMinutes);
    }

    public async Task<IEnumerable<UsageSession>> GetActiveSessionsAsync()
    {
        return await _sessionRepository.GetActiveSessionsAsync();
    }

    public async Task<int> GetTodayUsageMinutesAsync(int appId)
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        
        return await _sessionRepository.GetTotalUsageMinutesAsync(appId, today, tomorrow);
    }

    public async Task<int> GetWeekUsageMinutesAsync(int appId)
    {
        var today = DateTime.Today;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(7);
        
        return await _sessionRepository.GetTotalUsageMinutesAsync(appId, startOfWeek, endOfWeek);
    }

    public async Task<int> GetTodayTotalUsageMinutesAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        
        return await _sessionRepository.GetTotalUsageMinutesForAllAppsAsync(today, tomorrow);
    }

    public async Task<int> GetWeekTotalUsageMinutesAsync()
    {
        var today = DateTime.Today;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var endOfWeek = startOfWeek.AddDays(7);
        
        return await _sessionRepository.GetTotalUsageMinutesForAllAppsAsync(startOfWeek, endOfWeek);
    }

    public async Task<IEnumerable<UsageSession>> GetUsageHistoryAsync(
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        int? appId = null)
    {
        if (appId.HasValue)
        {
            if (startDate.HasValue && endDate.HasValue)
            {
                return await _sessionRepository.GetByAppAndDateRangeAsync(
                    appId.Value, startDate.Value, endDate.Value);
            }
            return await _sessionRepository.GetByAppIdAsync(appId.Value);
        }

        if (startDate.HasValue && endDate.HasValue)
        {
            return await _sessionRepository.GetByDateRangeAsync(startDate.Value, endDate.Value);
        }

        return new List<UsageSession>();
    }

    private async void OnUpdateTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
    {
        try
        {
            // Update duration for all active sessions
            var activeSessions = await _sessionRepository.GetActiveSessionsAsync();
            
            foreach (var session in activeSessions)
            {
                session.DurationMinutes = (int)(DateTime.UtcNow - session.StartTime).TotalMinutes;
                await _sessionRepository.UpdateAsync(session);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error updating active sessions");
        }
    }
}
