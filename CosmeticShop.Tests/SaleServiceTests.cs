using CosmeticShop.Models;
using CosmeticShop.Services;

namespace CosmeticShop.Tests;

public class SaleServiceTests
{
    private static Product Product(int stock = 10, decimal price = 100m) => new()
    {
        Name = "Товар",
        Category = "Категория",
        Brand = "Бренд",
        Price = price,
        StockQuantity = stock,
        Unit = "шт"
    };

    [Fact]
    public void CreateSale_ReducesStockAndSavesItems()
    {
        using var db = new TestDb();
        var productService = new ProductService(db.Context);
        var saleService = new SaleService(db.Context);
        var product = Product(stock: 10, price: 100m);
        productService.Create(product);
        var saved = productService.GetProducts(new ProductFilter()).Single();

        var sale = saleService.CreateSale(new DateTime(2026, 12, 9), new[]
        {
            new SaleLineInput(saved.Id, 3)
        });

        Assert.Equal(300m, sale.TotalAmount);
        Assert.Single(sale.Items);
        Assert.Equal(7, productService.GetProduct(saved.Id)!.StockQuantity);
    }

    [Fact]
    public void CreateSale_InsufficientStock_ThrowsAndDoesNotSave()
    {
        using var db = new TestDb();
        var productService = new ProductService(db.Context);
        var saleService = new SaleService(db.Context);
        productService.Create(Product(stock: 2));
        var saved = productService.GetProducts(new ProductFilter()).Single();

        Assert.Throws<InvalidOperationException>(() => saleService.CreateSale(
            new DateTime(2026, 12, 9),
            new[] { new SaleLineInput(saved.Id, 5) }));

        Assert.Equal(2, productService.GetProduct(saved.Id)!.StockQuantity);
        Assert.Empty(db.Context.Sales);
    }

    [Fact]
    public void CreateSale_InvalidQuantity_Throws()
    {
        using var db = new TestDb();
        var productService = new ProductService(db.Context);
        var saleService = new SaleService(db.Context);
        productService.Create(Product());
        var saved = productService.GetProducts(new ProductFilter()).Single();

        Assert.Throws<ArgumentException>(() => saleService.CreateSale(
            new DateTime(2026, 12, 9),
            new[] { new SaleLineInput(saved.Id, 0) }));
    }
}
