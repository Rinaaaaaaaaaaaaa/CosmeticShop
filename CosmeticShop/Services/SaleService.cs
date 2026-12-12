using CosmeticShop.Data;
using CosmeticShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CosmeticShop.Services;

public sealed record SaleLineInput(int ProductId, int Quantity);

public class SaleService
{
    private readonly ShopDbContext _db;

    public SaleService(ShopDbContext db) => _db = db;

    public Sale CreateSale(DateTime saleDate, IReadOnlyCollection<SaleLineInput> lines, string? comment = null)
    {
        if (saleDate == default)
        {
            throw new ArgumentException("Укажите дату продажи", nameof(saleDate));
        }
        if (lines is null || lines.Count == 0)
        {
            throw new ArgumentException("Добавьте хотя бы один товар в продажу", nameof(lines));
        }

        using var transaction = _db.Database.BeginTransaction();
        var sale = new Sale
        {
            SaleDate = saleDate.Date,
            Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
            CreatedAt = DateTime.Now
        };

        decimal total = 0m;
        foreach (var line in lines)
        {
            if (line.Quantity <= 0)
            {
                throw new ArgumentException("Количество товара в продаже должно быть больше нуля", nameof(lines));
            }

            var product = _db.Products.Find(line.ProductId)
                ?? throw new InvalidOperationException("Товар не найден");

            if (product.StockQuantity < line.Quantity)
            {
                throw new InvalidOperationException(
                    $"Недостаточно товара «{product.Name}» на складе. Доступно: {product.StockQuantity}");
            }

            product.StockQuantity -= line.Quantity;
            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = line.Quantity,
                UnitPrice = product.Price
            });
            total += product.Price * line.Quantity;
        }

        sale.TotalAmount = total;
        _db.Sales.Add(sale);
        _db.SaveChanges();
        transaction.Commit();
        return sale;
    }

    public List<Sale> GetSales(DateTime? from = null, DateTime? to = null)
    {
        var query = _db.Sales
            .Include(s => s.Items)
            .AsQueryable();

        if (from.HasValue)
        {
            var start = from.Value.Date;
            query = query.Where(s => s.SaleDate >= start);
        }

        if (to.HasValue)
        {
            var end = to.Value.Date;
            query = query.Where(s => s.SaleDate <= end);
        }

        return query
            .OrderByDescending(s => s.SaleDate)
            .ThenByDescending(s => s.Id)
            .ToList();
    }

    public Sale? GetSaleDetails(int saleId)
        => _db.Sales
            .Include(s => s.Items)
            .FirstOrDefault(s => s.Id == saleId);
}
