using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using System.Security.Claims;

namespace ShanuraPortal.Web.Auth
{
    public class SimpleAuthStateProvider : AuthenticationStateProvider
    {
        private readonly ProtectedLocalStorage _localStorage;
        private readonly IConfiguration _config;
        private ClaimsPrincipal _anonymous = new(new ClaimsIdentity());

        public SimpleAuthStateProvider(ProtectedLocalStorage localStorage, IConfiguration config)
        {
            _localStorage = localStorage;
            _config = config;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var userSession = await _localStorage.GetAsync<string>("admin_session");
                if (userSession.Success && userSession.Value == "active")
                {
                    var claims = new[] { new Claim(ClaimTypes.Name, "Admin"), new Claim(ClaimTypes.Role, "Admin") };
                    var identity = new ClaimsIdentity(claims, "CustomAuth");
                    return new AuthenticationState(new ClaimsPrincipal(identity));
                }
            }
            catch { }

            return new AuthenticationState(_anonymous);
        }

        public async Task<bool> LoginAsync(string password)
        {
            var correctPassword = _config["AdminPassword"] ?? "admin123";
            if (password == correctPassword)
            {
                await _localStorage.SetAsync("admin_session", "active");
                var claims = new[] { new Claim(ClaimTypes.Name, "Admin"), new Claim(ClaimTypes.Role, "Admin") };
                var identity = new ClaimsIdentity(claims, "CustomAuth");
                NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity))));
                return true;
            }
            return false;
        }

        public async Task LogoutAsync()
        {
            await _localStorage.DeleteAsync("admin_session");
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
        }
    }
}
