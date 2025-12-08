using MyApp.Common.Contact; 
using Xunit;

namespace MyApp.Tests.Services.Contact
{    
    public class ContactMessageTests
    {
        [Fact]
        public void CanCreateContactMessage()
        {
            var msg = new ContactMessage(
                name: "Rob",
                email: "rob@example.com",
                message: "Hello world!"
            );

            Assert.Equal("Rob", msg.Name);
            Assert.Equal("rob@example.com", msg.Email);
            Assert.Equal("Hello world!", msg.Message);
        }
    }
}