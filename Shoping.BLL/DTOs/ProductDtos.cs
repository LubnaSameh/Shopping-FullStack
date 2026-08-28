using System.ComponentModel.DataAnnotations;

namespace Shoping.BLL.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public decimal EffectivePrice { get; set; }
    public int StockQuantity { get; set; }
    public string? SKU { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsTrending { get; set; }
    public bool IsAvailable { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ReviewDto> Reviews { get; set; } = new();
}

public class ProductCreateEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name is required"), MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    [Required(ErrorMessage = "Price is required"), Range(0.01, 1000000, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }

    [Range(0, 1000000, ErrorMessage = "Discount price is invalid")]
    public decimal? DiscountPrice { get; set; }

    [Required(ErrorMessage = "Stock quantity is required"), Range(0, 100000, ErrorMessage = "Stock quantity cannot be negative")]
    public int StockQuantity { get; set; }

    [MaxLength(50)]
    public string? SKU { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsTrending { get; set; }

    [Required(ErrorMessage = "Please select a category")]
    public int CategoryId { get; set; }
}

public class ProductFilterDto
{
    public string? SearchTerm { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? SortBy { get; set; } // price_asc, price_desc, rating, newest
    public bool? InStockOnly { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class PagedResult<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalItems { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
