using MiniShop.Models;
using Microsoft.AspNetCore.Identity;

namespace MiniShop.Services;

public class NotificationService
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public NotificationService(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    //Создать уведомление для конкретного пользователя
    public async Task CreateForUserAsync(string userId, string message, string? link = null)
    {
        _db.Notifications.Add(new Notification
        {
            UserId = userId,
            Message = message,
            Link = link
        });
        await _db.SaveChangesAsync();
    }

    //Создать уведомление для всех админов и модераторов
    public async Task CreateForStaffAsync(string message, string? link = null)
    {
        var staff = await _userManager.GetUsersInRoleAsync("Администратор");
        staff = staff.Concat(await _userManager.GetUsersInRoleAsync("Модератор")).ToList();

        foreach (var user in staff)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = user.Id,
                Message = message,
                Link = link
            });
        }
        await _db.SaveChangesAsync();
    }
}