using KidSafe.WPF.Domain.Entities;

namespace KidSafe.WPF.Domain.Interfaces;

/// <summary>
/// Repository for UsageSession entity
/// </summary>
public interface IUsageSessionRepository
{
    Task<UsageSession?> GetByIdAsync(int id);
    Task<IEnumerable<UsageSession>> GetActiveSessionsAsync();
    Task<IEnumerable<UsageSession>> GetByAppIdAsync(int appId);
    Task<IEnumerable<UsageSession>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<IEnumerable<UsageSession>> GetByAppAndDateRangeAsync(int appId, DateTime startDate, DateTime endDate);
    Task<UsageSession> AddAsync(UsageSession session);
    Task UpdateAsync(UsageSession session);
    Task<int> GetTotalUsageMinutesAsync(int appId, DateTime startDate, DateTime endDate);
    Task<int> GetTotalUsageMinutesForAllAppsAsync(DateTime startDate, DateTime endDate);
}
