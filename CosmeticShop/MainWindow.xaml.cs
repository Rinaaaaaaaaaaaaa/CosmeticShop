using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.ViewModels;
using CosmeticShop.Views;

namespace CosmeticShop;

public partial class MainWindow : Window
{
    private readonly ShopDbContext _db;
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        _db = DatabaseInitializer.CreateContext();
        _viewModel = new MainViewModel(_db);
        DataContext = _viewModel;

        _viewModel.ProductEditorRequested += OnProductEditorRequested;
        _viewModel.SaleRequested += OnSaleRequested;
        _viewModel.SalesHistoryRequested += OnSalesHistoryRequested;
        _viewModel.ReportsRequested += OnReportsRequested;
        Closed += (_, _) => _db.Dispose();
    }

    private void OnProductEditorRequested(object? sender, Product? product)
    {
        var window = new ProductEditWindow(product);
        if (window.ShowDialog() == true)
        {
            _viewModel.RefreshCommand.Execute(null);
        }
    }

    private void OnSaleRequested(object? sender, EventArgs e)
    {
        var window = new SaleWindow();
        if (window.ShowDialog() == true)
        {
            _viewModel.RefreshCommand.Execute(null);
        }
    }

    private void OnSalesHistoryRequested(object? sender, EventArgs e)
    {
        var window = new SalesHistoryWindow();
        window.ShowDialog();
    }

    private void OnReportsRequested(object? sender, EventArgs e)
    {
        var window = new ReportsWindow();
        window.ShowDialog();
    }
}
