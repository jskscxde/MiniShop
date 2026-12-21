using System.ComponentModel.DataAnnotations;

namespace MiniShop.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название товара")]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Цена должна быть больше нуля")]
    [Display(Name = "Базовая цена")]
    public decimal Price { get; set; }

    [Display(Name = "Ссылка на картинку")]
    public string ImageUrl { get; set; } = string.Empty;


    [Display(Name = "Категория")]
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    [Display(Name = "Тип товара")]
    public string? ProductType { get; set; } 


    [Display(Name = "Количество на складе")]
    [Range(0, int.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
    public int StockQuantity { get; set; } = 10; 

    //цена со скидкой
    public decimal FinalPrice => StockQuantity < 3 ? Price * 0.7m : Price;

    //Есть ли скидка 
    public bool HasDiscount => StockQuantity < 3;

    // проверка наличия на складе
    public bool IsAvailable => StockQuantity > 0;
}