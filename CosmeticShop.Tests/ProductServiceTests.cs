using CosmeticShop.Models;
using CosmeticShop.Services;

namespace CosmeticShop.Tests;

public class ProductServiceTests
{
    private static Product ValidProduct() => new()
    {
        Name = "Крем для лица",
        Category = "Уход",
        Brand = "Nivea",
        Article = "N-100",
        Description = "Дневной крем",
        Price = 450m,
        StockQuantity = 10,
        ExpiryDate = new DateTime(2027, 12, 31),
        Unit = "шт"
    };

    [Fact]
    public void Create_ValidProduct_Persists()
    {
        using var db = new TestDb();
        var service = new ProductService(db.Context);

        service.Create(ValidProduct());

        var saved = service.GetProducts(new ProductFilter()).Single();
        Assert.Equal("Крем для лица", saved.Name);
        Assert.Equal(450m, saved.Price);
        Assert.Equal(10, saved.StockQuantity);
    }

    [Fact]
    public void Create_EmptyName_Throws()
    {
        using var db = new TestDb();
        var service = new ProductService(db.Context);
        var product = ValidProduct();
        product.Name = "  ";

        Assert.Throws<ArgumentException>(() => service.Create(product));
    }

    [Fact]
    public void Update_ChangesProductFields()
    {
        using var db = new TestDb();
        var service = new ProductService(db.Context);
        var product = ValidProduct();
        service.Create(product);
        var saved = service.GetProducts(new ProductFilter()).Single();

        saved.Price = 399m;
        saved.StockQuantity = 7;
        service.Update(saved);

        var updated = service.GetProduct(saved.Id)!;
        Assert.Equal(399m, updated.Price);
        Assert.Equal(7, updated.StockQuantity);
    }

    [Fact]
    public void Delete_RemovesProduct()
    {
        using var db = new TestDb();
        var service = new ProductService(db.Context);
        var product = ValidProduct();
        service.Create(product);
        var saved = service.GetProducts(new ProductFilter()).Single();

        service.Delete(saved.Id);

        Assert.Empty(service.GetProducts(new ProductFilter()));
    }

    [Fact]
    public void GetProducts_FiltersBySearchCategoryBrandAndStock()
    {
        using var db = new TestDb();
        var service = new ProductService(db.Context);
        service.Create(ValidProduct());
        service.Create(new Product
        {
            Name = "Тушь для ресниц",
            Category = "Макияж",
            Brand = "Vivienne",
            Price = 390m,
            StockQuantity = 0,
            Unit = "шт"
        });

        var result = service.GetProducts(new ProductFilter(
            Search: "крем",
            Category: "Уход",
            Brand: "Nivea",
            InStockOnly: true));

        var product = Assert.Single(result);
        Assert.Equal("Крем для лица", product.Name);
    }
}
