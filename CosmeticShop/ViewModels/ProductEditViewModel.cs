using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CosmeticShop.Models;

namespace CosmeticShop.ViewModels;

public partial class ProductEditViewModel : ObservableObject
{
    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _category = string.Empty;

    [ObservableProperty]
    private string _brand = string.Empty;

    [ObservableProperty]
    private string _article = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private string _priceText = "0";

    [ObservableProperty]
    private string _stockText = "0";

    [ObservableProperty]
    private DateTime? _expiryDate;

    [ObservableProperty]
    private string _unit = "шт";

    public int? ProductId { get; }
    public bool IsEdit => ProductId.HasValue;
    public string Title => IsEdit ? "Редактирование товара" : "Добавление товара";
    public List<string> Categories { get; }
    public List<string> Brands { get; }

    public ProductEditViewModel(
        Product? product,
        IEnumerable<string> categories,
        IEnumerable<string> brands)
    {
        Categories = categories.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct().OrderBy(v => v).ToList();
        Brands = brands.Where(v => !string.IsNullOrWhiteSpace(v)).Distinct().OrderBy(v => v).ToList();
        ProductId = product?.Id;

        if (product is not null)
        {
            Name = product.Name;
            Category = product.Category;
            Brand = product.Brand;
            Article = product.Article;
            Description = product.Description ?? string.Empty;
            PriceText = product.Price.ToString("0.##", CultureInfo.InvariantCulture);
            StockText = product.StockQuantity.ToString(CultureInfo.InvariantCulture);
            ExpiryDate = product.ExpiryDate;
            Unit = product.Unit;
        }
    }

    public bool TryBuildProduct(out Product product, out string error)
    {
        product = new Product();
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(Name))
        {
            error = "Введите название товара";
            return false;
        }
        if (string.IsNullOrWhiteSpace(Category))
        {
            error = "Выберите или введите категорию";
            return false;
        }
        if (string.IsNullOrWhiteSpace(Brand))
        {
            error = "Выберите или введите бренд";
            return false;
        }
        if (!TryParseDecimal(PriceText, out var price) || price < 0)
        {
            error = "Цена должна быть неотрицательным числом";
            return false;
        }
        if (!int.TryParse(StockText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var stock) || stock < 0)
        {
            error = "Количество на складе должно быть целым неотрицательным числом";
            return false;
        }
        if (ExpiryDate.HasValue && ExpiryDate.Value.Year < 2000)
        {
            error = "Некорректная дата окончания срока годности";
            return false;
        }

        product = new Product
        {
            Id = ProductId ?? 0,
            Name = Name.Trim(),
            Category = Category.Trim(),
            Brand = Brand.Trim(),
            Article = Article.Trim(),
            Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
            Price = price,
            StockQuantity = stock,
            ExpiryDate = ExpiryDate?.Date,
            Unit = string.IsNullOrWhiteSpace(Unit) ? "шт" : Unit.Trim()
        };
        return true;
    }

    private static bool TryParseDecimal(string text, out decimal value)
    {
        var normalized = text.Trim().Replace(',', '.');
        return decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out value)
               || decimal.TryParse(text.Trim(), NumberStyles.Any, CultureInfo.GetCultureInfo("ru-RU"), out value);
    }
}
