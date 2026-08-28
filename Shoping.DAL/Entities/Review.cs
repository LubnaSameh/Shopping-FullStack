using System.ComponentModel.DataAnnotations;

namespace Shoping.DAL.Entities;

public class Review
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public virtual Product? Product { get; set; }

    public string? UserId { get; set; }
    public virtual ApplicationUser? User { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    [MaxLength(100)]
    public string? ReviewerName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
