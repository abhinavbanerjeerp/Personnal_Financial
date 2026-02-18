using System.ComponentModel.DataAnnotations;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Transaction;

public class CreateTransactionDto
{
    [Required]
    public Guid AccountId { get; set; }

    [Required]
    public DateTime TransactionDate { get; set; }

    [Required]
    [Range(typeof(decimal), "-999999999.99", "999999999.99")]
    public decimal Amount { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 1)]
    public required string Description { get; set; }

    [StringLength(200)]
    public string? PayeePayor { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public Guid? CategoryId { get; set; }

    [Required]
    public TransactionType Type { get; set; } = TransactionType.Debit;

    public TransactionStatus Status { get; set; } = TransactionStatus.Posted;
}
