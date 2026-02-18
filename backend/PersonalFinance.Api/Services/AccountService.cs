using Microsoft.EntityFrameworkCore;
using PersonalFinance.Api.Data;
using PersonalFinance.Api.Models.DTOs.Account;
using PersonalFinance.Api.Models.Entities;
using AccountEntity = PersonalFinance.Api.Models.Entities.Account;

namespace PersonalFinance.Api.Services;

public class AccountService : IAccountService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<AccountService> _logger;

    public AccountService(ApplicationDbContext context, ILogger<AccountService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<AccountDto>> GetHouseholdAccountsAsync(Guid householdId, Guid userId)
    {
        // Verify user has access to this household
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this household");
        }

        var accounts = await _context.Accounts
            .Where(a => a.HouseholdId == householdId)
            .OrderByDescending(a => a.IsActive)
            .ThenBy(a => a.Name)
            .Select(a => new AccountDto
            {
                Id = a.Id,
                HouseholdId = a.HouseholdId,
                Name = a.Name,
                AccountNumber = a.AccountNumber,
                Institution = a.Institution,
                AccountType = a.AccountType,
                Currency = a.Currency,
                CurrentBalance = a.CurrentBalance,
                AvailableBalance = a.AvailableBalance,
                CreditLimit = a.CreditLimit,
                InterestRate = a.InterestRate,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                ClosedAt = a.ClosedAt
            })
            .ToListAsync();

        return accounts;
    }

    public async Task<List<AccountDto>> GetUserAccountsAsync(Guid userId)
    {
        // Get all households the user belongs to
        var householdIds = await _context.HouseholdMembers
            .Where(hm => hm.UserId == userId)
            .Select(hm => hm.HouseholdId)
            .ToListAsync();

        var accounts = await _context.Accounts
            .Where(a => householdIds.Contains(a.HouseholdId))
            .OrderByDescending(a => a.IsActive)
            .ThenBy(a => a.Name)
            .Select(a => new AccountDto
            {
                Id = a.Id,
                HouseholdId = a.HouseholdId,
                Name = a.Name,
                AccountNumber = a.AccountNumber,
                Institution = a.Institution,
                AccountType = a.AccountType,
                Currency = a.Currency,
                CurrentBalance = a.CurrentBalance,
                AvailableBalance = a.AvailableBalance,
                CreditLimit = a.CreditLimit,
                InterestRate = a.InterestRate,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt,
                ClosedAt = a.ClosedAt
            })
            .ToListAsync();

        return accounts;
    }

    public async Task<AccountDetailDto> GetAccountByIdAsync(Guid accountId, Guid userId)
    {
        var account = await _context.Accounts
            .Include(a => a.Transactions)
            .FirstOrDefaultAsync(a => a.Id == accountId);

        if (account == null)
        {
            throw new InvalidOperationException("Account not found");
        }

        // Verify user has access to the household this account belongs to
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == account.HouseholdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this account");
        }

        var lastTransaction = account.Transactions
            .OrderByDescending(t => t.TransactionDate)
            .FirstOrDefault();

        return new AccountDetailDto
        {
            Id = account.Id,
            HouseholdId = account.HouseholdId,
            Name = account.Name,
            AccountNumber = account.AccountNumber,
            Institution = account.Institution,
            AccountType = account.AccountType,
            Currency = account.Currency,
            CurrentBalance = account.CurrentBalance,
            AvailableBalance = account.AvailableBalance,
            CreditLimit = account.CreditLimit,
            InterestRate = account.InterestRate,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt,
            UpdatedAt = account.UpdatedAt,
            ClosedAt = account.ClosedAt,
            TransactionCount = account.Transactions.Count,
            LastTransactionDate = lastTransaction?.TransactionDate
        };
    }

    public async Task<AccountDto> CreateAccountAsync(Guid householdId, CreateAccountDto createDto, Guid userId)
    {
        // Verify user has access to this household and has at least Member role
        var membership = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);

        if (membership == null)
        {
            throw new UnauthorizedAccessException("User does not have access to this household");
        }

        // Only Owner, Admin, and Member can create accounts (not Viewer)
        if (membership.Role == HouseholdRole.Viewer)
        {
            throw new UnauthorizedAccessException("Viewers cannot create accounts");
        }

        // Create the account
        var account = new AccountEntity
        {
            Id = Guid.NewGuid(),
            HouseholdId = householdId,
            Name = createDto.Name,
            AccountNumber = createDto.AccountNumber,
            Institution = createDto.Institution,
            AccountType = createDto.AccountType,
            Currency = createDto.Currency,
            CurrentBalance = createDto.CurrentBalance,
            AvailableBalance = createDto.CurrentBalance, // Initially same as current balance
            CreditLimit = createDto.CreditLimit,
            InterestRate = createDto.InterestRate,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Account {AccountId} created by user {UserId} in household {HouseholdId}",
            account.Id, userId, householdId);

        return new AccountDto
        {
            Id = account.Id,
            HouseholdId = account.HouseholdId,
            Name = account.Name,
            AccountNumber = account.AccountNumber,
            Institution = account.Institution,
            AccountType = account.AccountType,
            Currency = account.Currency,
            CurrentBalance = account.CurrentBalance,
            AvailableBalance = account.AvailableBalance,
            CreditLimit = account.CreditLimit,
            InterestRate = account.InterestRate,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt,
            UpdatedAt = account.UpdatedAt,
            ClosedAt = account.ClosedAt
        };
    }

    public async Task<AccountDto> UpdateAccountAsync(Guid accountId, UpdateAccountDto updateDto, Guid userId)
    {
        var account = await _context.Accounts.FindAsync(accountId);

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

        // Only Owner, Admin, and Member can update accounts (not Viewer)
        if (membership.Role == HouseholdRole.Viewer)
        {
            throw new UnauthorizedAccessException("Viewers cannot update accounts");
        }

        // Update account properties
        account.Name = updateDto.Name;
        account.AccountNumber = updateDto.AccountNumber;
        account.Institution = updateDto.Institution;
        account.CreditLimit = updateDto.CreditLimit;
        account.InterestRate = updateDto.InterestRate;
        account.IsActive = updateDto.IsActive;
        account.UpdatedAt = DateTime.UtcNow;

        if (!updateDto.IsActive && account.ClosedAt == null)
        {
            account.ClosedAt = DateTime.UtcNow;
        }
        else if (updateDto.IsActive && account.ClosedAt != null)
        {
            account.ClosedAt = null;
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Account {AccountId} updated by user {UserId}", accountId, userId);

        return new AccountDto
        {
            Id = account.Id,
            HouseholdId = account.HouseholdId,
            Name = account.Name,
            AccountNumber = account.AccountNumber,
            Institution = account.Institution,
            AccountType = account.AccountType,
            Currency = account.Currency,
            CurrentBalance = account.CurrentBalance,
            AvailableBalance = account.AvailableBalance,
            CreditLimit = account.CreditLimit,
            InterestRate = account.InterestRate,
            IsActive = account.IsActive,
            CreatedAt = account.CreatedAt,
            UpdatedAt = account.UpdatedAt,
            ClosedAt = account.ClosedAt
        };
    }

    public async Task DeleteAccountAsync(Guid accountId, Guid userId)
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

        // Only Owner and Admin can delete accounts
        if (membership.Role != HouseholdRole.Owner && membership.Role != HouseholdRole.Admin)
        {
            throw new UnauthorizedAccessException("Only Owners and Admins can delete accounts");
        }

        // Check if account has transactions
        if (account.Transactions.Any())
        {
            // Soft delete - mark as inactive instead of hard delete
            account.IsActive = false;
            account.ClosedAt = DateTime.UtcNow;
            account.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Account {AccountId} soft deleted (archived) by user {UserId}", accountId, userId);
        }
        else
        {
            // Hard delete if no transactions
            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Account {AccountId} hard deleted by user {UserId}", accountId, userId);
        }
    }

    public async Task<List<BalanceSnapshotDto>> GetAccountBalanceHistoryAsync(Guid accountId, Guid userId, DateTime? startDate = null, DateTime? endDate = null)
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
}
