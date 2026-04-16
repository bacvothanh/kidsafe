using Microsoft.EntityFrameworkCore;
using KidSafe.WPF.Domain.Entities;
using KidSafe.WPF.Domain.Interfaces;
using KidSafe.WPF.Infrastructure.Data;

namespace KidSafe.WPF.Infrastructure.Repositories;

public class AppRepository : IAppRepository
{
    private readonly KidSafeDbContext _context;

    public AppRepository(KidSafeDbContext context)
    {
        _context = context;
    }

    public async Task<App?> GetByIdAsync(int id)
    {
        return await _context.Apps
            .Include(a => a.Rules)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<App?> GetByProcessNameAsync(string processName)
    {
        return await _context.Apps
            .Include(a => a.Rules)
            .FirstOrDefaultAsync(a => a.ProcessName.ToLower() == processName.ToLower());
    }

    public async Task<IEnumerable<App>> GetAllAsync()
    {
        return await _context.Apps
            .Include(a => a.Rules)
            .OrderBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<IEnumerable<App>> GetMonitoredAppsAsync()
    {
        return await _context.Apps
            .Include(a => a.Rules)
            .Where(a => a.IsMonitored)
            .OrderBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<App> AddAsync(App app)
    {
        app.CreatedAt = DateTime.UtcNow;
        _context.Apps.Add(app);
        await _context.SaveChangesAsync();
        return app;
    }

    public async Task UpdateAsync(App app)
    {
        app.UpdatedAt = DateTime.UtcNow;
        _context.Apps.Update(app);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var app = await _context.Apps.FindAsync(id);
        if (app != null)
        {
            _context.Apps.Remove(app);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(string processName)
    {
        return await _context.Apps
            .AnyAsync(a => a.ProcessName.ToLower() == processName.ToLower());
    }
}
