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

    [Fact]
    public void GetSales_FiltersByDateAndOrdersNewestFirst()
    {
        using var db = new TestDb();
        var productService = new ProductService(db.Context);
        var saleService = new SaleService(db.Context);
        productService.Create(Product(stock: 20));
        var saved = productService.GetProducts(new ProductFilter()).Single();

        var oldSale = saleService.CreateSale(new DateTime(2026, 12, 1), new[] { new SaleLineInput(saved.Id, 1) });
        var middleSale = saleService.CreateSale(new DateTime(2026, 12, 5), new[] { new SaleLineInput(saved.Id, 2) });
        var newSale = saleService.CreateSale(new DateTime(2026, 12, 9), new[] { new SaleLineInput(saved.Id, 3) });

        var sales = saleService.GetSales(new DateTime(2026, 12, 4), new DateTime(2026, 12, 9));

        Assert.Equal(new[] { newSale.Id, middleSale.Id }, sales.Select(s => s.Id));
        Assert.DoesNotContain(sales, s => s.Id == oldSale.Id);
    }

    [Fact]
    public void GetSaleDetails_ReturnsSaleWithItems()
    {
        using var db = new TestDb();
        var productService = new ProductService(db.Context);
        var saleService = new SaleService(db.Context);
        productService.Create(Product(stock: 10));
        var saved = productService.GetProducts(new ProductFilter()).Single();
        var sale = saleService.CreateSale(new DateTime(2026, 12, 9), new[] { new SaleLineInput(saved.Id, 2) }, "Тестовая продажа");

        var details = saleService.GetSaleDetails(sale.Id);

        Assert.NotNull(details);
        Assert.Equal("Тестовая продажа", details!.Comment);
        Assert.Single(details.Items);
        Assert.Equal(saved.Name, details.Items.First().ProductName);
    }

    [Fact]
    public void GetSaleDetails_MissingSale_ReturnsNull()
    {
        using var db = new TestDb();
        var saleService = new SaleService(db.Context);

        Assert.Null(saleService.GetSaleDetails(999));
    }

}
