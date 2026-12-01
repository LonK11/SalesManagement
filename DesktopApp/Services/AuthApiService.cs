using Shared.DTOs.Auth;
using System.Net.Http;
using System.Net.Http.Json;

namespace DesktopApp.Services
{
    public class AuthApiService
    {
        private readonly HttpClient _httpClient;

        public AuthApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/Auth/login",
                dto);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        }
    }
}
