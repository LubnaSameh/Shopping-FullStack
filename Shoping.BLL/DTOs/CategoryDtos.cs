using System.ComponentModel.DataAnnotations;

namespace Shoping.BLL.DTOs;

public class CategoryDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required"), MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(50)]
    public string? IconClass { get; set; }

    public bool IsFeatured { get; set; }
    public int ProductsCount { get; set; }
}
