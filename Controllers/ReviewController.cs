using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniShop.Models;

namespace MiniShop.Controllers;

public class ReviewsController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReviewsController(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Добавление отзыва (только для обычных пользователей)
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int productId, string text)
    {
        if (User.IsInRole("Модератор") || User.IsInRole("Администратор"))
        {
            return Forbid(); // Модераторы не пишут отзывы
        }

        if (string.IsNullOrWhiteSpace(text))
        {
            return RedirectToAction("Details", "Products", new { id = productId });
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var review = new Review
        {
            ProductId = productId,
            UserId = user.Id,
            Text = text.Trim()
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        return RedirectToAction("Details", "Products", new { id = productId });
    }

    // Ответ на отзыв (только модератор и админ)
    [HttpPost]
    [Authorize(Roles = "Модератор,Администратор")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(int reviewId, string replyText, int productId)
    {
        var review = await _db.Reviews.FindAsync(reviewId);
        if (review == null) return NotFound();

        if (!string.IsNullOrWhiteSpace(replyText))
        {
            review.ModeratorReply = replyText.Trim();
            review.ReplyCreatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        return RedirectToAction("Details", "Products", new { id = productId });
    }
}