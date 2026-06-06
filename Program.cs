using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(o =>
    o.UseSqlite("Data Source=shop.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();

    if (!db.Products.Any())
    {
        db.Products.Add(new Product { Name = "T-Shirt", Price = 12.99m, ImageUrl = "https://picsum.photos/200?1" });
        db.Products.Add(new Product { Name = "Jeans", Price = 35.00m, ImageUrl = "https://picsum.photos/200?2" });
        db.Products.Add(new Product { Name = "Jacket", Price = 55.50m, ImageUrl = "https://picsum.photos/200?3" });
        db.SaveChanges();
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Shop}/{action=Index}/{id?}");

app.Run();
