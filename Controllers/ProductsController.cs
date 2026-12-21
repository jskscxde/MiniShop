using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniShop.Models;

namespace MiniShop.Controllers;

public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProductsController(AppDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(int? categoryId, string? searchString, string? productType)
    {
        var query = _db.Products.Include(p => p.Category).AsQueryable();

        // Фильтр по категории (работает в SQL)
        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        // Фильтр по типу (работает в SQL)
        if (!string.IsNullOrWhiteSpace(productType))
        {
            query = query.Where(p => p.ProductType == productType);
        }

        // Загружаем товары из базы в память
        var products = await query.ToListAsync();

        // Поиск без учета регистра 
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            var lowerSearch = searchString.ToLower();
            products = products.Where(p =>
                p.Name.ToLower().Contains(lowerSearch) ||
                p.Description.ToLower().Contains(lowerSearch)
            ).ToList();
        }

        ViewBag.Categories = await _db.Categories.ToListAsync();
        ViewBag.CurrentCategory = categoryId;
        ViewBag.CurrentSearch = searchString;
        ViewBag.CurrentProductType = productType;

        // Список типов для фильтра
        ViewBag.ProductTypes = await _db.Products
            .Where(p => p.ProductType != null && p.ProductType != "")
            .Select(p => p.ProductType)
            .Distinct()
            .ToListAsync();

        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewBag.FavoriteIds = await _db.FavoriteItems
                    .Where(f => f.UserId == user.Id)
                    .Select(f => f.ProductId)
                    .ToListAsync();
            }
        }

        return View(products);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null)
            return NotFound();

        ViewBag.Reviews = await _db.Reviews
            .Include(r => r.User)
            .Where(r => r.ProductId == id)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                ViewBag.FavoriteIds = await _db.FavoriteItems
                    .Where(f => f.UserId == user.Id)
                    .Select(f => f.ProductId)
                    .ToListAsync();
            }
        }

        return View(product);
    }
}