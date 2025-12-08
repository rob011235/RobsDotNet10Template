using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MyApp.Abstractions.Services;
using MyApp.Common.Models;
using MyApp.Infrastructure;
using MyApp.Infrastructure.DataServices;
using Xunit;

namespace MyApp.Tests.Services.Contact;

public class EfContactFormServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _dbContext;
    private readonly IContactFormService _service;

    public EfContactFormServiceTests()
    {
        // 1. Create an in-memory Sqlite connection and keep it open
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        // 2. Configure DbContext to use this connection
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new AppDbContext(options);

        // 3. Ensure database schema is created
        _dbContext.Database.EnsureCreated();

        // 4. Create the service under test (this class doesn't exist yet – TDD!)
        _service = new EfContactFormService(_dbContext);
    }

    [Fact]
    public async Task SubmitAsync_Persists_Row_And_Sets_Timestamp()
    {
        // Arrange
        var form = new ContactFormModel
        {
            Name = "Test User",
            Email = "test@example.com",
            Subject = "Hello",
            Message = "This is a test"
        };

        var before = DateTime.UtcNow;

        // Act
        await _service.SubmitAsync(form);
        var results = await _service.GetRecentAsync();

        // Assert: one result returned
        Assert.Single(results);
        var stored = results[0];

        Assert.Equal("Test User", stored.Name);
        Assert.Equal("test@example.com", stored.Email);
        Assert.Equal("Hello", stored.Subject);
        Assert.Equal("This is a test", stored.Message);

        Assert.True(stored.CreatedAtUtc > before);
        Assert.True(stored.CreatedAtUtc <= DateTime.UtcNow);

        // Assert: it really hit the database, not just an in-memory list
        var rowCount = await _dbContext.ContactSubmissions.CountAsync();
        Assert.Equal(1, rowCount);
    }

    [Fact]
    public async Task GetRecentAsync_Returns_Most_Recent_First_Limited_By_Count()
    {
        // Arrange
        var now = DateTime.UtcNow;

        _dbContext.ContactSubmissions.AddRange(
            new MyApp.Infrastructure.Entities.ContactSubmission
            {
                Name = "Old",
                Email = "old@example.com",
                Subject = "Old Subject",
                Message = "Old Message",
                CreatedAtUtc = now.AddMinutes(-30)
            },
            new MyApp.Infrastructure.Entities.ContactSubmission
            {
                Name = "Middle",
                Email = "middle@example.com",
                Subject = "Middle Subject",
                Message = "Middle Message",
                CreatedAtUtc = now.AddMinutes(-20)
            },
            new MyApp.Infrastructure.Entities.ContactSubmission
            {
                Name = "New",
                Email = "new@example.com",
                Subject = "New Subject",
                Message = "New Message",
                CreatedAtUtc = now.AddMinutes(-10)
            }
        );

        await _dbContext.SaveChangesAsync();

        // Act
        var results = await _service.GetRecentAsync(count: 2);

        // Assert
        Assert.Equal(2, results.Count);

        // Should be newest first
        Assert.Equal("New", results[0].Name);
        Assert.Equal("Middle", results[1].Name);
    }


    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
