using CosmeticShop.Data;
using CosmeticShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CosmeticShop.Services;

public sealed record ProductFilter(
    string? Search = null,
    string? Category = null,
    string? Brand = null,
    bool? InStockOnly = null);

public class ProductService
{
    private readonly ShopDbContext _db;

    public ProductService(ShopDbContext db) => _db = db;

    public IReadOnlyList<Product> GetProducts(ProductFilter? filter = null)
    {
        var query = _db.Products.AsNoTracking().AsQueryable();
        string? searchTerm = null;

        if (filter is not null)
        {
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                searchTerm = filter.Search.Trim();
            }

            if (!string.IsNullOrWhiteSpace(filter.Category))
            {
                var category = filter.Category.Trim();
                query = query.Where(p => p.Category == category);
            }

            if (!string.IsNullOrWhiteSpace(filter.Brand))
            {
                var brand = filter.Brand.Trim();
                query = query.Where(p => p.Brand == brand);
            }

            if (filter.InStockOnly == true)
            {
                query = query.Where(p => p.StockQuantity > 0);
            }
        }

        var products = query.ToList();
        if (searchTerm is not null)
        {
            products = products
                .Where(p =>
                    p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    p.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    p.Brand.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    p.Article.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return products.OrderBy(p => p.Name).ToList();
    }

    public Product? GetProduct(int id)
        => _db.Products.AsNoTracking().FirstOrDefault(p => p.Id == id);

    public Product Create(Product product)
    {
        Validate(product);
        product.Id = 0;
        product.CreatedAt = DateTime.Now;
        if (string.IsNullOrWhiteSpace(product.Unit))
        {
            product.Unit = "шт";
        }

        _db.Products.Add(product);
        _db.SaveChanges();
        return product;
    }

    public void Update(Product product)
    {
        Validate(product);
        var existing = _db.Products.Find(product.Id)
            ?? throw new InvalidOperationException("Товар не найден");

        existing.Name = product.Name.Trim();
        existing.Category = product.Category.Trim();
        existing.Brand = product.Brand.Trim();
        existing.Article = product.Article.Trim();
        existing.Description = product.Description?.Trim();
        existing.Price = product.Price;
        existing.StockQuantity = product.StockQuantity;
        existing.ExpiryDate = product.ExpiryDate;
        existing.Unit = string.IsNullOrWhiteSpace(product.Unit) ? "шт" : product.Unit.Trim();

        _db.SaveChanges();
    }

    public void Delete(int id)
    {
        var product = _db.Products.Find(id)
            ?? throw new InvalidOperationException("Товар не найден");

        if (_db.SaleItems.Any(i => i.ProductId == id))
        {
            throw new InvalidOperationException("Товар уже участвовал в продаже, удалить его нельзя");
        }

        _db.Products.Remove(product);
        _db.SaveChanges();
    }

    private static void Validate(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            throw new ArgumentException("Название товара обязательно", nameof(product));
        }
        if (product.Name.Length > 200)
        {
            throw new ArgumentException("Название товара слишком длинное", nameof(product));
        }
        if (string.IsNullOrWhiteSpace(product.Category))
        {
            throw new ArgumentException("Категория обязательна", nameof(product));
        }
        if (string.IsNullOrWhiteSpace(product.Brand))
        {
            throw new ArgumentException("Бренд обязателен", nameof(product));
        }
        if (product.Price < 0)
        {
            throw new ArgumentException("Цена не может быть отрицательной", nameof(product));
        }
        if (product.StockQuantity < 0)
        {
            throw new ArgumentException("Количество на складе не может быть отрицательным", nameof(product));
        }
        if (product.ExpiryDate.HasValue && product.ExpiryDate.Value.Year < 2000)
        {
            throw new ArgumentException("Некорректная дата окончания срока годности", nameof(product));
        }
    }
}
