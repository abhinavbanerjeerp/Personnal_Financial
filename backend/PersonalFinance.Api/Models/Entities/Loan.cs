namespace PersonalFinance.Api.Models.Entities;

/// <summary>
/// Basic structure for loan tracking (placeholder for future implementation)
/// </summary>
public class Loan
{
    public Guid Id { get; set; }
    public Guid AccountId { get; set; }
    public decimal PrincipalAmount { get; set; }
    public decimal CurrentBalance { get; set; }
    public decimal InterestRate { get; set; }
    public int TermMonths { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime MaturityDate { get; set; }
    public decimal MinimumPayment { get; set; }
    public PaymentFrequency PaymentFrequency { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation properties
    public Account Account { get; set; } = null!;
}
