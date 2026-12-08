using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using CosmeticShop.Data;

namespace CosmeticShop.Tests;

public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection;
    public ShopDbContext Context { get; }

    public TestDb()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ShopDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new ShopDbContext(options);
        Context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
