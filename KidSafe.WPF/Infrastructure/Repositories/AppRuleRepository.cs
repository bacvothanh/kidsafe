using Microsoft.EntityFrameworkCore;
using KidSafe.WPF.Domain.Entities;
using KidSafe.WPF.Domain.Interfaces;
using KidSafe.WPF.Infrastructure.Data;

namespace KidSafe.WPF.Infrastructure.Repositories;

public class AppRuleRepository : IAppRuleRepository
{
    private readonly KidSafeDbContext _context;

    public AppRuleRepository(KidSafeDbContext context)
    {
        _context = context;
    }

    public async Task<AppRule?> GetByIdAsync(int id)
    {
        return await _context.AppRules
            .Include(r => r.App)
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<AppRule?> GetByAppIdAsync(int appId)
    {
        return await _context.AppRules
            .Include(r => r.App)
            .FirstOrDefaultAsync(r => r.AppId == appId && r.IsEnabled);
    }

    public async Task<AppRule?> GetGlobalRuleAsync()
    {
        return await _context.AppRules
            .FirstOrDefaultAsync(r => r.AppId == null && r.IsEnabled);
    }

    public async Task<IEnumerable<AppRule>> GetAllAsync()
    {
        return await _context.AppRules
            .Include(r => r.App)
            .OrderBy(r => r.AppId)
            .ToListAsync();
    }

    public async Task<IEnumerable<AppRule>> GetEnabledRulesAsync()
    {
        return await _context.AppRules
            .Include(r => r.App)
            .Where(r => r.IsEnabled)
            .OrderBy(r => r.AppId)
            .ToListAsync();
    }

    public async Task<AppRule> AddAsync(AppRule rule)
    {
        rule.CreatedAt = DateTime.UtcNow;
        _context.AppRules.Add(rule);
        await _context.SaveChangesAsync();
        return rule;
    }

    public async Task UpdateAsync(AppRule rule)
    {
        rule.UpdatedAt = DateTime.UtcNow;
        _context.AppRules.Update(rule);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var rule = await _context.AppRules.FindAsync(id);
        if (rule != null)
        {
            _context.AppRules.Remove(rule);
            await _context.SaveChangesAsync();
        }
    }
}
