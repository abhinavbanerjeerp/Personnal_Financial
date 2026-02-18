using PersonalFinance.Api.Models.DTOs.Account;

namespace PersonalFinance.Api.Services;

public interface IBalanceService
{
    /// <summary>
    /// Create a balance snapshot for an account
    /// </summary>
    Task<BalanceSnapshotDto> CreateBalanceSnapshotAsync(Guid accountId, Guid userId);

    /// <summary>
    /// Get balance history for an account
    /// </summary>
    Task<List<BalanceSnapshotDto>> GetBalanceHistoryAsync(Guid accountId, Guid userId, DateTime? startDate = null, DateTime? endDate = null);

    /// <summary>
    /// Recalculate account balance from all transactions
    /// </summary>
    Task<decimal> RecalculateAccountBalanceAsync(Guid accountId, Guid userId);

    /// <summary>
    /// Verify account balance matches transaction sum
    /// </summary>
    Task<BalanceVerificationDto> VerifyAccountBalanceAsync(Guid accountId, Guid userId);

    /// <summary>
    /// Create daily balance snapshots for all active accounts in a household
    /// </summary>
    Task CreateDailySnapshotsAsync(Guid householdId, Guid userId);

    /// <summary>
    /// Get balance trend data for charts (daily/weekly/monthly aggregations)
    /// </summary>
    Task<List<BalanceTrendDto>> GetBalanceTrendAsync(Guid accountId, Guid userId, DateTime startDate, DateTime endDate, TrendInterval interval);
}

public class BalanceVerificationDto
{
    public Guid AccountId { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal CalculatedBalance { get; set; }
    public decimal Difference { get; set; }
    public bool IsBalanced => Difference == 0;
    public int TransactionCount { get; set; }
    public DateTime? LastTransactionDate { get; set; }
}

public class BalanceTrendDto
{
    public DateTime Date { get; set; }
    public decimal Balance { get; set; }
    public decimal Change { get; set; }
}

public enum TrendInterval
{
    Daily,
    Weekly,
    Monthly
}
