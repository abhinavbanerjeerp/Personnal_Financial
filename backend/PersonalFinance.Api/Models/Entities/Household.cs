namespace PersonalFinance.Api.Models.Entities;

public class Household
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid CreatedByUserId { get; set; }

    // Navigation properties
    public User CreatedBy { get; set; } = null!;
    public ICollection<HouseholdMember> Members { get; set; } = new List<HouseholdMember>();
    public ICollection<Account> Accounts { get; set; } = new List<Account>();
    public ICollection<Category> CustomCategories { get; set; } = new List<Category>();
    public ICollection<ImportBatch> ImportBatches { get; set; } = new List<ImportBatch>();
}
