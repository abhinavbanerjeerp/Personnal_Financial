using Microsoft.EntityFrameworkCore;
using PersonalFinance.Api.Data;
using PersonalFinance.Api.Models.DTOs.Transaction;
using PersonalFinance.Api.Models.Entities;
using TransactionEntity = PersonalFinance.Api.Models.Entities.Transaction;

namespace PersonalFinance.Api.Services;

public class TransactionService : ITransactionService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TransactionService> _logger;

    public TransactionService(ApplicationDbContext context, ILogger<TransactionService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResultDto<TransactionDto>> GetTransactionsAsync(Guid userId, TransactionFilterDto filter)
    {
        // Get all household IDs user has access to
        var householdIds = await _context.HouseholdMembers
            .Where(hm => hm.UserId == userId)
            .Select(hm => hm.HouseholdId)
            .ToListAsync();

        // Get account IDs for these households
        var accountIds = await _context.Accounts
            .Where(a => householdIds.Contains(a.HouseholdId))
            .Select(a => a.Id)
            .ToListAsync();

        // Build query
        var query = _context.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Where(t => accountIds.Contains(t.AccountId));

        // Apply filters
        query = ApplyFilters(query, filter);

        // Get total count
        var totalCount = await query.CountAsync();

        // Apply sorting
        query = ApplySorting(query, filter.SortBy, filter.SortDescending);

        // Apply pagination
        var transactions = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(t => new TransactionDto
            {
                Id = t.Id,
                AccountId = t.AccountId,
                AccountName = t.Account.Name,
                TransactionDate = t.TransactionDate,
                PostedDate = t.PostedDate,
                Amount = t.Amount,
                Description = t.Description,
                PayeePayor = t.PayeePayor,
                Notes = t.Notes,
                CategoryId = t.CategoryId,
                CategoryName = t.Category != null ? t.Category.Name : null,
                Type = t.Type,
                Status = t.Status,
                TransferId = t.TransferFrom != null ? t.TransferFrom.Id : (t.TransferTo != null ? t.TransferTo.Id : null),
                CreatedAt = t.CreatedAt,
                CreatedByUserId = t.CreatedByUserId,
                UpdatedAt = t.UpdatedAt,
                UpdatedByUserId = t.UpdatedByUserId
            })
            .ToListAsync();

        return new PagedResultDto<TransactionDto>
        {
            Items = transactions,
            TotalCount = totalCount,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<TransactionDto> GetTransactionByIdAsync(Guid transactionId, Guid userId)
    {
        var transaction = await _context.Transactions
            .Include(t => t.Account)
            .Include(t => t.Category)
            .Include(t => t.TransferFrom)
            .Include(t => t.TransferTo)
            .FirstOrDefaultAsync(t => t.Id == transactionId);

        if (transaction == null)
        {
            throw new InvalidOperationException("Transaction not found");
        }

        // Verify user has access to the account's household
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == transaction.Account.HouseholdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this transaction");
        }

        return new TransactionDto
        {
            Id = transaction.Id,
            AccountId = transaction.AccountId,
            AccountName = transaction.Account.Name,
            TransactionDate = transaction.TransactionDate,
            PostedDate = transaction.PostedDate,
            Amount = transaction.Amount,
            Description = transaction.Description,
            PayeePayor = transaction.PayeePayor,
            Notes = transaction.Notes,
            CategoryId = transaction.CategoryId,
            CategoryName = transaction.Category?.Name,
            Type = transaction.Type,
            Status = transaction.Status,
            TransferId = transaction.Transfer?.Id,
            CreatedAt = transaction.CreatedAt,
            CreatedByUserId = transaction.CreatedByUserId,
            UpdatedAt = transaction.UpdatedAt,
            UpdatedByUserId = transaction.UpdatedByUserId
        };
    }

    public async Task<PagedResultDto<TransactionDto>> GetAccountTransactionsAsync(Guid accountId, Guid userId, TransactionFilterDto filter)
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

        // Override account filter
        filter.AccountId = accountId;

        return await GetTransactionsAsync(userId, filter);
    }

    public async Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto createDto, Guid userId)
    {
        var account = await _context.Accounts.FindAsync(createDto.AccountId);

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

        // Viewers cannot create transactions
        if (membership.Role == HouseholdRole.Viewer)
        {
            throw new UnauthorizedAccessException("Viewers cannot create transactions");
        }

        // Validate category belongs to household or is a system category
        if (createDto.CategoryId.HasValue)
        {
            var category = await _context.Categories.FindAsync(createDto.CategoryId.Value);
            if (category == null)
            {
                throw new InvalidOperationException("Category not found");
            }

            if (!category.IsSystem && category.HouseholdId != account.HouseholdId)
            {
                throw new InvalidOperationException("Category does not belong to this household");
            }
        }

        var transaction = new TransactionEntity
        {
            Id = Guid.NewGuid(),
            AccountId = createDto.AccountId,
            TransactionDate = createDto.TransactionDate,
            PostedDate = createDto.Status == TransactionStatus.Posted ? DateTime.UtcNow : null,
            Amount = createDto.Amount,
            Description = createDto.Description,
            PayeePayor = createDto.PayeePayor,
            Notes = createDto.Notes,
            CategoryId = createDto.CategoryId,
            Type = createDto.Type,
            Status = createDto.Status,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedByUserId = userId
        };

        _context.Transactions.Add(transaction);

        // Update account balance
        account.CurrentBalance += transaction.Amount;
        account.AvailableBalance = account.CurrentBalance;
        account.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Transaction {TransactionId} created by user {UserId} for account {AccountId}",
            transaction.Id, userId, createDto.AccountId);

        return await GetTransactionByIdAsync(transaction.Id, userId);
    }

    public async Task<(TransactionDto FromTransaction, TransactionDto ToTransaction)> CreateTransferAsync(CreateTransferDto createDto, Guid userId)
    {
        if (createDto.FromAccountId == createDto.ToAccountId)
        {
            throw new InvalidOperationException("Cannot transfer to the same account");
        }

        var fromAccount = await _context.Accounts.FindAsync(createDto.FromAccountId);
        var toAccount = await _context.Accounts.FindAsync(createDto.ToAccountId);

        if (fromAccount == null || toAccount == null)
        {
            throw new InvalidOperationException("One or both accounts not found");
        }

        // Verify user has access to both accounts
        var fromHouseholdMember = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == fromAccount.HouseholdId && hm.UserId == userId);

        var toHouseholdMember = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == toAccount.HouseholdId && hm.UserId == userId);

        if (fromHouseholdMember == null || toHouseholdMember == null)
        {
            throw new UnauthorizedAccessException("User does not have access to one or both accounts");
        }

        // Viewers cannot create transfers
        if (fromHouseholdMember.Role == HouseholdRole.Viewer || toHouseholdMember.Role == HouseholdRole.Viewer)
        {
            throw new UnauthorizedAccessException("Viewers cannot create transfers");
        }

        // Create transfer record
        var transfer = new Transfer
        {
            Id = Guid.NewGuid(),
            Amount = createDto.Amount,
            TransferDate = createDto.TransferDate,
            Notes = createDto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        // Create FROM transaction (debit/negative)
        var fromTransaction = new TransactionEntity
        {
            Id = Guid.NewGuid(),
            AccountId = createDto.FromAccountId,
            TransactionDate = createDto.TransferDate,
            PostedDate = DateTime.UtcNow,
            Amount = -createDto.Amount,
            Description = $"Transfer to {toAccount.Name}",
            Notes = createDto.Notes,
            Type = TransactionType.Transfer,
            Status = TransactionStatus.Posted,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedByUserId = userId
        };

        // Create TO transaction (credit/positive)
        var toTransaction = new TransactionEntity
        {
            Id = Guid.NewGuid(),
            AccountId = createDto.ToAccountId,
            TransactionDate = createDto.TransferDate,
            PostedDate = DateTime.UtcNow,
            Amount = createDto.Amount,
            Description = $"Transfer from {fromAccount.Name}",
            Notes = createDto.Notes,
            Type = TransactionType.Transfer,
            Status = TransactionStatus.Posted,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedByUserId = userId
        };

        // Link transactions to transfer
        transfer.FromTransactionId = fromTransaction.Id;
        transfer.ToTransactionId = toTransaction.Id;

        _context.Transfers.Add(transfer);
        _context.Transactions.Add(fromTransaction);
        _context.Transactions.Add(toTransaction);

        // Update account balances
        fromAccount.CurrentBalance -= createDto.Amount;
        fromAccount.AvailableBalance = fromAccount.CurrentBalance;
        fromAccount.UpdatedAt = DateTime.UtcNow;

        toAccount.CurrentBalance += createDto.Amount;
        toAccount.AvailableBalance = toAccount.CurrentBalance;
        toAccount.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Transfer {TransferId} created by user {UserId} from account {FromAccountId} to {ToAccountId}",
            transfer.Id, userId, createDto.FromAccountId, createDto.ToAccountId);

        var fromDto = await GetTransactionByIdAsync(fromTransaction.Id, userId);
        var toDto = await GetTransactionByIdAsync(toTransaction.Id, userId);

        return (fromDto, toDto);
    }

    public async Task<TransactionDto> UpdateTransactionAsync(Guid transactionId, UpdateTransactionDto updateDto, Guid userId)
    {
        var transaction = await _context.Transactions
            .Include(t => t.Account)
            .FirstOrDefaultAsync(t => t.Id == transactionId);

        if (transaction == null)
        {
            throw new InvalidOperationException("Transaction not found");
        }

        // Verify user has access
        var membership = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == transaction.Account.HouseholdId && hm.UserId == userId);

        if (membership == null)
        {
            throw new UnauthorizedAccessException("User does not have access to this transaction");
        }

        // Viewers cannot update
        if (membership.Role == HouseholdRole.Viewer)
        {
            throw new UnauthorizedAccessException("Viewers cannot update transactions");
        }

        // Cannot update transfer transactions individually
        if (transaction.Transfer != null)
        {
            throw new InvalidOperationException("Cannot update transfer transactions. Delete and recreate the transfer.");
        }

        // Store old amount for balance adjustment
        var oldAmount = transaction.Amount;

        // Update transaction
        transaction.TransactionDate = updateDto.TransactionDate;
        transaction.Amount = updateDto.Amount;
        transaction.Description = updateDto.Description;
        transaction.PayeePayor = updateDto.PayeePayor;
        transaction.Notes = updateDto.Notes;
        transaction.CategoryId = updateDto.CategoryId;
        transaction.Type = updateDto.Type;
        transaction.Status = updateDto.Status;
        transaction.PostedDate = updateDto.Status == TransactionStatus.Posted ? DateTime.UtcNow : null;
        transaction.UpdatedAt = DateTime.UtcNow;
        transaction.UpdatedByUserId = userId;

        // Adjust account balance (remove old amount, add new amount)
        var account = transaction.Account;
        account.CurrentBalance = account.CurrentBalance - oldAmount + updateDto.Amount;
        account.AvailableBalance = account.CurrentBalance;
        account.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Transaction {TransactionId} updated by user {UserId}", transactionId, userId);

        return await GetTransactionByIdAsync(transactionId, userId);
    }

    public async Task DeleteTransactionAsync(Guid transactionId, Guid userId)
    {
        var transaction = await _context.Transactions
            .Include(t => t.Account)
            .Include(t => t.TransferFrom)
            .Include(t => t.TransferTo)
            .FirstOrDefaultAsync(t => t.Id == transactionId);

        if (transaction == null)
        {
            throw new InvalidOperationException("Transaction not found");
        }

        // Verify user has access
        var membership = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == transaction.Account.HouseholdId && hm.UserId == userId);

        if (membership == null)
        {
            throw new UnauthorizedAccessException("User does not have access to this transaction");
        }

        // Only Owner/Admin can delete
        if (membership.Role != HouseholdRole.Owner && membership.Role != HouseholdRole.Admin)
        {
            throw new UnauthorizedAccessException("Only Owners and Admins can delete transactions");
        }

        // If part of a transfer, delete both transactions and the transfer record
        if (transaction.Transfer != null)
        {
            var transfer = transaction.Transfer;
            var fromTransaction = await _context.Transactions.FindAsync(transfer.FromTransactionId);
            var toTransaction = await _context.Transactions.FindAsync(transfer.ToTransactionId);

            if (fromTransaction != null)
            {
                var fromAccount = await _context.Accounts.FindAsync(fromTransaction.AccountId);
                if (fromAccount != null)
                {
                    fromAccount.CurrentBalance -= fromTransaction.Amount;
                    fromAccount.AvailableBalance = fromAccount.CurrentBalance;
                    fromAccount.UpdatedAt = DateTime.UtcNow;
                }
                _context.Transactions.Remove(fromTransaction);
            }

            if (toTransaction != null)
            {
                var toAccount = await _context.Accounts.FindAsync(toTransaction.AccountId);
                if (toAccount != null)
                {
                    toAccount.CurrentBalance -= toTransaction.Amount;
                    toAccount.AvailableBalance = toAccount.CurrentBalance;
                    toAccount.UpdatedAt = DateTime.UtcNow;
                }
                _context.Transactions.Remove(toTransaction);
            }

            _context.Transfers.Remove(transfer);
            _logger.LogInformation("Transfer {TransferId} deleted by user {UserId}", transfer.Id, userId);
        }
        else
        {
            // Adjust account balance
            var account = transaction.Account;
            account.CurrentBalance -= transaction.Amount;
            account.AvailableBalance = account.CurrentBalance;
            account.UpdatedAt = DateTime.UtcNow;

            _context.Transactions.Remove(transaction);
            _logger.LogInformation("Transaction {TransactionId} deleted by user {UserId}", transactionId, userId);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<TransactionStatsDto> GetAccountStatsAsync(Guid accountId, Guid userId, DateTime? startDate = null, DateTime? endDate = null)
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

        var query = _context.Transactions.Where(t => t.AccountId == accountId);

        if (startDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate <= endDate.Value);
        }

        var transactions = await query.ToListAsync();

        var income = transactions.Where(t => t.Amount > 0).Sum(t => t.Amount);
        var expenses = Math.Abs(transactions.Where(t => t.Amount < 0).Sum(t => t.Amount));

        return new TransactionStatsDto
        {
            TotalTransactions = transactions.Count,
            TotalIncome = income,
            TotalExpenses = expenses,
            NetCashFlow = income - expenses,
            AverageTransaction = transactions.Any() ? transactions.Average(t => Math.Abs(t.Amount)) : 0,
            FirstTransactionDate = transactions.Any() ? transactions.Min(t => t.TransactionDate) : null,
            LastTransactionDate = transactions.Any() ? transactions.Max(t => t.TransactionDate) : null
        };
    }

    private IQueryable<TransactionEntity> ApplyFilters(IQueryable<TransactionEntity> query, TransactionFilterDto filter)
    {
        if (filter.AccountId.HasValue)
        {
            query = query.Where(t => t.AccountId == filter.AccountId.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
        }

        if (filter.Type.HasValue)
        {
            query = query.Where(t => t.Type == filter.Type.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(t => t.Status == filter.Status.Value);
        }

        if (filter.StartDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate >= filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(t => t.TransactionDate <= filter.EndDate.Value);
        }

        if (filter.MinAmount.HasValue)
        {
            query = query.Where(t => Math.Abs(t.Amount) >= filter.MinAmount.Value);
        }

        if (filter.MaxAmount.HasValue)
        {
            query = query.Where(t => Math.Abs(t.Amount) <= filter.MaxAmount.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var searchLower = filter.SearchTerm.ToLower();
            query = query.Where(t =>
                t.Description.ToLower().Contains(searchLower) ||
                (t.PayeePayor != null && t.PayeePayor.ToLower().Contains(searchLower)) ||
                (t.Notes != null && t.Notes.ToLower().Contains(searchLower)));
        }

        return query;
    }

    private IQueryable<TransactionEntity> ApplySorting(IQueryable<TransactionEntity> query, string sortBy, bool descending)
    {
        return sortBy.ToLower() switch
        {
            "amount" => descending ? query.OrderByDescending(t => t.Amount) : query.OrderBy(t => t.Amount),
            "description" => descending ? query.OrderByDescending(t => t.Description) : query.OrderBy(t => t.Description),
            "category" => descending ? query.OrderByDescending(t => t.Category!.Name) : query.OrderBy(t => t.Category!.Name),
            "status" => descending ? query.OrderByDescending(t => t.Status) : query.OrderBy(t => t.Status),
            _ => descending ? query.OrderByDescending(t => t.TransactionDate) : query.OrderBy(t => t.TransactionDate)
        };
    }
}
