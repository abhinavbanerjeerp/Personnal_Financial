using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Account;

public class AccountDetailDto
{
    public Guid Id { get; set; }
    public Guid HouseholdId { get; set; }
    public required string Name { get; set; }
    public string? AccountNumber { get; set; }
    public string? Institution { get; set; }
    public AccountType AccountType { get; set; }
    public string AccountTypeName => AccountType.ToString();
    public string Currency { get; set; } = "USD";
    public decimal CurrentBalance { get; set; }
    public decimal? AvailableBalance { get; set; }
    public decimal? CreditLimit { get; set; }
    public decimal? InterestRate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    // Summary information
    public int TransactionCount { get; set; }
    public DateTime? LastTransactionDate { get; set; }
}
