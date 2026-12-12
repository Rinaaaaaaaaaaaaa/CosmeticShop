using System.Collections.ObjectModel;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.Services;
using Microsoft.Win32;

namespace CosmeticShop.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ShopDbContext _db;
    private readonly ProductService _productService;
    private readonly CsvImportService _csvImportService;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedCategory = "Все";

    [ObservableProperty]
    private string _selectedBrand = "Все";

    [ObservableProperty]
    private bool _inStockOnly;

    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private string _statusMessage = "Готово";

    public ObservableCollection<Product> Products { get; } = new();
    public List<string> Categories { get; }
    public List<string> Brands { get; }

    public event EventHandler<Product?>? ProductEditorRequested;
    public event EventHandler? SaleRequested;
    public event EventHandler? SalesHistoryRequested;
    public event EventHandler? ReportsRequested;

    public MainViewModel(ShopDbContext db)
    {
        _db = db;
        _productService = new ProductService(db);
        _csvImportService = new CsvImportService(db);

        Categories = BuildFilterValues(_db.Products.Select(p => p.Category).Distinct().ToList());
        Brands = BuildFilterValues(_db.Products.Select(p => p.Brand).Distinct().ToList());
        Refresh();
    }

    partial void OnSearchTextChanged(string value) => Refresh();
    partial void OnSelectedCategoryChanged(string value) => Refresh();
    partial void OnSelectedBrandChanged(string value) => Refresh();
    partial void OnInStockOnlyChanged(bool value) => Refresh();

    [RelayCommand]
    private void Refresh()
    {
        try
        {
            var filter = new ProductFilter(
                Search: SearchText,
                Category: NormalizeFilter(SelectedCategory),
                Brand: NormalizeFilter(SelectedBrand),
                InStockOnly: InStockOnly ? true : null);

            var products = _productService.GetProducts(filter);
            Products.Clear();
            foreach (var product in products)
            {
                Products.Add(product);
            }
            StatusMessage = $"Найдено товаров: {Products.Count}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка загрузки каталога: {ex.Message}";
        }
    }

    [RelayCommand]
    private void AddProduct() => ProductEditorRequested?.Invoke(this, null);

    [RelayCommand]
    private void EditProduct()
    {
        if (SelectedProduct is null)
        {
            StatusMessage = "Выберите товар для редактирования";
            return;
        }
        ProductEditorRequested?.Invoke(this, SelectedProduct);
    }

    [RelayCommand]
    private void DeleteProduct()
    {
        if (SelectedProduct is null)
        {
            StatusMessage = "Выберите товар для удаления";
            return;
        }

        var answer = MessageBox.Show(
            $"Удалить товар «{SelectedProduct.Name}»?",
            "Удаление товара",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            _productService.Delete(SelectedProduct.Id);
            StatusMessage = "Товар удалён";
            Refresh();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Не удалось удалить товар: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ImportCsv()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите CSV-файл с товарами",
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            var result = _csvImportService.Import(dialog.FileName);
            Refresh();
            var message = $"Импортировано: {result.Imported}, пропущено: {result.Skipped}.";
            if (result.Errors.Count > 0)
            {
                message += "\n\n" + string.Join("\n", result.Errors.Take(5));
            }
            MessageBox.Show(message, "Импорт CSV", MessageBoxButton.OK,
                result.Skipped == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось импортировать CSV.\n\n{ex.Message}",
                "Ошибка импорта", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private void Sell() => SaleRequested?.Invoke(this, EventArgs.Empty);

    [RelayCommand]
    private void SalesHistory() => SalesHistoryRequested?.Invoke(this, EventArgs.Empty);

    [RelayCommand]
    private void Reports() => ReportsRequested?.Invoke(this, EventArgs.Empty);

    private static List<string> BuildFilterValues(IEnumerable<string> values)
    {
        var list = values
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v.Trim())
            .Distinct()
            .OrderBy(v => v)
            .ToList();
        list.Insert(0, "Все");
        return list;
    }

    private static string? NormalizeFilter(string? value)
        => string.IsNullOrWhiteSpace(value) || value == "Все" ? null : value.Trim();
}
