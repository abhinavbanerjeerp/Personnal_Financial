namespace PersonalFinance.Api.Models.Entities;

public class Transfer
{
    public Guid Id { get; set; }
    public Guid FromTransactionId { get; set; }
    public Guid ToTransactionId { get; set; }
    public decimal Amount { get; set; }
    public DateTime TransferDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Transaction FromTransaction { get; set; } = null!;
    public Transaction ToTransaction { get; set; } = null!;
}
