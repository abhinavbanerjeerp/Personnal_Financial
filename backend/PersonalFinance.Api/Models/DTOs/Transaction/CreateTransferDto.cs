using System.ComponentModel.DataAnnotations;

namespace PersonalFinance.Api.Models.DTOs.Transaction;

public class CreateTransferDto
{
    [Required]
    public Guid FromAccountId { get; set; }

    [Required]
    public Guid ToAccountId { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999999.99")]
    public decimal Amount { get; set; }

    [Required]
    public DateTime TransferDate { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}
