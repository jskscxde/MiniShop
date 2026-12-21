namespace MiniShop.Models;

public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty; //Кому
    public ApplicationUser User { get; set; } = null!;

    public string Message { get; set; } = string.Empty;
    public string? Link { get; set; } //Куда перейти

    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}