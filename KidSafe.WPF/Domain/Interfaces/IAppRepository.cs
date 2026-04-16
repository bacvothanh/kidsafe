using KidSafe.WPF.Domain.Entities;

namespace KidSafe.WPF.Domain.Interfaces;

/// <summary>
/// Repository for App entity
/// </summary>
public interface IAppRepository
{
    Task<App?> GetByIdAsync(int id);
    Task<App?> GetByProcessNameAsync(string processName);
    Task<IEnumerable<App>> GetAllAsync();
    Task<IEnumerable<App>> GetMonitoredAppsAsync();
    Task<App> AddAsync(App app);
    Task UpdateAsync(App app);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(string processName);
}
