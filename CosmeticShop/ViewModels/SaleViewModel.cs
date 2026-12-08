using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.Services;

namespace CosmeticShop.ViewModels;

public partial class CartLine : ObservableObject
{
    public Product Product { get; }

    [ObservableProperty]
    private int _quantity;

    public CartLine(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public decimal LineTotal => Product.Price * Quantity;

    partial void OnQuantityChanged(int value) => OnPropertyChanged(nameof(LineTotal));
}

public partial class SaleViewModel : ObservableObject
{
    private readonly ShopDbContext _db;
    private readonly ProductService _productService;
    private readonly SaleService _saleService;

    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private CartLine? _selectedCartLine;

    [ObservableProperty]
    private string _quantityText = "1";

    [ObservableProperty]
    private DateTime _saleDate = DateTime.Today;

    [ObservableProperty]
    private string _comment = string.Empty;

    [ObservableProperty]
    private decimal _totalAmount;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<CartLine> Cart { get; } = new();

    public event EventHandler? SaleCompleted;
    public event EventHandler? CloseRequested;

    public SaleViewModel(ShopDbContext db)
    {
        _db = db;
        _productService = new ProductService(db);
        _saleService = new SaleService(db);
        ReloadProducts();
    }

    private void ReloadProducts()
    {
        Products.Clear();
        foreach (var product in _productService.GetProducts(new ProductFilter(InStockOnly: true)))
        {
            Products.Add(product);
        }
    }

    [RelayCommand]
    private void AddToCart()
    {
        if (SelectedProduct is null)
        {
            StatusMessage = "Выберите товар";
            return;
        }
        if (!int.TryParse(QuantityText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quantity) || quantity <= 0)
        {
            StatusMessage = "Количество должно быть целым числом больше нуля";
            return;
        }

        var existing = Cart.FirstOrDefault(l => l.Product.Id == SelectedProduct.Id);
        var newQuantity = (existing?.Quantity ?? 0) + quantity;
        if (newQuantity > SelectedProduct.StockQuantity)
        {
            StatusMessage = $"Недостаточно товара «{SelectedProduct.Name}». Доступно: {SelectedProduct.StockQuantity}";
            return;
        }

        if (existing is not null)
        {
            existing.Quantity = newQuantity;
        }
        else
        {
            Cart.Add(new CartLine(SelectedProduct, quantity));
        }

        RecalculateTotal();
        StatusMessage = "Товар добавлен в чек";
    }

    [RelayCommand]
    private void RemoveCartLine()
    {
        if (SelectedCartLine is null)
        {
            StatusMessage = "Выберите строку чека для удаления";
            return;
        }

        Cart.Remove(SelectedCartLine);
        RecalculateTotal();
        StatusMessage = "Строка удалена";
    }

    [RelayCommand]
    private void SaveSale()
    {
        if (SaleDate == default)
        {
            StatusMessage = "Укажите дату продажи";
            return;
        }
        if (Cart.Count == 0)
        {
            StatusMessage = "Добавьте хотя бы один товар";
            return;
        }

        try
        {
            var lines = Cart.Select(l => new SaleLineInput(l.Product.Id, l.Quantity)).ToList();
            var sale = _saleService.CreateSale(SaleDate, lines, Comment);
            StatusMessage = $"Продажа №{sale.Id} сохранена на сумму {sale.TotalAmount:0.##} ₽";
            SaleCompleted?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Не удалось сохранить продажу: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(this, EventArgs.Empty);

    private void RecalculateTotal()
    {
        TotalAmount = Cart.Sum(l => l.LineTotal);
    }
}
