using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Transaction;

public class TransactionDto
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public string? AccountName { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime? PostedDate { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? PayeePayor { get; set; }
    public string? Notes { get; set; }
    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public TransactionType Type { get; set; }
    public string TypeName => Type.ToString();
    public TransactionStatus Status { get; set; }
    public string StatusName => Status.ToString();
    public Guid? TransferId { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? UpdatedByUserId { get; set; }
}
