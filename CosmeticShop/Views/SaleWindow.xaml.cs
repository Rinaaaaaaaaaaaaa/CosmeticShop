using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.ViewModels;

namespace CosmeticShop.Views;

public partial class SaleWindow : Window
{
    private readonly ShopDbContext _db;
    private readonly SaleViewModel _viewModel;

    public SaleWindow()
    {
        InitializeComponent();
        _db = DatabaseInitializer.CreateContext();
        _viewModel = new SaleViewModel(_db);
        DataContext = _viewModel;
        _viewModel.SaleCompleted += (_, _) =>
        {
            DialogResult = true;
            Close();
        };
        _viewModel.CloseRequested += (_, _) =>
        {
            DialogResult = false;
            Close();
        };
        Closed += (_, _) => _db.Dispose();
    }
}
