namespace PersonalFinance.Api.Models.Entities;

public class Category
{
    public Guid Id { get; set; }
    public Guid? HouseholdId { get; set; } // Null for system categories
    public required string Name { get; set; }
    public Guid? ParentCategoryId { get; set; }
    public CategoryType Type { get; set; }
    public string? Icon { get; set; }
    public string? Color { get; set; }
    public bool IsSystem { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Household? Household { get; set; }
    public Category? ParentCategory { get; set; }
    public ICollection<Category> SubCategories { get; set; } = new List<Category>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
