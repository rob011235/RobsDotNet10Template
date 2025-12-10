using Microsoft.AspNetCore.Mvc.Testing;
using MyApp.Common.Contact;
using MyApp.Web;
using System.Net.Http.Json;

namespace MyApp.Tests.Api
{
    public class ContactFormApiTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public ContactFormApiTests(TestWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task ContactFormEndpoint_IsAvailable()
        {
            var response = await _client.GetAsync("/api/contact");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task CanSubmitContactForm()
        {
            var form = new ContactFormModel
            {
                Name = "Rob",
                Email = "rob@example.com",
                Subject = "Test",
                Message = "Hello!"
            };

            var response = await _client.PostAsJsonAsync("/api/contact", form);
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task PostContactForm_ReturnsCreated_AndPersistsData()
        {
            // Arrange
            var form = new ContactFormModel
            {
                Name = "Rob",
                Email = "rob@example.com",
                Subject = "Testing",
                Message = "Hello!"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/contact", form);

            // Assert
            response.EnsureSuccessStatusCode();

            var results =
                await _client.GetFromJsonAsync<List<ContactFormModel>>("/api/contact?count=1");

            Assert.Single(results);
            Assert.Equal("Rob", results[0].Name);
        }
    }

}
