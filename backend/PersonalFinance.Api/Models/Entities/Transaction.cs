namespace PersonalFinance.Api.Models.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime? PostedDate { get; set; }
    public decimal Amount { get; set; } // Positive = credit, Negative = debit
    public required string Description { get; set; }
    public string? PayeePayor { get; set; }
    public string? Notes { get; set; }
    public Guid? CategoryId { get; set; }
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Posted;
    public Guid? ImportBatchId { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }

    // Navigation properties
    public Account Account { get; set; } = null!;
    public Category? Category { get; set; }
    public ImportBatch? ImportBatch { get; set; }
    public User? CreatedBy { get; set; }
    public User? UpdatedBy { get; set; }

    // Transfer relationships
    public Transfer? TransferFrom { get; set; }
    public Transfer? TransferTo { get; set; }

    // Helper property to get the transfer this transaction is part of
    public Transfer? Transfer => TransferFrom ?? TransferTo;
}
