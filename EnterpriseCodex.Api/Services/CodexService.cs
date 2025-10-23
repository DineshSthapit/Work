using EnterpriseCodex.Api.Models;
using EnterpriseCodex.Api.Models.DTOs;

namespace EnterpriseCodex.Api.Services;

/// <summary>
/// Service implementation for Enterprise CODEX operations
/// In a real application, this would interact with a database through a repository pattern
/// </summary>
public class CodexService : ICodexService
{
    private readonly List<Category> _categories = new();
    private readonly List<SubCategory> _subCategories = new();
    private readonly ILogger<CodexService> _logger;

    public CodexService(ILogger<CodexService> logger)
    {
        _logger = logger;
        SeedData();
    }

    private void SeedData()
    {
        // Seed sample data
        var category1 = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Technology",
            Code = "TECH",
            Description = "Technology related categories",
            CreatedBy = "System",
            CreatedAt = DateTime.UtcNow
        };

        var category2 = new Category
        {
            Id = Guid.NewGuid(),
            Name = "Finance",
            Code = "FIN",
            Description = "Finance related categories",
            CreatedBy = "System",
            CreatedAt = DateTime.UtcNow
        };

        _categories.AddRange(new[] { category1, category2 });

        // Add subcategories for Technology
        var subCat1 = new SubCategory
        {
            Id = Guid.NewGuid(),
            CategoryId = category1.Id,
            Name = "Software Development",
            Code = "TECH-SD",
            Level = 1,
            DisplayOrder = 1,
            CreatedBy = "System"
        };

        var subCat2 = new SubCategory
        {
            Id = Guid.NewGuid(),
            CategoryId = category1.Id,
            Name = "Infrastructure",
            Code = "TECH-INFRA",
            Level = 1,
            DisplayOrder = 2,
            CreatedBy = "System"
        };

        // Nested subcategory
        var nestedSubCat1 = new SubCategory
        {
            Id = Guid.NewGuid(),
            CategoryId = category1.Id,
            ParentSubCategoryId = subCat1.Id,
            Name = "Frontend Development",
            Code = "TECH-SD-FE",
            Level = 2,
            DisplayOrder = 1,
            CreatedBy = "System"
        };

        _subCategories.AddRange(new[] { subCat1, subCat2, nestedSubCat1 });

