using EnterpriseCodex.Api.Models;
using EnterpriseCodex.Api.Models.DTOs;

namespace EnterpriseCodex.Api.Services;

/// <summary>
/// Service interface for Enterprise CODEX operations
/// </summary>
public interface ICodexService
{
    // Category operations
    Task<IEnumerable<Category>> GetAllCategoriesAsync(bool includeInactive = false);
    Task<Category?> GetCategoryByIdAsync(Guid id);
    Task<Category?> GetCategoryByCodeAsync(string code);
    Task<Category> CreateCategoryAsync(CategoryRequestDto categoryDto, string createdBy);
    Task<Category?> UpdateCategoryAsync(Guid id, CategoryRequestDto categoryDto, string modifiedBy);
    Task<bool> DeleteCategoryAsync(Guid id);

    // Subcategory operations
    Task<IEnumerable<SubCategory>> GetSubCategoriesByCategoryIdAsync(Guid categoryId, bool includeInactive = false);
    Task<SubCategory?> GetSubCategoryByIdAsync(Guid id);
    Task<SubCategory> CreateSubCategoryAsync(SubCategoryRequestDto subCategoryDto, string createdBy);
    Task<SubCategory?> UpdateSubCategoryAsync(Guid id, SubCategoryRequestDto subCategoryDto, string modifiedBy);
    Task<bool> DeleteSubCategoryAsync(Guid id);

    // Query operations
    Task<Category?> GetCategoryWithAllSubCategoriesAsync(Guid categoryId);
    Task<IEnumerable<SubCategory>> GetNestedSubCategoriesAsync(Guid parentSubCategoryId);
}
