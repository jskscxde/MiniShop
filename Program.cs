using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniShop.Models;
using MiniShop.Services;

var builder = WebApplication.CreateBuilder(args);

//База данных SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=shop.db"));

//Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

//Заглушка для отправки email (выводит в консоль)
builder.Services.AddTransient<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, EmailSender>();

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<NotificationService>();

var app = builder.Build();

//Создание БД и сидирование ролей при запуске
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Products.Any())
    {
        var slimesCategory = new Category { Name = "Слаймы" };
        var squishiesCategory = new Category { Name = "Сквиши" };

        db.Categories.AddRange(slimesCategory, squishiesCategory);
        await db.SaveChangesAsync();

        db.Products.AddRange(
            new Product { Name = "Слайм Единорог", Description = "Блестит жесть", Price = 750m, ImageUrl = "https://ir.ozone.ru/s3/multimedia-r/c1000/6129922875.jpg", CategoryId = slimesCategory.Id, StockQuantity = 10, ProductType = "Воздушный" },
            new Product { Name = "Слайм Баттер", Description = "Мягкость", Price = 450m, ImageUrl = "https://i.siteapi.org/-oT-e9BFppPEzE7o0rIW_v-wx8I=/773142e883cc42b.s2.siteapi.org/img/4ctb8ugghrk04wok8c04o04g4k0owg", CategoryId = slimesCategory.Id, StockQuantity = 2, ProductType = "Воздушный" },
            new Product { Name = "Слайм Слизь", Description = "На любителя", Price = 800m, ImageUrl = "https://basket-01.wbbasket.ru/vol138/part13849/13849743/images/big/1.webp", CategoryId = slimesCategory.Id, StockQuantity = 10, ProductType = "Хрустящий" },
            new Product { Name = "Слайм кранчи", Description = "Хрумки", Price = 500m, ImageUrl = "https://slimeco.ru/wp-content/uploads/2023/01/3157314ee73095518d1e844c01a88ab2-e1684677915796.jpg", CategoryId = slimesCategory.Id, StockQuantity = 10, ProductType = "Хрустящий" }
        );
        await db.SaveChangesAsync();
    }

    //Сидирование сквишей (если их нет)
    if (!db.Products.Any(p => p.CategoryId == 2))
    {
        db.Products.AddRange(
            new Product { Name = "Сквиш Масло", Description = "Слайм баттер", Price = 200m, ImageUrl = "https://avatars.mds.yandex.net/i?id=4c6f1b1e1b1e1b1e1b1e1b1e1b1e1b1e-5234567-images-thumbs&n=13", CategoryId = 2, StockQuantity = 10, ProductType = "Без наполнителя" },
            new Product { Name = "Сквиш Ушастый", Description = "Случайно выпадет один из шести цветов", Price = 127m, ImageUrl = "https://i.pinimg.com/736x/43/03/f7/4303f7a8034dec9b2c54d601918741dd.jpg", CategoryId = 2, StockQuantity = 10, ProductType = "С наполнителем" },
            new Product { Name = "Сквиш Пельмеш Золото", Description = "Есть не надо", Price = 4500m, ImageUrl = "https://i.pinimg.com/736x/43/03/f7/4303f7a8034dec9b2c54d601918741dd.jpg", CategoryId = 2, StockQuantity = 10, ProductType = "С наполнителем" }
        );
        await db.SaveChangesAsync();
    }

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    string[] roles = { "Администратор", "Модератор", "Пользователь" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }

    //админ по умолчанию
    var adminEmail = "admin@shop.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser { UserName = adminEmail, Email = adminEmail, FullName = "Главный Админ" };
        var createResult = await userManager.CreateAsync(adminUser, "123456");

        //проверка удалось ли создать пользователя
        if (createResult.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Администратор");
        }
        else
        {
            
            Console.WriteLine("[ОШИБКА СОЗДАНИЯ АДМИНА]:");
            foreach (var error in createResult.Errors)
            {
                Console.WriteLine($"- {error.Code}: {error.Description}");
            }
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();