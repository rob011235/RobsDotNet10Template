using MyApp.Common.Models;
using MyApp.Abstractions.Services;
using MyApp.Web.Services.Contact; // temporary, until we move it to Infrastructure
using Xunit;

namespace Tests.Services.Contact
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

            Assert.NotEqual(Guid.Empty, stored.Id);
            Assert.True(stored.CreatedAtUtc > DateTime.UtcNow.AddMinutes(-5));
        }
    }
}