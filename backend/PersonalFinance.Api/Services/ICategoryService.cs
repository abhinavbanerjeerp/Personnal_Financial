using PersonalFinance.Api.Models.DTOs.Category;

namespace PersonalFinance.Api.Services;

public interface ICategoryService
{
    /// <summary>
    /// Get all categories (system + household custom categories)
    /// </summary>
    Task<List<CategoryDto>> GetCategoriesAsync(Guid householdId, Guid userId);

    /// <summary>
    /// Get category by ID
    /// </summary>
    Task<CategoryDto> GetCategoryByIdAsync(Guid categoryId, Guid userId);

    /// <summary>
    /// Create a custom household category
    /// </summary>
    Task<CategoryDto> CreateCategoryAsync(Guid householdId, CreateCategoryDto createDto, Guid userId);

    /// <summary>
    /// Update a custom category (cannot update system categories)
    /// </summary>
    Task<CategoryDto> UpdateCategoryAsync(Guid categoryId, CreateCategoryDto updateDto, Guid userId);

    /// <summary>
    /// Delete a custom category (cannot delete system categories)
    /// </summary>
    Task DeleteCategoryAsync(Guid categoryId, Guid userId);
}
