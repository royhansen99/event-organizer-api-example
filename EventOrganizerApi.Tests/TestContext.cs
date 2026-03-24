using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using EventOrganizerApi.Seeders;

namespace EventOrganizerApi.Tests;

public class TestContext : IDisposable
{
    public AppDb db;

    private readonly SqliteConnection _connection;

    public TestContext()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDb>()
            .UseSqlite(_connection)
            .Options;

        db = new AppDb(options);
        db.Database.EnsureCreated(); // Seeds the DB

        EventSeeder.Seed(db, null);
    }

    public void Dispose()
    {
        _connection.Close();
        GC.SuppressFinalize(this);
    }
}