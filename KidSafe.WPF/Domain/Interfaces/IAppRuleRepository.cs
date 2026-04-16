using KidSafe.WPF.Domain.Entities;

namespace KidSafe.WPF.Domain.Interfaces;

/// <summary>
/// Repository for AppRule entity
/// </summary>
public interface IAppRuleRepository
{
    Task<AppRule?> GetByIdAsync(int id);
    Task<AppRule?> GetByAppIdAsync(int appId);
    Task<AppRule?> GetGlobalRuleAsync();
    Task<IEnumerable<AppRule>> GetAllAsync();
    Task<IEnumerable<AppRule>> GetEnabledRulesAsync();
    Task<AppRule> AddAsync(AppRule rule);
    Task UpdateAsync(AppRule rule);
    Task DeleteAsync(int id);
}
