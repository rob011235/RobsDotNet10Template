using MyApp.Common.Contact; 
using Xunit;

namespace MyApp.Tests.Services.Contact
{
    public class ContactMessageTests
    {
        [Fact]
        public void CanCreateContactMessage()
        {
            ContactMessage msg = new()
            {
                Name = "Rob",
                Email = "rob@example.com",
                Message = "Hello world!"
            };

            Assert.Equal("Rob", msg.Name);
            Assert.Equal("rob@example.com", msg.Email);
            Assert.Equal("Hello world!", msg.Message);
        }

        [Fact]
        public void Ctor_StoresValues_WhenValid()
        {
            // Arrange
            var name = "Rob";
            var email = "rob@example.com";
            var message = "Hello";

            // Act
            var msg = new ContactMessage()
            {
                Name = name,
                Email = email,
                Message = message
            };

            // Assert
            Assert.Equal(name, msg.Name);
            Assert.Equal(email, msg.Email);
            Assert.Equal(message, msg.Message);
        }
    }
}
