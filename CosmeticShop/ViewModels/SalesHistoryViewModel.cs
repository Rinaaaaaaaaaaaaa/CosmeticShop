using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CosmeticShop.Data;
using CosmeticShop.Models;
using CosmeticShop.Services;

namespace CosmeticShop.ViewModels;

public partial class SalesHistoryViewModel : ObservableObject
{
    private readonly SaleService _saleService;

    [ObservableProperty]
    private DateTime? _fromDate;

    [ObservableProperty]
    private DateTime? _toDate;

    [ObservableProperty]
    private Sale? _selectedSale;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public ObservableCollection<Sale> Sales { get; } = new();
    public ObservableCollection<SaleItem> SelectedSaleItems { get; } = new();

    public SalesHistoryViewModel(ShopDbContext db)
    {
        _saleService = new SaleService(db);
        Refresh();
    }

    partial void OnSelectedSaleChanged(Sale? value)
    {
        SelectedSaleItems.Clear();
        if (value is null)
        {
            return;
        }

        var details = _saleService.GetSaleDetails(value.Id);
        if (details is null)
        {
            StatusMessage = $"Продажа №{value.Id} не найдена";
            return;
        }

        foreach (var item in details.Items)
        {
            SelectedSaleItems.Add(item);
        }
    }

    [RelayCommand]
    private void Refresh()
    {
        try
        {
            if (FromDate.HasValue && ToDate.HasValue && FromDate.Value.Date > ToDate.Value.Date)
            {
                StatusMessage = "Дата начала периода не может быть позже даты окончания";
                return;
            }

            var sales = _saleService.GetSales(FromDate, ToDate);
            Sales.Clear();
            foreach (var sale in sales)
            {
                Sales.Add(sale);
            }

            SelectedSaleItems.Clear();
            SelectedSale = Sales.FirstOrDefault();
            StatusMessage = $"Найдено продаж: {Sales.Count}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка загрузки истории продаж: {ex.Message}";
        }
    }
}
