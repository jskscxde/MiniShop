using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MiniShop.Models;
using System.Security.Claims;

namespace MiniShop.Services;

public class CartService
{
    private readonly AppDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CartService(AppDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    private string? GetUserId()
    {
        return _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
    }

    public async Task<List<CartItem>> GetCartAsync()
    {
        var userId = GetUserId();
        if (string.IsNullOrEmpty(userId)) return new List<CartItem>();

        return await _db.CartItems.Where(c => c.UserId == userId).ToListAsync();
    }

    //метод  возвращает bool и сам проверяет склад
    public async Task<bool> AddAsync(int productId, string name, decimal price)
    {
        var userId = GetUserId();
        if (string.IsNullOrEmpty(userId)) return false;

        var product = await _db.Products.FindAsync(productId);
        if (product == null || product.StockQuantity <= 0) return false;

        var existingItem = await _db.CartItems.FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        //Проверка не превышает ли количество в корзине остаток на складе
        var currentQuantity = existingItem?.Quantity ?? 0;
        if (currentQuantity >= product.StockQuantity) return false;

        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            _db.CartItems.Add(new CartItem
            {
                UserId = userId,
                ProductId = productId,
                ProductName = name,
                Price = price,
                Quantity = 1
            });
        }
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<int> GetQuantityAsync(int productId)
    {
        var userId = GetUserId();
        if (string.IsNullOrEmpty(userId)) return 0;

        var item = await _db.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);
        return item?.Quantity ?? 0;
    }

    public async Task<int> GetTotalQuantityAsync()
    {
        var userId = GetUserId();
        if (string.IsNullOrEmpty(userId)) return 0;

        return await _db.CartItems
            .Where(c => c.UserId == userId)
            .SumAsync(c => c.Quantity);
    }

    public async Task ClearCartAsync()
    {
        var userId = GetUserId();
        if (string.IsNullOrEmpty(userId)) return;

        var items = await _db.CartItems.Where(c => c.UserId == userId).ToListAsync();
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();
    }

    public async Task RemoveAsync(int cartItemId)
    {
        var userId = GetUserId();
        if (string.IsNullOrEmpty(userId)) return;

        var item = await _db.CartItems.FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);
        if (item != null)
        {
            _db.CartItems.Remove(item);
            await _db.SaveChangesAsync();
        }
    }
}