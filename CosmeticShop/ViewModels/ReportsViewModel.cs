using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.Services;

namespace CosmeticShop.ViewModels;

public partial class ReportsViewModel : ObservableObject
{
    private readonly ShopDbContext _db;
    private readonly ReportService _reportService;

    [ObservableProperty]
    private string _thresholdText = "5";

    [ObservableProperty]
    private string _daysText = "30";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public ObservableCollection<Product> LowStockProducts { get; } = new();
    public ObservableCollection<Product> ExpiringProducts { get; } = new();

    public ReportsViewModel(ShopDbContext db)
    {
        _db = db;
        _reportService = new ReportService(db);
        Refresh();
    }

    [RelayCommand]
    private void Refresh()
    {
        try
        {
            var threshold = int.TryParse(ThresholdText, out var t) && t >= 0 ? t : 5;
            var days = int.TryParse(DaysText, out var d) && d >= 0 ? d : 30;

            var lowStock = _reportService.GetLowStock(threshold);
            var expiring = _reportService.GetExpiringSoon(days);

            LowStockProducts.Clear();
            foreach (var product in lowStock)
            {
                LowStockProducts.Add(product);
            }

            ExpiringProducts.Clear();
            foreach (var product in expiring)
            {
                ExpiringProducts.Add(product);
            }

            StatusMessage = $"Заканчивается: {LowStockProducts.Count}, истекает: {ExpiringProducts.Count}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка формирования отчёта: {ex.Message}";
        }
    }
}
