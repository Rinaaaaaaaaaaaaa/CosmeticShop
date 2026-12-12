using System.Windows;
using CosmeticShop.Data;
using CosmeticShop.ViewModels;

namespace CosmeticShop.Views;

public partial class SalesHistoryWindow : Window
{
    private readonly ShopDbContext _db;

    public SalesHistoryWindow()
    {
        InitializeComponent();
        _db = DatabaseInitializer.CreateContext();
        DataContext = new SalesHistoryViewModel(_db);
        Closed += (_, _) => _db.Dispose();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
