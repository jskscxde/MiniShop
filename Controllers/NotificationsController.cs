using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniShop.Models;

namespace MiniShop.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public NotificationsController(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Получить список уведомлений 
    [HttpGet]
    public async Task<IActionResult> GetMyNotifications()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { count = 0, items = new List<object>() });

        var notifications = await _db.Notifications
            .Where(n => n.UserId == user.Id)
            .OrderByDescending(n => n.CreatedAt)
            .Take(10) // Показываем последние 10
            .Select(n => new
            {
                id = n.Id,
                message = n.Message,
                link = n.Link ?? "#",
                isRead = n.IsRead,
                time = n.CreatedAt.ToLocalTime().ToString("g")
            })
            .ToListAsync();

        var unreadCount = await _db.Notifications.CountAsync(n => n.UserId == user.Id && !n.IsRead);

        return Json(new { count = unreadCount, items = notifications });
    }

    // Отметить все как прочитанные
    [HttpPost]
    public async Task<IActionResult> MarkAllRead()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { success = false });

        var unread = await _db.Notifications.Where(n => n.UserId == user.Id && !n.IsRead).ToListAsync();
        foreach (var n in unread) n.IsRead = true;

        await _db.SaveChangesAsync();
        return Json(new { success = true });
    }
}