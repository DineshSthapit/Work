using System.ComponentModel.DataAnnotations;

namespace EnterpriseCodex.Api.Models.DTOs;

/// <summary>
/// Data transfer object for creating/updating a category
/// </summary>
public class CategoryRequestDto
{
    /// <summary>
    /// Name of the category
    /// </summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the category
    /// </summary>
    [StringLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Code or identifier for the category
    /// </summary>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Indicates if the category is active
    /// </summary>
    public bool IsActive { get; set; } = true;
}
