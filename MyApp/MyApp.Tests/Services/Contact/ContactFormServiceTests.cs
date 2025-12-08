using MyApp.Common.Models;
using MyApp.Abstractions.Services;
using MyApp.Web.Services.Contact; // temporary, until we move it to Infrastructure
using Xunit;

namespace MyApp.Tests.Services.Contact
{
    public class ContactFormServiceTests
    {
        [Fact]
        public async Task SubmitAsync_Stores_Form_With_Id_And_Timestamp()
        {
            // Arrange
            var service = new InMemoryContactFormService();
            var form = new ContactFormModel
            {
                Name = "Test User",
                Email = "test@example.com",
                Subject = "Hello",
                Message = "This is a test"
            };

            var beforeSubmit = DateTime.UtcNow;

            // Act
            await service.SubmitAsync(form);
            var results = await service.GetRecentAsync();

            // Assert
            Assert.Single(results);

            var stored = results[0];

            Assert.Equal("Test User", stored.Name);
            Assert.Equal("test@example.com", stored.Email);
            Assert.Equal("Hello", stored.Subject);
            Assert.Equal("This is a test", stored.Message);

            // Service, not UI, is responsible for the timestamp:
            Assert.True(stored.CreatedAtUtc > beforeSubmit);
            Assert.True(stored.CreatedAtUtc <= DateTime.UtcNow);
        }
    }
}