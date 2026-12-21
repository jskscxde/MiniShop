using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniShop.Models;
using MiniShop.Services;
using System.ComponentModel.DataAnnotations;

namespace MiniShop.Controllers;

[Authorize]
public class OrdersController : Controller
{
    private readonly CartService _cartService;
    private readonly AppDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly NotificationService _notificationService;

    public OrdersController(CartService cartService, AppDbContext db, UserManager<ApplicationUser> userManager, NotificationService notificationService)
    {
        _cartService = cartService;
        _db = db;
        _userManager = userManager;
        _notificationService = notificationService;
    }

    public async Task<IActionResult> Index()
    {
        var cart = await _cartService.GetCartAsync();
        return View(cart);
    }

    public async Task<IActionResult> MyOrders()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var myOrders = await _db.Orders
            .Include(o => o.Items)
            .Where(o => o.UserId == user.Id)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(myOrders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = await _cartService.GetCartAsync();
        if (!cart.Any()) return RedirectToAction("Index", "Products");

        if (!ModelState.IsValid)
        {
            return View("Index", cart);
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        //Проверяем наличие товаров на складе перед созданием заказа
        foreach (var item in cart)
        {
            var product = await _db.Products.FindAsync(item.ProductId);
            if (product == null || product.StockQuantity < item.Quantity)
            {
                // Если товара не хватает, добавляем ошибку и возвращаем в корзину
                ModelState.AddModelError(string.Empty, $"Товара «{item.ProductName}» недостаточно на складе. Доступно: {product?.StockQuantity ?? 0} шт.");
                return View("Index", cart);
            }
        }

        var order = new Order
        {
            UserId = user.Id,
            TotalAmount = cart.Sum(c => c.Price * c.Quantity),
            CustomerName = model.CustomerName,
            PhoneNumber = model.PhoneNumber,
            DeliveryAddress = model.DeliveryAddress,
            Comment = model.Comment ?? string.Empty,
            Items = cart.Select(c => new OrderItem
            {
                ProductId = c.ProductId,
                ProductName = c.ProductName,
                Price = c.Price,
                Quantity = c.Quantity
            }).ToList()
        };

        // Списываем товары со склада 
        foreach (var item in order.Items)
        {
            var product = await _db.Products.FindAsync(item.ProductId);
            if (product != null)
            {
                product.StockQuantity -= item.Quantity;
            }
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        await _notificationService.CreateForStaffAsync(
            $"Новый заказ №{order.Id} от {model.CustomerName} на сумму {order.TotalAmount.ToString("C0")}",
            Url.Action("Index", "Admin")
        );

        await _cartService.ClearCartAsync();

        return RedirectToAction("Success");
    }

    public IActionResult Success() => View();
}

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Укажите ваше ФИО")]
    [Display(Name = "ФИО")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите номер телефона")]
    [Phone(ErrorMessage = "Неверный формат телефона")]
    [Display(Name = "Номер телефона")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите адрес доставки")]
    [Display(Name = "Адрес доставки")]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Display(Name = "Комментарий к заказу")]
    public string? Comment { get; set; }
}