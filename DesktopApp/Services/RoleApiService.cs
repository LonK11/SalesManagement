using Shared.DTOs.Roles;
using System.Net.Http;
using System.Net.Http.Json;

namespace DesktopApp.Services
{
    public class RoleApiService
    {
        private readonly HttpClient _httpClient;

        public RoleApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<RoleDto>> GetAllAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<RoleDto>>(
                "api/Roles");

            return result ?? new List<RoleDto>();
        }
    }
}
