using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Category;

public class CategoryDto
{
    public Guid Id { get; set; }
    public Guid? HouseholdId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? ParentCategoryId { get; set; }
    public string? ParentCategoryName { get; set; }
    public CategoryType Type { get; set; }
    public string TypeName => Type.ToString();
    public string? Icon { get; set; }
    public string? Color { get; set; }
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
