using System.ComponentModel.DataAnnotations;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Models.DTOs.Category;

public class CreateCategoryDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public required string Name { get; set; }

    public Guid? ParentCategoryId { get; set; }

    [Required]
    public CategoryType Type { get; set; }

    [StringLength(50)]
    public string? Icon { get; set; }

    [StringLength(20)]
    public string? Color { get; set; }
}
