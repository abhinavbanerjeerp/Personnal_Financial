namespace PersonalFinance.Api.Models.Entities;

public class BalanceSnapshot
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public DateTime SnapshotDate { get; set; }
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Account Account { get; set; } = null!;
}
