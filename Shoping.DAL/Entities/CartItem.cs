using System.ComponentModel.DataAnnotations;

namespace Shoping.DAL.Entities;

public class CartItem
{
    public int Id { get; set; }

    public string? UserId { get; set; }
    public virtual ApplicationUser? User { get; set; }

    [MaxLength(100)]
    public string? SessionId { get; set; }

    public int ProductId { get; set; }
    public virtual Product? Product { get; set; }

    public int Quantity { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
