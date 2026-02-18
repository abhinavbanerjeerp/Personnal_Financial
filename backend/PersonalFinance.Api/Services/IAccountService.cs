using PersonalFinance.Api.Models.DTOs.Account;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Services;

public interface IAccountService
{
    /// <summary>
    /// Get all accounts for a specific household
    /// </summary>
    Task<List<AccountDto>> GetHouseholdAccountsAsync(Guid householdId, Guid userId);

    /// <summary>
    /// Get all accounts across all user's households
    /// </summary>
    Task<List<AccountDto>> GetUserAccountsAsync(Guid userId);

    /// <summary>
    /// Get account by ID with authorization check
    /// </summary>
    Task<AccountDetailDto> GetAccountByIdAsync(Guid accountId, Guid userId);

    /// <summary>
    /// Create a new account in a household
    /// </summary>
    Task<AccountDto> CreateAccountAsync(Guid householdId, CreateAccountDto createDto, Guid userId);

    /// <summary>
    /// Update an existing account
    /// </summary>
    Task<AccountDto> UpdateAccountAsync(Guid accountId, UpdateAccountDto updateDto, Guid userId);

    /// <summary>
    /// Soft delete (archive) an account
    /// </summary>
    Task DeleteAccountAsync(Guid accountId, Guid userId);

    /// <summary>
    /// Get account balance history
    /// </summary>
    Task<List<BalanceSnapshotDto>> GetAccountBalanceHistoryAsync(Guid accountId, Guid userId, DateTime? startDate = null, DateTime? endDate = null);
}
