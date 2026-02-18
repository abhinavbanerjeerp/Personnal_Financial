namespace PersonalFinance.Api.Models.DTOs.Account;

public class BalanceSnapshotDto
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public DateTime SnapshotDate { get; set; }
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }
}
