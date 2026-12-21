using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Models;
using MiniShop.Services;

namespace MiniShop.Controllers;

public class CartController : Controller
{
    private readonly CartService _cartService;
    private readonly AppDbContext _db;

    public CartController(CartService cartService, AppDbContext db)
    {
        _cartService = cartService;
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Add(int productId)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Json(new { success = false, requiresLogin = true });
        }

        var product = await _db.Products.FindAsync(productId);
        if (product == null) return Json(new { success = false, message = "Товар не найден" });

      
        var added = await _cartService.AddAsync(product.Id, product.Name, product.FinalPrice);

        if (!added)
        {
            return Json(new { success = false, message = "Товара нет в наличии или превышен лимит" });
        }

        var totalQuantity = await _cartService.GetTotalQuantityAsync();
        return Json(new { success = true, totalQuantity });
    }

    [HttpPost]
    [ValidateAntiForgeryToken] 
    public async Task<IActionResult> Remove(int cartItemId)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Json(new { success = false, requiresLogin = true });
        }

        await _cartService.RemoveAsync(cartItemId);

        //Возвращаем JSON, чтобы JavaScript мог обновить страницу без перезагрузки
        var totalQuantity = await _cartService.GetTotalQuantityAsync();
        return Json(new { success = true, totalQuantity });
    }
}