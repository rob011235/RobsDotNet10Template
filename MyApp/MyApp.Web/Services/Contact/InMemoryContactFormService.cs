using MyApp.Abstractions.Services;
using MyApp.Common.Models;

namespace MyApp.Web.Services.Contact
{
    public class InMemoryContactFormService : IContactFormService
    {
        private readonly List<ContactFormModel> _forms = new();

        public Task SubmitAsync(ContactFormModel form, CancellationToken ct = default)
        {
            if (form.CreatedAtUtc == default)
            {
                form.CreatedAtUtc = DateTime.UtcNow;
            }

            _forms.Add(form);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<ContactFormModel>> GetRecentAsync(int count = 20, CancellationToken ct = default)
        {
            var result = _forms
                .OrderByDescending(f => f.CreatedAtUtc)
                .Take(count)
                .ToList()
                .AsReadOnly();

            return Task.FromResult<IReadOnlyList<ContactFormModel>>(result);
        }
    }
}
