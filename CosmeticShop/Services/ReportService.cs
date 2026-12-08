using CosmeticShop.Data;
using CosmeticShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CosmeticShop.Services;

public class ReportService
{
    private readonly ShopDbContext _db;

    public ReportService(ShopDbContext db) => _db = db;

    public IReadOnlyList<Product> GetLowStock(int threshold = 5)
    {
        if (threshold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold));
        }

        return _db.Products.AsNoTracking()
            .Where(p => p.StockQuantity <= threshold)
            .OrderBy(p => p.StockQuantity)
            .ThenBy(p => p.Name)
            .ToList();
    }

    public IReadOnlyList<Product> GetExpiringSoon(int days = 30, DateTime? today = null)
    {
        if (days < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(days));
        }

        var currentDate = (today ?? DateTime.Today).Date;
        var border = currentDate.AddDays(days);

        return _db.Products.AsNoTracking()
            .Where(p => p.ExpiryDate != null && p.ExpiryDate.Value.Date <= border)
            .OrderBy(p => p.ExpiryDate)
            .ThenBy(p => p.Name)
            .ToList();
    }
}
