using KidSafe.WPF.Domain.Entities;
using KidSafe.WPF.Domain.Interfaces;
using Serilog;

namespace KidSafe.WPF.Application.Services;

/// <summary>
/// Service for managing and enforcing application rules
/// </summary>
public class RuleEngineService : IRuleEngineService
{
    private readonly IAppRepository _appRepository;
    private readonly IAppRuleRepository _ruleRepository;
    private readonly IUsageTrackerService _usageTracker;
    private readonly Dictionary<int, bool> _warningShownToday = new();

    public event EventHandler<LimitReachedEventArgs>? LimitReached;
    public event EventHandler<WarningThresholdEventArgs>? WarningThresholdReached;

    public RuleEngineService(
        IAppRepository appRepository,
        IAppRuleRepository ruleRepository,
        IUsageTrackerService usageTracker)
    {
        _appRepository = appRepository;
        _ruleRepository = ruleRepository;
        _usageTracker = usageTracker;
    }

    public async Task<RuleCheckResult> CheckAppAllowedAsync(int appId)
    {
        var app = await _appRepository.GetByIdAsync(appId);
        if (app == null)
        {
            return new RuleCheckResult
            {
                IsAllowed = true,
                Reason = "App not found in database"
            };
        }

        if (!app.IsAllowed)
        {
            return new RuleCheckResult
            {
                IsAllowed = false,
                Reason = $"{app.Name} is blocked by parent"
            };
        }

        return new RuleCheckResult
        {
            IsAllowed = true
        };
    }

    public async Task<RuleCheckResult> CheckTimeLimitAsync(int appId)
    {
        var rule = await GetEffectiveRuleAsync(appId);
        if (rule == null || !rule.IsEnabled)
        {
            return new RuleCheckResult
            {
                IsAllowed = true,
                Reason = "No active rules"
            };
        }

        // Check daily limit
        if (rule.DailyLimitMinutes > 0)
        {
            var todayUsage = await _usageTracker.GetTodayUsageMinutesAsync(appId);
            
            if (todayUsage >= rule.DailyLimitMinutes)
            {
                var app = await _appRepository.GetByIdAsync(appId);
                
                LimitReached?.Invoke(this, new LimitReachedEventArgs
                {
                    AppId = appId,
                    AppName = app?.Name ?? "Unknown",
                    Rule = rule
                });

                return new RuleCheckResult
                {
                    IsAllowed = false,
                    Reason = $"Daily limit of {rule.DailyLimitMinutes} minutes reached",
                    RemainingMinutes = 0,
                    AppliedRule = rule
                };
            }

            // Check if we should show warning
            var warningThreshold = (rule.DailyLimitMinutes * rule.WarningThresholdPercent) / 100;
            if (todayUsage >= warningThreshold && !_warningShownToday.ContainsKey(appId))
            {
                _warningShownToday[appId] = true;
                
                var app = await _appRepository.GetByIdAsync(appId);
                
                WarningThresholdReached?.Invoke(this, new WarningThresholdEventArgs
                {
                    AppId = appId,
                    AppName = app?.Name ?? "Unknown",
                    UsedMinutes = todayUsage,
                    TotalMinutes = rule.DailyLimitMinutes,
                    RemainingMinutes = rule.DailyLimitMinutes - todayUsage
                });
            }

            return new RuleCheckResult
            {
                IsAllowed = true,
                RemainingMinutes = rule.DailyLimitMinutes - todayUsage,
                AppliedRule = rule
            };
        }

        // Check weekly limit
        if (rule.WeeklyLimitMinutes > 0)
        {
            var weekUsage = await _usageTracker.GetWeekUsageMinutesAsync(appId);
            
            if (weekUsage >= rule.WeeklyLimitMinutes)
            {
                var app = await _appRepository.GetByIdAsync(appId);
                
                LimitReached?.Invoke(this, new LimitReachedEventArgs
                {
                    AppId = appId,
                    AppName = app?.Name ?? "Unknown",
                    Rule = rule
                });

                return new RuleCheckResult
                {
                    IsAllowed = false,
                    Reason = $"Weekly limit of {rule.WeeklyLimitMinutes} minutes reached",
                    RemainingMinutes = 0,
                    AppliedRule = rule
                };
            }

            return new RuleCheckResult
            {
                IsAllowed = true,
                RemainingMinutes = rule.WeeklyLimitMinutes - weekUsage,
                AppliedRule = rule
            };
        }

        return new RuleCheckResult
        {
            IsAllowed = true
        };
    }

    public async Task<AppRule?> GetEffectiveRuleAsync(int appId)
    {
        // First check if there's a specific rule for this app
        var appSpecificRule = await _ruleRepository.GetByAppIdAsync(appId);
        if (appSpecificRule != null)
        {
            return appSpecificRule;
        }

        // Fall back to global rule
        return await _ruleRepository.GetGlobalRuleAsync();
    }

    public async Task<bool> ShouldShowWarningAsync(int appId)
    {
        if (_warningShownToday.ContainsKey(appId))
        {
            return false;
        }

        var rule = await GetEffectiveRuleAsync(appId);
        if (rule == null || !rule.IsEnabled || rule.DailyLimitMinutes == 0)
        {
            return false;
        }

        var todayUsage = await _usageTracker.GetTodayUsageMinutesAsync(appId);
        var warningThreshold = (rule.DailyLimitMinutes * rule.WarningThresholdPercent) / 100;

        return todayUsage >= warningThreshold;
    }
}
