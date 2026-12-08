using System.Windows;
using CosmeticShop.Data;

namespace CosmeticShop;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        try
        {
            using var db = DatabaseInitializer.CreateContext();
            DatabaseInitializer.Initialize(db);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось подготовить базу данных SQLite.\n\n{ex.Message}",
                "Ошибка базы данных",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown();
            return;
        }

        base.OnStartup(e);
    }
}
