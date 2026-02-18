using System.ComponentModel.DataAnnotations;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Account;

public class CreateAccountDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Name { get; set; }

    [StringLength(50)]
    public string? AccountNumber { get; set; }

    [StringLength(100)]
    public string? Institution { get; set; }

    [Required]
    public AccountType AccountType { get; set; }

    [StringLength(3)]
    public string Currency { get; set; } = "USD";

    [Range(typeof(decimal), "-999999999.99", "999999999.99")]
    public decimal CurrentBalance { get; set; } = 0;

    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal? CreditLimit { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal? InterestRate { get; set; }
}
