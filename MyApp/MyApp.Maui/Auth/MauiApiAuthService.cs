using MyApp.Abstractions.Auth;
using System.Net.Http.Json;

namespace MyApp.Auth
{


    public class MauiApiAuthService : IAuthService
    {
        private readonly HttpClient _httpClient;

        public MauiApiAuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<bool> LoginAsync(string userName, string password, bool rememberMe, CancellationToken ct = default)
        {
            // Placeholder – later this will call your backend API
            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", new
            {
                userName,
                password
            }, ct);

            if (!response.IsSuccessStatusCode)
                return false;

            // TODO: extract token and store securely
            return true;
        }

        public Task LogoutAsync(CancellationToken ct = default)
        {
            // TODO: clear token/store, etc.
            return Task.CompletedTask;
        }

        public Task<RegisterResult> RegisterAsync(string email, string password, bool autoLogin, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }

}
