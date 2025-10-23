using System.ComponentModel.DataAnnotations;

namespace EnterpriseCodex.Api.Models.DTOs;

/// <summary>
/// Data transfer object for creating/updating a subcategory
/// </summary>
public class SubCategoryRequestDto
{
    /// <summary>
    /// Parent category identifier
    /// </summary>
    [Required]
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Name of the subcategory
    /// </summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the subcategory
    /// </summary>
    [StringLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Code or identifier for the subcategory
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Parent subcategory identifier (for nested subcategories)
    /// </summary>
    public Guid? ParentSubCategoryId { get; set; }

    /// <summary>
    /// Display order
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Indicates if the subcategory is active
    /// </summary>
    public bool IsActive { get; set; } = true;
}
