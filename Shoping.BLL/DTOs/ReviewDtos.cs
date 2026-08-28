using System.ComponentModel.DataAnnotations;

namespace Shoping.BLL.DTOs;

public class ReviewDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string? UserId { get; set; }
    public string? ReviewerName { get; set; }

    [Required(ErrorMessage = "Rating is required"), Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Review comment is required"), MaxLength(1000)]
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
