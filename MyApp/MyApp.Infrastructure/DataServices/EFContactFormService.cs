using Microsoft.EntityFrameworkCore;
using MyApp.Abstractions.DataServices;
using MyApp.Common.Contact;
using MyApp.Infrastructure.DbContexts;
using MyApp.Infrastructure.Entities;

namespace MyApp.Infrastructure.DataServices;

public class EfContactFormService : IContactFormService
{
    private readonly AppDbContext _dbContext;

    public EfContactFormService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SubmitAsync(ContactFormModel form, CancellationToken ct = default)
    {
        ContactSubmission entity = new ()
        {
            Name = form.Name,
            Email = form.Email,
            Subject = form.Subject,
            Message = form.Message,
            CreatedAtUtc = DateTime.UtcNow
        };

        _dbContext.ContactSubmissions.Add(entity);
        await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ContactFormModel>> GetRecentAsync(
        int count = 20,
        CancellationToken ct = default)
    {
        var query = _dbContext.ContactSubmissions
            .OrderByDescending(c => c.CreatedAtUtc)
            .Take(count);

        List<ContactFormModel> models = await query
            .Select(e => new ContactFormModel
            {
                Name = e.Name,
                Email = e.Email,
                Subject = e.Subject,
                Message = e.Message,
                CreatedAtUtc = e.CreatedAtUtc
            })
            .ToListAsync(ct);

        return models;
    }
}
