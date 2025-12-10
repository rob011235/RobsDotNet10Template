using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApp.Abstractions.Auth;
using MyApp.Abstractions.DataServices;
using MyApp.Common.Contact;
using MyApp.Infrastructure.DataServices;
using MyApp.Infrastructure.DbContexts;
using MyApp.Infrastructure.Identity;
using MyApp.Shared.Services;
using MyApp.Web.Auth;
using MyApp.Web.Client.Services;
using MyApp.Web.Components;

namespace MyApp.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            // Add the db context
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                    ?? "Data Source=myapp.db";

                options.UseSqlite(connectionString);
            });

            // Identity
            builder.Services
                .AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    options.SignIn.RequireConfirmedAccount = false;
                    options.Password.RequireDigit = true;
                    options.Password.RequiredLength = 6;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                })
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            builder.Services.AddAuthentication(options =>
                {
                    options.DefaultScheme = IdentityConstants.ApplicationScheme;
                    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
                })
                .AddIdentityCookies();

            builder.Services.AddAuthorization();

            builder.Services.AddScoped<IAuthService, WebIdentityAuthService>();

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents()
                .AddInteractiveWebAssemblyComponents();

            // Add device-specific services used by the MyApp.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddScoped<IContactFormService, EfContactFormService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseWebAssemblyDebugging();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            // app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode()
                .AddInteractiveWebAssemblyRenderMode()
                .AddAdditionalAssemblies(
                    typeof(MyApp.Shared._Imports).Assembly,
                    typeof(MyApp.Web.Client._Imports).Assembly);

            //// POST /api/contact
            //app.MapPost("/api/contact", async (
            //    ContactFormModel form,
            //    IContactFormService service,
            //    CancellationToken ct) =>
            //{
            //    await service.SubmitAsync(form, ct);
            //    return Results.Created("/api/contact", null);
            //});

            //// GET /api/contact?count=1
            //app.MapGet("/api/contact", async (
            //    int? count,
            //    IContactFormService service,
            //    CancellationToken ct) =>
            //{
            //    int take = count.GetValueOrDefault(20);
            //    var results = await service.GetRecentAsync(take, ct);
            //    return Results.Ok(results);
            //});

            //app.MapGet("/admin/ping", [Authorize(Roles = "Admin")] () =>
            //{
            //    return Results.Ok("pong");
            //});

            app.Run();
        }
    }
}
