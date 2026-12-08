using System.IO;
using CosmeticShop.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CosmeticShop.Data;

public static class DatabaseInitializer
{
    public static string GetDefaultConnectionString()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CosmeticShop");
        Directory.CreateDirectory(folder);
        return $"Data Source={Path.Combine(folder, "cosmeticshop.db")}";
    }

    public static ShopDbContext CreateContext(string? connectionString = null)
    {
        var options = new DbContextOptionsBuilder<ShopDbContext>()
            .UseSqlite(connectionString ?? GetDefaultConnectionString())
            .Options;
        return new ShopDbContext(options);
    }

    public static void Initialize(ShopDbContext db)
    {
        db.Database.EnsureCreated();
        if (!db.Products.Any())
        {
            Seed(db);
        }
    }

    private static void Seed(ShopDbContext db)
    {
        var today = DateTime.Today;
        db.Products.AddRange(
            new Product { Name = "Крем для лица Nivea Soft", Category = "Уход за лицом", Brand = "Nivea", Article = "N-100", Description = "Увлажняющий дневной крем", Price = 450m, StockQuantity = 18, ExpiryDate = today.AddMonths(14), Unit = "шт" },
            new Product { Name = "Тушь Vivienne Volume", Category = "Макияж", Brand = "Vivienne", Article = "V-200", Description = "Тушь с эффектом объёма", Price = 390m, StockQuantity = 3, ExpiryDate = today.AddMonths(4), Unit = "шт" },
            new Product { Name = "Шампунь Elseve Repair", Category = "Волосы", Brand = "Elseve", Article = "E-300", Description = "Восстанавливающий шампунь", Price = 520m, StockQuantity = 12, ExpiryDate = today.AddMonths(18), Unit = "шт" },
            new Product { Name = "Сыворотка The Ordinary Niacinamide", Category = "Уход за лицом", Brand = "The Ordinary", Article = "TO-10", Description = "Сыворотка с ниацинамидом", Price = 890m, StockQuantity = 7, ExpiryDate = today.AddMonths(9), Unit = "шт" },
            new Product { Name = "Помада Relouis Colour", Category = "Макияж", Brand = "Relouis", Article = "R-400", Description = "Матовая помада", Price = 760m, StockQuantity = 0, ExpiryDate = today.AddMonths(11), Unit = "шт" },
            new Product { Name = "Маска для волос Kérastase", Category = "Волосы", Brand = "Kérastase", Article = "K-500", Description = "Питательная маска", Price = 1450m, StockQuantity = 5, ExpiryDate = today.AddDays(25), Unit = "шт" },
            new Product { Name = "Мицеллярная вода Garnier", Category = "Очищение", Brand = "Garnier", Article = "G-600", Description = "Мицеллярная вода 400 мл", Price = 310m, StockQuantity = 24, ExpiryDate = today.AddMonths(20), Unit = "шт" },
            new Product { Name = "Крем для рук Neutrogena", Category = "Уход за телом", Brand = "Neutrogena", Article = "NG-700", Description = "Питательный крем", Price = 540m, StockQuantity = 9, ExpiryDate = today.AddMonths(6), Unit = "шт" }
        );
        db.SaveChanges();
    }
}
