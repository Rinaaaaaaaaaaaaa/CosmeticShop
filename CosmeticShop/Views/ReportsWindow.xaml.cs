using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.ViewModels;

namespace CosmeticShop.Views;

public partial class ReportsWindow : Window
{
    private readonly ShopDbContext _db;

    public ReportsWindow()
    {
        InitializeComponent();
        _db = DatabaseInitializer.CreateContext();
        DataContext = new ReportsViewModel(_db);
        Closed += (_, _) => _db.Dispose();
    }
}
