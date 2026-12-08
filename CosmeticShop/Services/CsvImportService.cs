using System.Globalization;
using System.IO;
using System.Text;
using CosmeticShop.Data;
using CosmeticShop.Models;

namespace CosmeticShop.Services;

public sealed record CsvImportResult(int Imported, int Skipped, IReadOnlyList<string> Errors);

public class CsvImportService
{
    private readonly ProductService _productService;

    public CsvImportService(ShopDbContext db) => _productService = new ProductService(db);

    public CsvImportResult Import(string path)
    {
        var lines = File.ReadAllLines(path, Encoding.UTF8);
        var rows = lines
            .Select(ParseCsvLine)
            .Where(row => row.Any(field => !string.IsNullOrWhiteSpace(field)))
            .ToList();

        if (rows.Count == 0)
        {
            return new CsvImportResult(0, 0, new[] { "CSV-файл пуст" });
        }

        var header = TryReadHeader(rows[0]);
        var startIndex = header is null ? 0 : 1;
        var errors = new List<string>();
        var imported = 0;
        var skipped = 0;

        for (var i = startIndex; i < rows.Count; i++)
        {
            try
            {
                var product = header is null
                    ? ProductFromPosition(rows[i])
                    : ProductFromHeader(rows[i], header);
                _productService.Create(product);
                imported++;
            }
            catch (Exception ex)
            {
                skipped++;
                errors.Add($"Строка {i + 1}: {ex.Message}");
            }
        }

        return new CsvImportResult(imported, skipped, errors);
    }

    private static Dictionary<string, int>? TryReadHeader(List<string> row)
    {
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < row.Count; i++)
        {
            var key = NormalizeHeader(row[i]);
            if (!string.IsNullOrEmpty(key) && HeaderNames.Contains(key))
            {
                result[key] = i;
            }
        }

        return result.Count >= 3 ? result : null;
    }

    private static Product ProductFromHeader(List<string> row, Dictionary<string, int> header)
    {
        var unit = GetOptionalField(row, header, "unit", "единица", "ед");
        return new Product
        {
            Name = GetField(row, header, "name", "название", "товар", "наименование"),
            Category = GetField(row, header, "category", "категория"),
            Brand = GetField(row, header, "brand", "бренд", "производитель"),
            Article = GetOptionalField(row, header, "article", "артикул") ?? string.Empty,
            Description = GetOptionalField(row, header, "description", "описание"),
            Price = ParseDecimal(GetField(row, header, "price", "цена", "стоимость")),
            StockQuantity = ParseInt(GetField(row, header, "stockquantity", "stock", "quantity", "количество", "остаток")),
            ExpiryDate = ParseDate(GetOptionalField(row, header, "expirydate", "expiry", "срокгодности", "годенд")),
            Unit = string.IsNullOrWhiteSpace(unit) ? "шт" : unit
        };
    }

    private static Product ProductFromPosition(List<string> row)
    {
        if (row.Count < 7)
        {
            throw new ArgumentException("Недостаточно колонок для строки без заголовка");
        }

        return new Product
        {
            Name = row[0],
            Category = row[1],
            Brand = row[2],
            Article = row.Count > 3 ? row[3] : string.Empty,
            Description = row.Count > 4 ? row[4] : null,
            Price = ParseDecimal(row[5]),
            StockQuantity = ParseInt(row[6]),
            ExpiryDate = row.Count > 7 ? ParseDate(row[7]) : null,
            Unit = row.Count > 8 && !string.IsNullOrWhiteSpace(row[8]) ? row[8] : "шт"
        };
    }

    private static string GetField(List<string> row, Dictionary<string, int> header, params string[] names)
    {
        foreach (var name in names)
        {
            if (header.TryGetValue(name, out var index) && index < row.Count)
            {
                return row[index].Trim();
            }
        }

        throw new ArgumentException($"Не найдена колонка {names[0]}");
    }

    private static string? GetOptionalField(List<string> row, Dictionary<string, int> header, params string[] names)
    {
        foreach (var name in names)
        {
            if (header.TryGetValue(name, out var index) && index < row.Count)
            {
                return row[index].Trim();
            }
        }

        return null;
    }

    private static decimal ParseDecimal(string value)
    {
        if (decimal.TryParse(value.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
        {
            return result;
        }
        if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.GetCultureInfo("ru-RU"), out result))
        {
            return result;
        }
        throw new ArgumentException($"Некорректная цена: {value}");
    }

    private static int ParseInt(string value)
    {
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
        {
            return result;
        }
        throw new ArgumentException($"Некорректное количество: {value}");
    }

    private static DateTime? ParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (DateTime.TryParse(value, CultureInfo.GetCultureInfo("ru-RU"), DateTimeStyles.None, out var result) ||
            DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
        {
            return result.Date;
        }

        throw new ArgumentException($"Некорректная дата: {value}");
    }

    private static List<string> ParseCsvLine(string line)
    {
        var delimiter = line.Contains(';') ? ';' : ',';
        var result = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    field.Append(c);
                }
            }
            else if (c == '"' && field.Length == 0)
            {
                inQuotes = true;
            }
            else if (c == delimiter)
            {
                result.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(c);
            }
        }

        result.Add(field.ToString());
        return result;
    }

    private static string NormalizeHeader(string value)
        => new(value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());

    private static readonly HashSet<string> HeaderNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "name", "название", "товар", "наименование",
        "category", "категория",
        "brand", "бренд", "производитель",
        "article", "артикул",
        "description", "описание",
        "price", "цена", "стоимость",
        "stockquantity", "stock", "quantity", "количество", "остаток",
        "expirydate", "expiry", "срокгодности", "годенд",
        "unit", "единица", "ед"
    };
}
