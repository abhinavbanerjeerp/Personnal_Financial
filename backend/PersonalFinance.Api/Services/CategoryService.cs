using Microsoft.EntityFrameworkCore;
using PersonalFinance.Api.Data;
using PersonalFinance.Api.Models.DTOs.Category;
using PersonalFinance.Api.Models.Entities;

namespace PersonalFinance.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ApplicationDbContext context, ILogger<CategoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<CategoryDto>> GetCategoriesAsync(Guid householdId, Guid userId)
    {
        // Verify user has access to household
        var hasAccess = await _context.HouseholdMembers
            .AnyAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);

        if (!hasAccess)
        {
            throw new UnauthorizedAccessException("User does not have access to this household");
        }

        // Get system categories + household custom categories
        var categories = await _context.Categories
            .Where(c => c.IsSystem || c.HouseholdId == householdId)
            .Where(c => c.IsActive)
            .OrderBy(c => c.Type)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                HouseholdId = c.HouseholdId,
                Name = c.Name,
                ParentCategoryId = c.ParentCategoryId,
                ParentCategoryName = c.ParentCategory != null ? c.ParentCategory.Name : null,
                Type = c.Type,
                Icon = c.Icon,
                Color = c.Color,
                IsSystem = c.IsSystem,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync();

        return categories;
    }

    public async Task<CategoryDto> GetCategoryByIdAsync(Guid categoryId, Guid userId)
    {
        var category = await _context.Categories
            .Include(c => c.ParentCategory)
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (category == null)
        {
            throw new InvalidOperationException("Category not found");
        }

        // If not a system category, verify user has access to the household
        if (!category.IsSystem && category.HouseholdId.HasValue)
        {
            var hasAccess = await _context.HouseholdMembers
                .AnyAsync(hm => hm.HouseholdId == category.HouseholdId.Value && hm.UserId == userId);

            if (!hasAccess)
            {
                throw new UnauthorizedAccessException("User does not have access to this category");
            }
        }

        return new CategoryDto
        {
            Id = category.Id,
            HouseholdId = category.HouseholdId,
            Name = category.Name,
            ParentCategoryId = category.ParentCategoryId,
            ParentCategoryName = category.ParentCategory?.Name,
            Type = category.Type,
            Icon = category.Icon,
            Color = category.Color,
            IsSystem = category.IsSystem,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt
        };
    }

    public async Task<CategoryDto> CreateCategoryAsync(Guid householdId, CreateCategoryDto createDto, Guid userId)
    {
        // Verify user has access and appropriate permissions
        var membership = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == householdId && hm.UserId == userId);

        if (membership == null)
        {
            throw new UnauthorizedAccessException("User does not have access to this household");
        }

        // Viewers cannot create categories
        if (membership.Role == HouseholdRole.Viewer)
        {
            throw new UnauthorizedAccessException("Viewers cannot create categories");
        }

        // Validate parent category if specified
        if (createDto.ParentCategoryId.HasValue)
        {
            var parentCategory = await _context.Categories.FindAsync(createDto.ParentCategoryId.Value);
            if (parentCategory == null)
            {
                throw new InvalidOperationException("Parent category not found");
            }

            if (!parentCategory.IsSystem && parentCategory.HouseholdId != householdId)
            {
                throw new InvalidOperationException("Parent category does not belong to this household");
            }
        }

        var category = new Category
        {
            Id = Guid.NewGuid(),
            HouseholdId = householdId,
            Name = createDto.Name,
            ParentCategoryId = createDto.ParentCategoryId,
            Type = createDto.Type,
            Icon = createDto.Icon,
            Color = createDto.Color,
            IsSystem = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Category {CategoryId} created by user {UserId} in household {HouseholdId}",
            category.Id, userId, householdId);

        return await GetCategoryByIdAsync(category.Id, userId);
    }

    public async Task<CategoryDto> UpdateCategoryAsync(Guid categoryId, CreateCategoryDto updateDto, Guid userId)
    {
        var category = await _context.Categories.FindAsync(categoryId);

        if (category == null)
        {
            throw new InvalidOperationException("Category not found");
        }

        // Cannot update system categories
        if (category.IsSystem)
        {
            throw new InvalidOperationException("Cannot update system categories");
        }

        if (!category.HouseholdId.HasValue)
        {
            throw new InvalidOperationException("Invalid category configuration");
        }

        // Verify user has access
        var membership = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == category.HouseholdId.Value && hm.UserId == userId);

        if (membership == null)
        {
            throw new UnauthorizedAccessException("User does not have access to this category");
        }

        // Viewers cannot update
        if (membership.Role == HouseholdRole.Viewer)
        {
            throw new UnauthorizedAccessException("Viewers cannot update categories");
        }

        // Update category
        category.Name = updateDto.Name;
        category.ParentCategoryId = updateDto.ParentCategoryId;
        category.Type = updateDto.Type;
        category.Icon = updateDto.Icon;
        category.Color = updateDto.Color;

        await _context.SaveChangesAsync();

        _logger.LogInformation("Category {CategoryId} updated by user {UserId}", categoryId, userId);

        return await GetCategoryByIdAsync(categoryId, userId);
    }

    public async Task DeleteCategoryAsync(Guid categoryId, Guid userId)
    {
        var category = await _context.Categories
            .Include(c => c.Transactions)
            .FirstOrDefaultAsync(c => c.Id == categoryId);

        if (category == null)
        {
            throw new InvalidOperationException("Category not found");
        }

        // Cannot delete system categories
        if (category.IsSystem)
        {
            throw new InvalidOperationException("Cannot delete system categories");
        }

        if (!category.HouseholdId.HasValue)
        {
            throw new InvalidOperationException("Invalid category configuration");
        }

        // Verify user has access
        var membership = await _context.HouseholdMembers
            .FirstOrDefaultAsync(hm => hm.HouseholdId == category.HouseholdId.Value && hm.UserId == userId);

        if (membership == null)
        {
            throw new UnauthorizedAccessException("User does not have access to this category");
        }

        // Only Owner/Admin can delete
        if (membership.Role != HouseholdRole.Owner && membership.Role != HouseholdRole.Admin)
        {
            throw new UnauthorizedAccessException("Only Owners and Admins can delete categories");
        }

        // If category has transactions, soft delete (mark inactive)
        if (category.Transactions.Any())
        {
            category.IsActive = false;
            _logger.LogInformation("Category {CategoryId} soft deleted (archived) by user {UserId}", categoryId, userId);
        }
        else
        {
            // Hard delete if no transactions
            _context.Categories.Remove(category);
            _logger.LogInformation("Category {CategoryId} hard deleted by user {UserId}", categoryId, userId);
        }

        await _context.SaveChangesAsync();
    }
}
