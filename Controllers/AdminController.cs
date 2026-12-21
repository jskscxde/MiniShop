using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniShop.Models;
using MiniShop.Services;

namespace MiniShop.Controllers;

[Authorize(Roles = "Модератор,Администратор")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly NotificationService _notificationService;

    public AdminController(
        AppDbContext db,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        NotificationService notificationService)
    {
        _db = db;
        _userManager = userManager;
        _roleManager = roleManager;
        _notificationService = notificationService; 
    }

    //Управление заказами
    public async Task<IActionResult> Index()
    {
        var orders = await _db.Orders.Include(o => o.User).Include(o => o.Items).OrderByDescending(o => o.CreatedAt).ToListAsync();
        return View(orders);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order != null)
        {
            _db.Orders.Remove(order);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(int id, string status)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order != null && order.Status != status) // Проверка если статус действительно изменился
        {
            order.Status = status;
            await _db.SaveChangesAsync();

            //Отправляем уведомление покупателю
            await _notificationService.CreateForUserAsync(
                order.UserId,
                $"Статус вашего заказа №{order.Id} изменен на: {status}",
                Url.Action("MyOrders", "Orders") // Ссылка на страницу Мои заказы
            );
        }
        return RedirectToAction(nameof(Index));
    }

    //Управление пользователями и ролями для админа
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.ToListAsync();
        var userRoles = new Dictionary<string, IList<string>>();
        foreach (var user in users)
        {
            userRoles[user.Id] = await _userManager.GetRolesAsync(user);
        }
        ViewBag.UserRoles = userRoles;
        ViewBag.AllRoles = await _roleManager.Roles.ToListAsync();
        return View(users);
    }

    [Authorize(Roles = "Администратор")]
    [HttpPost]
    public async Task<IActionResult> AddRole(string roleName)
    {
        if (!string.IsNullOrWhiteSpace(roleName) && !await _roleManager.RoleExistsAsync(roleName))
        {
            await _roleManager.CreateAsync(new IdentityRole(roleName));
        }
        return RedirectToAction(nameof(Users));
    }

    [Authorize(Roles = "Администратор")]
    [HttpPost]
    public async Task<IActionResult> DeleteRole(string roleName)
    {
        var role = await _roleManager.FindByNameAsync(roleName);
        if (role != null && role.Name != "Администратор") // Защита от удаления главной роли
        {
            await _roleManager.DeleteAsync(role);
        }
        return RedirectToAction(nameof(Users));
    }

    [Authorize(Roles = "Администратор")]
    [HttpPost]
    public async Task<IActionResult> ToggleUserRole(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        if (await _userManager.IsInRoleAsync(user, roleName))
            await _userManager.RemoveFromRoleAsync(user, roleName);
        else
            await _userManager.AddToRoleAsync(user, roleName);

        return RedirectToAction(nameof(Users));
    }
}