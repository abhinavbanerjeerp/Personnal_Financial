using Microsoft.EntityFrameworkCore;
using PersonalFinance.Api.Data;
using PersonalFinance.Api.Models.DTOs.Account;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Services;

public class BalanceService : IBalanceService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BalanceService> _logger;

    public BalanceService(ApplicationDbContext context, ILogger<BalanceService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<BalanceSnapshotDto> CreateBalanceSnapshotAsync(Guid accountId, Guid userId)
    {
        var account = await _context.Accounts.FindAsync(accountId);

        if (account == null)
        {
            throw new InvalidOperationException("Account not found");
        }

        // Verify user has access
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == account.HouseholdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this account");
        }

        // Check if snapshot already exists for today
        var today = DateTime.UtcNow.Date;
        var existingSnapshot = await _context.BalanceSnapshots
            .FirstOrDefaultAsync(bs => bs.AccountId == accountId && bs.SnapshotDate.Date == today);

        if (existingSnapshot != null)
        {
            // Update existing snapshot with current balance
            existingSnapshot.Balance = account.CurrentBalance;
            _logger.LogInformation("Updated balance snapshot for account {AccountId} on {Date}", accountId, today);
        }
        else
        {
            // Create new snapshot
            existingSnapshot = new BalanceSnapshot
            {
                Id = Guid.NewGuid(),
                AccountId = accountId,
                SnapshotDate = today,
                Balance = account.CurrentBalance,
                CreatedAt = DateTime.UtcNow
            };

            _context.BalanceSnapshots.Add(existingSnapshot);
            _logger.LogInformation("Created balance snapshot for account {AccountId} on {Date}", accountId, today);
        }

        await _context.SaveChangesAsync();

        return new BalanceSnapshotDto
        {
            Id = existingSnapshot.Id,
            AccountId = existingSnapshot.AccountId,
            SnapshotDate = existingSnapshot.SnapshotDate,
            Balance = existingSnapshot.Balance,
            CreatedAt = existingSnapshot.CreatedAt
        };
    }

    public async Task<List<BalanceSnapshotDto>> GetBalanceHistoryAsync(Guid accountId, Guid userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var account = await _context.Accounts.FindAsync(accountId);

        if (account == null)
        {
            throw new InvalidOperationException("Account not found");
        }

        // Verify user has access
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == account.HouseholdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this account");
        }

        var query = _context.BalanceSnapshots
            .Where(bs => bs.AccountId == accountId);

        if (startDate.HasValue)
        {
            query = query.Where(bs => bs.SnapshotDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(bs => bs.SnapshotDate <= endDate.Value);
        }

        var snapshots = await query
            .OrderBy(bs => bs.SnapshotDate)
            .Select(bs => new BalanceSnapshotDto
            {
                Id = bs.Id,
                AccountId = bs.AccountId,
                SnapshotDate = bs.SnapshotDate,
                Balance = bs.Balance,
                CreatedAt = bs.CreatedAt
            })
            .ToListAsync();

        return snapshots;
    }

    public async Task<decimal> RecalculateAccountBalanceAsync(Guid accountId, Guid userId)
    {
        var account = await _context.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == accountId);

        if (account == null)
        {
            throw new InvalidOperationException("Account not found");
        }

        // Verify user has access and appropriate permissions
        var membership = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == account.HouseholdId && hm.UserId == userId);

        if (membership == null)
        {
            throw new UnauthorizedAccessException("User does not have access to this account");
        }

        // Only Owner/Admin can recalculate balances
        if (membership.Role != HouseholdRole.Owner && membership.Role != HouseholdRole.Admin)
        {
            throw new UnauthorizedAccessException("Only Owners and Admins can recalculate balances");
        }

        // Calculate balance from all posted transactions
        var calculatedBalance = account.Transactions
            .Where(t => t.Status == TransactionStatus.Posted)
            .Sum(t => t.Amount);

        // Update account balance
        var oldBalance = account.CurrentBalance;
        account.CurrentBalance = calculatedBalance;
        account.AvailableBalance = calculatedBalance;
        account.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Recalculated balance for account {AccountId}: {OldBalance} → {NewBalance}",
            accountId, oldBalance, calculatedBalance);

        return calculatedBalance;
    }

    public async Task<BalanceVerificationDto> VerifyAccountBalanceAsync(Guid accountId, Guid userId)
    {
        var account = await _context.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == accountId);

        if (account == null)
        {
            throw new InvalidOperationException("Account not found");
        }

        // Verify user has access
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == account.HouseholdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this account");
        }

        // Calculate balance from all posted transactions
        var postedTransactions = account.Transactions
            .Where(t => t.Status == TransactionStatus.Posted)
            .ToList();

        var calculatedBalance = postedTransactions.Sum(t => t.Amount);
        var difference = account.CurrentBalance - calculatedBalance;

        var lastTransaction = postedTransactions
            .OrderByDescending(t => t.TransactionDate)
            .FirstOrDefault();

        return new BalanceVerificationDto
        {
            AccountId = accountId,
            CurrentBalance = account.CurrentBalance,
            CalculatedBalance = calculatedBalance,
            Difference = difference,
            TransactionCount = postedTransactions.Count,
            LastTransactionDate = lastTransaction?.TransactionDate
        };
    }

    public async Task CreateDailySnapshotsAsync(Guid householdId, Guid userId)
    {
        // Verify user has access
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this household");
        }

        // Get all active accounts in the household
        var accounts = await _context.Accounts
            .Where(a => a.HouseholdId == householdId && a.IsActive)
            .ToListAsync();

        var today = DateTime.UtcNow.Date;
        var snapshotsCreated = 0;
        var snapshotsUpdated = 0;

        foreach (var account in accounts)
        {
            // Check if snapshot already exists for today
            var existingSnapshot = await _context.BalanceSnapshots
                .FirstOrDefaultAsync(bs => bs.AccountId == account.Id && bs.SnapshotDate.Date == today);

            if (existingSnapshot != null)
            {
                // Update existing snapshot
                existingSnapshot.Balance = account.CurrentBalance;
                snapshotsUpdated++;
            }
            else
            {
                // Create new snapshot
                var snapshot = new BalanceSnapshot
                {
                    Id = Guid.NewGuid(),
                    AccountId = account.Id,
                    SnapshotDate = today,
                    Balance = account.CurrentBalance,
                    CreatedAt = DateTime.UtcNow
                };

                _context.BalanceSnapshots.Add(snapshot);
                snapshotsCreated++;
            }
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Created {Created} and updated {Updated} daily snapshots for household {HouseholdId}",
            snapshotsCreated, snapshotsUpdated, householdId);
    }

    public async Task<List<BalanceTrendDto>> GetBalanceTrendAsync(Guid accountId, Guid userId, DateTime startDate, DateTime endDate, TrendInterval interval)
    {
        var account = await _context.Accounts.FindAsync(accountId);

        if (account == null)
        {
            throw new InvalidOperationException("Account not found");
        }

        // Verify user has access
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == account.HouseholdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this account");
        }

        // Get balance snapshots in the date range
        var snapshots = await _context.BalanceSnapshots
            .Where(bs => bs.AccountId == accountId &&
                         bs.SnapshotDate >= startDate &&
                         bs.SnapshotDate <= endDate)
            .OrderBy(bs => bs.SnapshotDate)
            .ToListAsync();

        // If no snapshots exist, calculate from transactions
        if (!snapshots.Any())
        {
            return await CalculateTrendFromTransactionsAsync(accountId, startDate, endDate, interval);
        }

        // Group snapshots by interval
        var trends = new List<BalanceTrendDto>();
        decimal previousBalance = 0;
        bool isFirst = true;

        var groupedSnapshots = interval switch
        {
            TrendInterval.Daily => snapshots.GroupBy(s => s.SnapshotDate.Date),
            TrendInterval.Weekly => snapshots.GroupBy(s => GetWeekStart(s.SnapshotDate)),
            TrendInterval.Monthly => snapshots.GroupBy(s => new DateTime(s.SnapshotDate.Year, s.SnapshotDate.Month, 1)),
            _ => snapshots.GroupBy(s => s.SnapshotDate.Date)
        };

        foreach (var group in groupedSnapshots)
        {
            var lastSnapshot = group.OrderByDescending(s => s.SnapshotDate).First();
            var balance = lastSnapshot.Balance;
            var change = isFirst ? 0 : balance - previousBalance;

            trends.Add(new BalanceTrendDto
            {
                Date = group.Key,
                Balance = balance,
                Change = change
            });

            previousBalance = balance;
            isFirst = false;
        }

        return trends;
    }

    private async Task<List<BalanceTrendDto>> CalculateTrendFromTransactionsAsync(Guid accountId, DateTime startDate, DateTime endDate, TrendInterval interval)
    {
        // Get all transactions before and during the period
        var transactions = await _context.Transactions
            .Where(t => t.AccountId == accountId &&
                       t.Status == TransactionStatus.Posted &&
                       t.TransactionDate <= endDate)
            .OrderBy(t => t.TransactionDate)
            .ToListAsync();

        if (!transactions.Any())
        {
            return new List<BalanceTrendDto>();
        }

        // Calculate running balance at each date
        decimal runningBalance = 0;
        var dailyBalances = new Dictionary<DateTime, decimal>();

        foreach (var tx in transactions)
        {
            runningBalance += tx.Amount;
            var date = tx.TransactionDate.Date;

            // Keep only the last balance for each day
            dailyBalances[date] = runningBalance;
        }

        // Filter to date range and group by interval
        var trends = new List<BalanceTrendDto>();
        decimal previousBalance = 0;
        bool isFirst = true;

        var filteredBalances = dailyBalances
            .Where(kvp => kvp.Key >= startDate.Date && kvp.Key <= endDate.Date)
            .OrderBy(kvp => kvp.Key);

        var groupedBalances = interval switch
        {
            TrendInterval.Daily => filteredBalances.GroupBy(kvp => kvp.Key),
            TrendInterval.Weekly => filteredBalances.GroupBy(kvp => GetWeekStart(kvp.Key)),
            TrendInterval.Monthly => filteredBalances.GroupBy(kvp => new DateTime(kvp.Key.Year, kvp.Key.Month, 1)),
            _ => filteredBalances.GroupBy(kvp => kvp.Key)
        };

        foreach (var group in groupedBalances)
        {
            var balance = group.Last().Value;
            var change = isFirst ? 0 : balance - previousBalance;

            trends.Add(new BalanceTrendDto
            {
                Date = group.Key,
                Balance = balance,
                Change = change
            });

            previousBalance = balance;
            isFirst = false;
        }

        return trends;
    }

    private static DateTime GetWeekStart(DateTime date)
    {
        // Get the Monday of the week containing this date
        int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.AddDays(-1 * diff).Date;
    }
}
