using MyApp.Common.Contact;

namespace MyApp.Abstractions.Services;

public interface IContactFormService
{
    Task SubmitAsync(ContactFormModel form, CancellationToken ct = default);

    Task<IReadOnlyList<ContactFormModel>> GetRecentAsync(
        int count = 20,
        CancellationToken ct = default);
}