        _logger.LogInformation("Seed data initialized with {CategoryCount} categories and {SubCategoryCount} subcategories",
            _categories.Count, _subCategories.Count);
    }

    public Task<IEnumerable<Category>> GetAllCategoriesAsync(bool includeInactive = false)
    {
        _logger.LogInformation("Retrieving all categories. IncludeInactive: {IncludeInactive}", includeInactive);
        var categories = includeInactive ? _categories : _categories.Where(c => c.IsActive);
        return Task.FromResult(categories.AsEnumerable());
    }

    public Task<Category?> GetCategoryByIdAsync(Guid id)
    {
        _logger.LogInformation("Retrieving category with ID: {CategoryId}", id);
        var category = _categories.FirstOrDefault(c => c.Id == id);
        return Task.FromResult(category);
    }

    public Task<Category?> GetCategoryByCodeAsync(string code)
    {
        _logger.LogInformation("Retrieving category with Code: {Code}", code);
        var category = _categories.FirstOrDefault(c => c.Code == code);
        return Task.FromResult(category);
    }

    public Task<Category> CreateCategoryAsync(CategoryRequestDto categoryDto, string createdBy)
    {
        _logger.LogInformation("Creating new category with code: {Code}", categoryDto.Code);

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = categoryDto.Name,
            Code = categoryDto.Code,
            Description = categoryDto.Description,
            IsActive = categoryDto.IsActive,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };

        _categories.Add(category);
        _logger.LogInformation("Category created successfully with ID: {CategoryId}", category.Id);

        return Task.FromResult(category);
    }

    public Task<Category?> UpdateCategoryAsync(Guid id, CategoryRequestDto categoryDto, string modifiedBy)
    {
        _logger.LogInformation("Updating category with ID: {CategoryId}", id);

        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
        {
            _logger.LogWarning("Category with ID {CategoryId} not found", id);
            return Task.FromResult<Category?>(null);
        }

        category.Name = categoryDto.Name;
        category.Code = categoryDto.Code;
        category.Description = categoryDto.Description;
        category.IsActive = categoryDto.IsActive;
        category.ModifiedAt = DateTime.UtcNow;

        _logger.LogInformation("Category updated successfully with ID: {CategoryId}", id);
        return Task.FromResult<Category?>(category);
    }

    public Task<bool> DeleteCategoryAsync(Guid id)
    {
        _logger.LogInformation("Deleting category with ID: {CategoryId}", id);

        var category = _categories.FirstOrDefault(c => c.Id == id);
        if (category == null)
        {
            _logger.LogWarning("Category with ID {CategoryId} not found", id);
            return Task.FromResult(false);
        }

        _categories.Remove(category);
        // Also remove associated subcategories
        _subCategories.RemoveAll(sc => sc.CategoryId == id);

        _logger.LogInformation("Category deleted successfully with ID: {CategoryId}", id);
        return Task.FromResult(true);
    }

    public Task<IEnumerable<SubCategory>> GetSubCategoriesByCategoryIdAsync(Guid categoryId, bool includeInactive = false)
    {
        _logger.LogInformation("Retrieving subcategories for category ID: {CategoryId}", categoryId);

        var subCategories = _subCategories
            .Where(sc => sc.CategoryId == categoryId)
            .Where(sc => includeInactive || sc.IsActive)
            .OrderBy(sc => sc.DisplayOrder);

        return Task.FromResult(subCategories.AsEnumerable());
    }

    public Task<SubCategory?> GetSubCategoryByIdAsync(Guid id)
    {
        _logger.LogInformation("Retrieving subcategory with ID: {SubCategoryId}", id);
        var subCategory = _subCategories.FirstOrDefault(sc => sc.Id == id);
        return Task.FromResult(subCategory);
    }

    public Task<SubCategory> CreateSubCategoryAsync(SubCategoryRequestDto subCategoryDto, string createdBy)
    {
        _logger.LogInformation("Creating new subcategory with code: {Code}", subCategoryDto.Code);

        var level = 1;
        if (subCategoryDto.ParentSubCategoryId.HasValue)
        {
            var parent = _subCategories.FirstOrDefault(sc => sc.Id == subCategoryDto.ParentSubCategoryId.Value);
            level = parent != null ? parent.Level + 1 : 1;
        }

        var subCategory = new SubCategory
        {
            Id = Guid.NewGuid(),
            CategoryId = subCategoryDto.CategoryId,
            Name = subCategoryDto.Name,
            Code = subCategoryDto.Code,
            Description = subCategoryDto.Description,
            ParentSubCategoryId = subCategoryDto.ParentSubCategoryId,
            Level = level,
            DisplayOrder = subCategoryDto.DisplayOrder,
            IsActive = subCategoryDto.IsActive,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };

        _subCategories.Add(subCategory);
        _logger.LogInformation("Subcategory created successfully with ID: {SubCategoryId}", subCategory.Id);

        return Task.FromResult(subCategory);
    }

    public Task<SubCategory?> UpdateSubCategoryAsync(Guid id, SubCategoryRequestDto subCategoryDto, string modifiedBy)
    {
        _logger.LogInformation("Updating subcategory with ID: {SubCategoryId}", id);

        var subCategory = _subCategories.FirstOrDefault(sc => sc.Id == id);
        if (subCategory == null)
        {
            _logger.LogWarning("Subcategory with ID {SubCategoryId} not found", id);
            return Task.FromResult<SubCategory?>(null);
        }

        subCategory.Name = subCategoryDto.Name;
        subCategory.Code = subCategoryDto.Code;
        subCategory.Description = subCategoryDto.Description;
        subCategory.DisplayOrder = subCategoryDto.DisplayOrder;
        subCategory.IsActive = subCategoryDto.IsActive;
        subCategory.ModifiedAt = DateTime.UtcNow;

        _logger.LogInformation("Subcategory updated successfully with ID: {SubCategoryId}", id);
        return Task.FromResult<SubCategory?>(subCategory);
    }

    public Task<bool> DeleteSubCategoryAsync(Guid id)
    {
        _logger.LogInformation("Deleting subcategory with ID: {SubCategoryId}", id);

        var subCategory = _subCategories.FirstOrDefault(sc => sc.Id == id);
        if (subCategory == null)
        {
            _logger.LogWarning("Subcategory with ID {SubCategoryId} not found", id);
            return Task.FromResult(false);
        }

        _subCategories.Remove(subCategory);
        // Also remove nested subcategories
        _subCategories.RemoveAll(sc => sc.ParentSubCategoryId == id);

        _logger.LogInformation("Subcategory deleted successfully with ID: {SubCategoryId}", id);
        return Task.FromResult(true);
    }

    public Task<Category?> GetCategoryWithAllSubCategoriesAsync(Guid categoryId)
    {
        _logger.LogInformation("Retrieving category with all subcategories for ID: {CategoryId}", categoryId);

        var category = _categories.FirstOrDefault(c => c.Id == categoryId);
        if (category == null)
        {
            return Task.FromResult<Category?>(null);
        }

        // Get all subcategories for this category
        var allSubCategories = _subCategories.Where(sc => sc.CategoryId == categoryId).ToList();

        // Build hierarchical structure
        category.SubCategories = BuildSubCategoryHierarchy(allSubCategories, null);

        return Task.FromResult<Category?>(category);
    }

    public Task<IEnumerable<SubCategory>> GetNestedSubCategoriesAsync(Guid parentSubCategoryId)
    {
        _logger.LogInformation("Retrieving nested subcategories for parent ID: {ParentSubCategoryId}", parentSubCategoryId);

        var subCategories = _subCategories
            .Where(sc => sc.ParentSubCategoryId == parentSubCategoryId)
            .OrderBy(sc => sc.DisplayOrder);

        return Task.FromResult(subCategories.AsEnumerable());
    }

    private List<SubCategory> BuildSubCategoryHierarchy(List<SubCategory> allSubCategories, Guid? parentId)
    {
        var result = new List<SubCategory>();

        var children = allSubCategories
            .Where(sc => sc.ParentSubCategoryId == parentId)
            .OrderBy(sc => sc.DisplayOrder)
            .ToList();

        foreach (var child in children)
        {
            child.NestedSubCategories = BuildSubCategoryHierarchy(allSubCategories, child.Id);
            result.Add(child);
        }

        return result;
    }
}
