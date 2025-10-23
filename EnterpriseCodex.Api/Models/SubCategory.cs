namespace EnterpriseCodex.Api.Models;

/// <summary>
/// Represents a subcategory in the Enterprise CODEX system
/// </summary>
public class SubCategory
{
    /// <summary>
    /// Unique identifier for the subcategory
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Parent category identifier
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Name of the subcategory
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the subcategory
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Code or identifier for the subcategory
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Parent category reference
    /// </summary>
    public Guid? ParentSubCategoryId { get; set; }

    /// <summary>
    /// Level/depth of the subcategory (for nested subcategories)
    /// </summary>
    public int Level { get; set; } = 1;

    /// <summary>
    /// Nested subcategories (supports n-level hierarchy)
    /// </summary>
    public List<SubCategory> NestedSubCategories { get; set; } = new();

    /// <summary>
    /// Indicates if the subcategory is active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Created timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Last modified timestamp
    /// </summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>
    /// Created by user
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;
}
