using CosmeticShop.Services;

namespace CosmeticShop.Tests;

public class CsvImportServiceTests
{
    [Fact]
    public void Import_ValidCsv_AddsProducts()
    {
        using var db = new TestDb();
        var path = Path.GetTempFileName();
        File.WriteAllText(path,
            "Name;Category;Brand;Article;Description;Price;StockQuantity;ExpiryDate;Unit\n" +
            "Крем для лица;Уход;Nivea;N-100;Дневной крем;450;10;31.12.2027;шт\n" +
            "Тушь;Макияж;Vivienne;V-200;;390;4;01.06.2027;шт\n");

        try
        {
            var result = new CsvImportService(db.Context).Import(path);

            Assert.Equal(2, result.Imported);
            Assert.Equal(0, result.Skipped);
            Assert.Equal(2, db.Context.Products.Count());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Import_InvalidRows_SkipsAndReportsErrors()
    {
        using var db = new TestDb();
        var path = Path.GetTempFileName();
        File.WriteAllText(path,
            "Name;Category;Brand;Price;StockQuantity\n" +
            ";Уход;Nivea;100;1\n" +
            "Товар;Уход;Nivea;-10;1\n" +
            "Нормальный товар;Уход;Nivea;100;2\n");

        try
        {
            var result = new CsvImportService(db.Context).Import(path);

            Assert.Equal(1, result.Imported);
            Assert.Equal(2, result.Skipped);
            Assert.NotEmpty(result.Errors);
            Assert.Single(db.Context.Products);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
