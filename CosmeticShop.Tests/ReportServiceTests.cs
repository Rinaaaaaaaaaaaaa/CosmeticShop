using CosmeticShop.Models;
using CosmeticShop.Services;

namespace CosmeticShop.Tests;

public class ReportServiceTests
{
    [Fact]
    public void GetLowStock_ReturnsOnlyProductsBelowThreshold()
    {
        using var db = new TestDb();
        var productService = new ProductService(db.Context);
        var reportService = new ReportService(db.Context);
        productService.Create(new Product
        {
            Name = "Заканчивается",
            Category = "Уход",
            Brand = "Nivea",
            Price = 100m,
            StockQuantity = 2,
            Unit = "шт"
        });
        productService.Create(new Product
        {
            Name = "Есть в наличии",
            Category = "Макияж",
            Brand = "Vivienne",
            Price = 100m,
            StockQuantity = 20,
            Unit = "шт"
        });

        var result = reportService.GetLowStock(5);

        var product = Assert.Single(result);
        Assert.Equal("Заканчивается", product.Name);
    }

    [Fact]
    public void GetExpiringSoon_ReturnsOnlyProductsWithinDays()
    {
        using var db = new TestDb();
        var productService = new ProductService(db.Context);
        var reportService = new ReportService(db.Context);
        var today = new DateTime(2026, 12, 9);
        productService.Create(new Product
        {
            Name = "Скоро истечёт",
            Category = "Уход",
            Brand = "Nivea",
            Price = 100m,
            StockQuantity = 5,
            ExpiryDate = today.AddDays(10),
            Unit = "шт"
        });
        productService.Create(new Product
        {
            Name = "Долгий срок",
            Category = "Макияж",
            Brand = "Vivienne",
            Price = 100m,
            StockQuantity = 5,
            ExpiryDate = today.AddDays(90),
            Unit = "шт"
        });
        productService.Create(new Product
        {
            Name = "Уже истёк",
            Category = "Уход",
            Brand = "Nivea",
            Price = 100m,
            StockQuantity = 5,
            ExpiryDate = today.AddDays(-1),
            Unit = "шт"
        });

        var result = reportService.GetExpiringSoon(30, today);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, p => p.Name == "Скоро истечёт");
        Assert.Contains(result, p => p.Name == "Уже истёк");
    }
}
