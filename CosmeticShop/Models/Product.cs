using System.ComponentModel.DataAnnotations;

namespace CosmeticShop.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Article { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public DateTime? ExpiryDate { get; set; }

    [MaxLength(50)]
    public string Unit { get; set; } = "шт";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
}
