using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shoping.DAL.Entities;

public class Product
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ShortDescription { get; set; }

    public string? Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? DiscountPrice { get; set; }

    public int StockQuantity { get; set; } = 0;

    [MaxLength(50)]
    public string? SKU { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public string? AdditionalImagesJson { get; set; }

    public bool IsFeatured { get; set; } = false;
    public bool IsTrending { get; set; } = false;
    public bool IsAvailable => StockQuantity > 0;

    public int CategoryId { get; set; }
    public virtual Category? Category { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    [NotMapped]
    public decimal EffectivePrice => DiscountPrice.HasValue && DiscountPrice.Value > 0 && DiscountPrice.Value < Price ? DiscountPrice.Value : Price;

    [NotMapped]
    public double AverageRating => Reviews.Count > 0 ? Reviews.Average(r => r.Rating) : 5.0;
}
