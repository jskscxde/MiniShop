using System.ComponentModel.DataAnnotations;

namespace MiniShop.Models;

public class Review
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [Required(ErrorMessage = "Напишите текст отзыва")]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? ModeratorReply { get; set; }
    public DateTime? ReplyCreatedAt { get; set; }
}