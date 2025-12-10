using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Abstractions.Auth
{
    public class RegisterResult
    {
        public bool Succeeded { get; set; }
        public string[] Errors { get; set; } = Array.Empty<string>();
    }

    public interface IAuthService
    {
        Task<bool> LoginAsync(string userName, string password, bool rememberMe, CancellationToken ct = default);
        Task LogoutAsync(CancellationToken ct = default);
        Task<RegisterResult> RegisterAsync(string email, string password, bool autoLogin, CancellationToken ct = default);
    }
}
