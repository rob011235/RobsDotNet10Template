using MyApp.Abstractions.DataServices;
using MyApp.Common.Contact;
using MyApp.Tests.Fakes;

namespace MyApp.Tests.Services.Contact
{
    public class ContactFormServiceTests
    {
        [Fact]
        public async Task SubmitAsync_Stores_Form_With_Id_And_Timestamp()
        {
            // Arrange
            var service = new FakeContactFormService();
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

        [Fact]
        public async Task SubmitAsync_SetsCreatedAtUtc_AndCanBeRetrievedInMostRecentOrder()
        {
            // Arrange
            IContactFormService service = new FakeContactFormService();
            var ct = CancellationToken.None;

            var beforeSubmit = DateTime.UtcNow;

            var form1 = new ContactFormModel
            {
                Name = "Rob",
                Email = "rob@example.com",
                Subject = "First",
                Message = "Hello 1"
                // CreatedAtUtc left at default
            };

            var form2 = new ContactFormModel
            {
                Name = "Rob",
                Email = "rob@example.com",
                Subject = "Second",
                Message = "Hello 2"
            };

            // Act
            await service.SubmitAsync(form1, ct);
            await Task.Delay(10, ct); // make ordering obvious
            await service.SubmitAsync(form2, ct);

            var results = await service.GetRecentAsync(count: 10, ct);

            // Assert
            Assert.Equal(2, results.Count);

            // CreatedAtUtc should be set by the service
            Assert.True(results[0].CreatedAtUtc > beforeSubmit);
            Assert.True(results[1].CreatedAtUtc > beforeSubmit);

            // Most recent first: second submission should come first
            Assert.Equal("Second", results[0].Subject);
            Assert.Equal("First", results[1].Subject);
        }

        [Fact]
        public async Task GetRecentAsync_RespectsCountParameter()
        {
            // Arrange
            IContactFormService service = new FakeContactFormService();

            for (int i = 0; i < 5; i++)
            {
                await service.SubmitAsync(new ContactFormModel
                {
                    Name = "Rob",
                    Email = "rob@example.com",
                    Subject = $"Msg {i}",
                    Message = "Hello"
                });
            }

            // Act
            var topTwo = await service.GetRecentAsync(count: 2);

            // Assert
            Assert.Equal(2, topTwo.Count);
        }
    }
}