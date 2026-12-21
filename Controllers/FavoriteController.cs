using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniShop.Models;

namespace MiniShop.Controllers;

[Authorize] // Только для авторизованных 
public class FavoriteController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public FavoriteController(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    // Проверка является ли текущий пользователь админом или модератором
    private bool IsStaff()
    {
        return User.IsInRole("Администратор") || User.IsInRole("Модератор");
    }

    // Страница Избранное
    public async Task<IActionResult> Index()
    {
        // Запрещаем доступ админам и модераторам
        if (IsStaff()) return Forbid();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var favorites = await _db.FavoriteItems
           .Include(f => f.Product)
           .Where(f => f.UserId == user.Id)
           .ToListAsync();

        var products = favorites.Select(f => f.Product).ToList();

        return View(products);
    }

    // AJAX добавление/удаление
    [HttpPost]
    public async Task<IActionResult> Toggle(int productId)
    {
        // Запрещаем доступ админам и модераторам
        if (IsStaff()) return Forbid();

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new { requiresLogin = true });

        var existing = await _db.FavoriteItems.FirstOrDefaultAsync(f => f.UserId == user.Id && f.ProductId == productId);

        if (existing != null)
        {
            _db.FavoriteItems.Remove(existing);
        }
        else
        {
            _db.FavoriteItems.Add(new FavoriteItem { UserId = user.Id, ProductId = productId });
        }

        await _db.SaveChangesAsync();

        var total = await _db.FavoriteItems.CountAsync(f => f.UserId == user.Id);
        return Json(new { success = true, total = total });
    }

    // Возвращает список ID избранных товаров для текущего пользователя (для AJAX)
    [HttpGet]
    public async Task<IActionResult> GetUserFavorites()
    {
        // Возвращаем пустой список для админов/модераторов
        if (User.Identity?.IsAuthenticated != true) return Json(new List<int>());
        if (IsStaff()) return Json(new List<int>());

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Json(new List<int>());

        var favoriteIds = await _db.FavoriteItems
            .Where(f => f.UserId == user.Id)
            .Select(f => f.ProductId)
            .ToListAsync();

        return Json(favoriteIds);
    }
}