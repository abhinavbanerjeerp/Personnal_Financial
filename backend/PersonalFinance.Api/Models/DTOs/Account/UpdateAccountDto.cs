using System.ComponentModel.DataAnnotations;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Account;

public class UpdateAccountDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Name { get; set; }

    [StringLength(50)]
    public string? AccountNumber { get; set; }

    [StringLength(100)]
    public string? Institution { get; set; }

    [Range(typeof(decimal), "0", "999999999.99")]
    public decimal? CreditLimit { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal? InterestRate { get; set; }

    public bool IsActive { get; set; } = true;
}
