namespace ElectricVManagement.Blazor2.BaoTDQ.Service
{
    using Microsoft.JSInterop;
    using System.Text.Json;

    public class AuthorizationService
    {
        private readonly IJSRuntime _js;

        public AuthorizationService(IJSRuntime js)
        {
            _js = js;
        }
        public async Task<bool> IsLoggedIn()
        {
            var token = await _js.InvokeAsync<string>("localStorage.getItem", "authToken");
            return !string.IsNullOrEmpty(token);
        }

        public async Task<string?> GetToken()
        {
            return await _js.InvokeAsync<string>("localStorage.getItem", "authToken");
        }
        public async Task<bool> HasPermission(string permission)
        {
            var permissionsJson = await _js.InvokeAsync<string>("localStorage.getItem", "permissions");
            if (string.IsNullOrEmpty(permissionsJson)) return false;

            var permissions = JsonSerializer.Deserialize<List<string>>(permissionsJson) ?? new List<string>();
            return permissions.Contains(permission);
        }
        public async Task Logout()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", "authToken");
            await _js.InvokeVoidAsync("localStorage.removeItem", "permissions");
        }

    }
}

