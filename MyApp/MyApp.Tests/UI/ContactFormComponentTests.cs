using Bunit;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Abstractions.DataServices;
using MyApp.Common.Contact;
using MyApp.Shared.Components.Contact;
using MyApp.Tests.Fakes;
using Xunit;

namespace MyApp.Tests.UI
{
    public class ContactFormComponentTests : TestContext
    {
        [Fact]
        public void Renders_All_Fields_And_Button()
        {
            // Arrange
            Services.AddSingleton<IContactFormService, FakeContactFormService>();

            // Act
            var cut = Render<ContactForm>();

            // Assert
            cut.Find("#name");
            cut.Find("#email");
            cut.Find("#subject");
            cut.Find("#message");
            cut.Find("button[type=submit]");
        }

        [Fact]
        public void Submitting_Valid_Form_Shows_Success_Message()
        {
            // Arrange
            Services.AddSingleton<IContactFormService, FakeContactFormService>();

            var cut = Render<ContactForm>();

            // Act
            cut.Find("#name").Change("Rob");
            cut.Find("#email").Change("rob@example.com");
            cut.Find("#subject").Change("Test subject");
            cut.Find("#message").Change("Hello from a test");

            cut.Find("form").Submit();

            // Assert
            cut.Markup.Contains("Thank you! Your message has been sent.");
        }
    }
}
