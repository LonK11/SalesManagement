
using Shared.DTOs.Clients;
using System.Net.Http;
using System.Net.Http.Json;

namespace DesktopApp.Services
{
    public class ClientApiService
    {
        private readonly HttpClient _httpClient;

        public ClientApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ClientDto>> GetAllAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<ClientDto>>(
                "api/Clients");

            return result ?? new List<ClientDto>();
        }

        public async Task<ClientDto?> CreateAsync(CreateClientDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Clients", dto);
            await ApiResponseHandler.EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<ClientDto>();
        }

        public async Task<ClientDto?> UpdateAsync(int id, UpdateClientDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Clients/{id}", dto);

            await ApiResponseHandler.EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<ClientDto>();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Clients/{id}");
            await ApiResponseHandler.EnsureSuccessAsync(response);
        }
    }
}
