using PersonalFinance.Api.Models.DTOs.Transaction;

namespace PersonalFinance.Api.Services;

public interface ITransactionService
{
    /// <summary>
    /// Get transactions with filtering and pagination
    /// </summary>
    Task<PagedResultDto<TransactionDto>> GetTransactionsAsync(Guid userId, TransactionFilterDto filter);

    /// <summary>
    /// Get transaction by ID
    /// </summary>
    Task<TransactionDto> GetTransactionByIdAsync(Guid transactionId, Guid userId);

    /// <summary>
    /// Get transactions for a specific account
    /// </summary>
    Task<PagedResultDto<TransactionDto>> GetAccountTransactionsAsync(Guid accountId, Guid userId, TransactionFilterDto filter);

    /// <summary>
    /// Create a new transaction
    /// </summary>
    Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto createDto, Guid userId);

    /// <summary>
    /// Create a transfer between two accounts (creates 2 linked transactions)
    /// </summary>
    Task<(TransactionDto FromTransaction, TransactionDto ToTransaction)> CreateTransferAsync(CreateTransferDto createDto, Guid userId);

    /// <summary>
    /// Update an existing transaction
    /// </summary>
    Task<TransactionDto> UpdateTransactionAsync(Guid transactionId, UpdateTransactionDto updateDto, Guid userId);

    /// <summary>
    /// Delete a transaction
    /// </summary>
    Task DeleteTransactionAsync(Guid transactionId, Guid userId);

    /// <summary>
    /// Get transaction statistics for an account
    /// </summary>
    Task<TransactionStatsDto> GetAccountStatsAsync(Guid accountId, Guid userId, DateTime? startDate = null, DateTime? endDate = null);
}

public class TransactionStatsDto
{
    public int TotalTransactions { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetCashFlow { get; set; }
    public decimal AverageTransaction { get; set; }
    public DateTime? FirstTransactionDate { get; set; }
    public DateTime? LastTransactionDate { get; set; }
}
