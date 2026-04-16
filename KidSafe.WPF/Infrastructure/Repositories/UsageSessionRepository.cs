using Microsoft.EntityFrameworkCore;
using KidSafe.WPF.Domain.Entities;
using KidSafe.WPF.Domain.Interfaces;
using KidSafe.WPF.Infrastructure.Data;

namespace KidSafe.WPF.Infrastructure.Repositories;

public class UsageSessionRepository : IUsageSessionRepository
{
    private readonly KidSafeDbContext _context;

    public UsageSessionRepository(KidSafeDbContext context)
    {
        _context = context;
    }

    public async Task<UsageSession?> GetByIdAsync(int id)
    {
        return await _context.UsageSessions
            .Include(s => s.App)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IEnumerable<UsageSession>> GetActiveSessionsAsync()
    {
        return await _context.UsageSessions
            .Include(s => s.App)
            .Where(s => s.EndTime == null)
            .ToListAsync();
    }

    public async Task<IEnumerable<UsageSession>> GetByAppIdAsync(int appId)
    {
        return await _context.UsageSessions
            .Include(s => s.App)
            .Where(s => s.AppId == appId)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<UsageSession>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _context.UsageSessions
            .Include(s => s.App)
            .Where(s => s.StartTime >= startDate && s.StartTime <= endDate)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<UsageSession>> GetByAppAndDateRangeAsync(int appId, DateTime startDate, DateTime endDate)
    {
        return await _context.UsageSessions
            .Include(s => s.App)
            .Where(s => s.AppId == appId && s.StartTime >= startDate && s.StartTime <= endDate)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync();
    }

    public async Task<UsageSession> AddAsync(UsageSession session)
    {
        session.CreatedAt = DateTime.UtcNow;
        _context.UsageSessions.Add(session);
        await _context.SaveChangesAsync();
        return session;
    }

    public async Task UpdateAsync(UsageSession session)
    {
        _context.UsageSessions.Update(session);
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetTotalUsageMinutesAsync(int appId, DateTime startDate, DateTime endDate)
    {
        var sessions = await _context.UsageSessions
            .Where(s => s.AppId == appId && s.StartTime >= startDate && s.StartTime <= endDate)
            .ToListAsync();

        return sessions.Sum(s => s.DurationMinutes);
    }

    public async Task<int> GetTotalUsageMinutesForAllAppsAsync(DateTime startDate, DateTime endDate)
    {
        var sessions = await _context.UsageSessions
            .Where(s => s.StartTime >= startDate && s.StartTime <= endDate)
            .ToListAsync();

        return sessions.Sum(s => s.DurationMinutes);
    }
}
