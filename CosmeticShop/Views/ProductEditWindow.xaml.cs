using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.Services;
using CosmeticShop.ViewModels;

namespace CosmeticShop.Views;

public partial class ProductEditWindow : Window
{
    private readonly ShopDbContext _db;
    private readonly ProductService _productService;
    private readonly ProductEditViewModel _viewModel;

    public ProductEditWindow(Product? product)
    {
        InitializeComponent();

        _db = DatabaseInitializer.CreateContext();
        _productService = new ProductService(_db);
        _viewModel = new ProductEditViewModel(
            product,
            _db.Products.Select(p => p.Category).ToList(),
            _db.Products.Select(p => p.Brand).ToList());
        DataContext = _viewModel;
        Title = _viewModel.Title;
        Closed += (_, _) => _db.Dispose();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.TryBuildProduct(out var product, out var error))
        {
            MessageBox.Show(error, "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            if (_viewModel.IsEdit)
            {
                _productService.Update(product);
            }
            else
            {
                _productService.Create(product);
            }

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось сохранить товар.\n\n{ex.Message}",
                "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (_viewModel.ProductId is null)
        {
            return;
        }

        var answer = MessageBox.Show("Удалить этот товар?", "Подтверждение удаления",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            _productService.Delete(_viewModel.ProductId.Value);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось удалить товар.\n\n{ex.Message}",
                "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
