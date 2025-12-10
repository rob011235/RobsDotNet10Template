using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Infrastructure.DbContexts;
using MyApp.Web;
using System.Data.Common;

namespace MyApp.Tests
{
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        private DbConnection _connection = null!;
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            // Mark the environment as "Testing" if you want to branch logic on it
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // 1. Remove the existing AppDbContext registration (the real SQLite one)
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // 2. Create a single in-memory SQLite connection for the test container
                _connection = new SqliteConnection("DataSource=:memory:");
                _connection.Open(); // IMPORTANT: keep this open for lifetime of tests


                // 3. Register AppDbContext using this in-memory SQLite connection
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseSqlite(_connection);
                });

                // 4. Build provider and ensure schema is created
                var sp = services.BuildServiceProvider();

                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                _connection?.Dispose();
            }
        }
    }
}
