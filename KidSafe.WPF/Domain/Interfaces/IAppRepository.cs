using AppEntity = KidSafe.WPF.Domain.Entities.App;

namespace KidSafe.WPF.Domain.Interfaces;

/// <summary>
/// Repository for App entity
/// </summary>
public interface IAppRepository
{
    Task<AppEntity?> GetByIdAsync(int id);
    Task<AppEntity?> GetByProcessNameAsync(string processName);
    Task<IEnumerable<AppEntity>> GetAllAsync();
    Task<IEnumerable<AppEntity>> GetMonitoredAppsAsync();
    Task<AppEntity> AddAsync(AppEntity app);
    Task UpdateAsync(AppEntity app);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(string processName);
}
