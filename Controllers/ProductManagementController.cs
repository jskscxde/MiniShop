using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MiniShop.Models;

namespace MiniShop.Controllers;

[Authorize(Roles = "Модератор,Администратор")]
public class ProductManagementController : Controller
{
    private readonly AppDbContext _db;

    public ProductManagementController(AppDbContext db)
    {
        _db = db;
    }

    // Вспомогательный метод для заполнения списка типов
    private void PopulateTypesViewBag(string? selectedType = null)
    {
        var types = new List<string> { "Хрустящий", "Воздушный", "С наполнителем", "Без наполнителя" };
        ViewBag.Types = new SelectList(types, selectedType);
    }

    // Список товаров для управления
    public IActionResult Index()
    {
        var products = _db.Products.ToList();
        return View(products);
    }

    // GET: Создание
    public IActionResult Create()
    {
        ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name");
        PopulateTypesViewBag();
        return View();
    }

    // POST: Создание
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name", product.CategoryId);
            PopulateTypesViewBag(product.ProductType);
            return View(product);
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Редактирование
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name", product.CategoryId);
        PopulateTypesViewBag(product.ProductType);
        return View(product);
    }

    // POST: Редактирование
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Product product)
    {
        if (id != product.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = new SelectList(_db.Categories, "Id", "Name", product.CategoryId);
            PopulateTypesViewBag(product.ProductType);
            return View(product);
        }

        _db.Update(product);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Удаление
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return NotFound();

        return View(product);
    }

    // POST: Удаление
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product != null)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}