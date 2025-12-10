namespace MyApp.Web.Auth
{
    using Microsoft.AspNetCore.Identity;
    using MyApp.Abstractions.Auth;
    using MyApp.Infrastructure.Identity; 

    public class WebIdentityAuthService : IAuthService
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public WebIdentityAuthService(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        public async Task<bool> LoginAsync(string userName, string password, bool rememberMe, CancellationToken ct = default)
        {
            var result = await _signInManager.PasswordSignInAsync(
                userName,
                password,
                rememberMe,
                lockoutOnFailure: false);

            return result.Succeeded;
        }

        public async Task LogoutAsync(CancellationToken ct = default)
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<RegisterResult> RegisterAsync(string email, string password, bool autoLogin, CancellationToken ct = default)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email
            };

            var identityResult = await _userManager.CreateAsync(user, password);

            if (!identityResult.Succeeded)
            {
                return new RegisterResult
                {
                    Succeeded = false,
                    Errors = identityResult.Errors.Select(e => e.Description).ToArray()
                };
            }

            if (autoLogin)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
            }

            return new RegisterResult { Succeeded = true };
        }
    }

}
