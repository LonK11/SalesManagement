using Shared.DTOs.Cashiers;
using System.Net.Http;
using System.Net.Http.Json;


namespace DesktopApp.Services
{
    public class CashierApiService
    {
        private readonly HttpClient _httpClient;

        public CashierApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<CashierDto>> GetAllAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<CashierDto>>("api/Cashiers");
            return result ?? new List<CashierDto>();
        }

        public async Task<CashierDto?> CreateAsync(CreateCashierDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Cashiers", dto);
            await ApiResponseHandler.EnsureSuccessAsync(response);
            return await response.Content.ReadFromJsonAsync<CashierDto>();
        }

        public async Task<CashierDto?> UpdateAsync(int id, UpdateCashierDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Cashiers/{id}", dto);
            await ApiResponseHandler.EnsureSuccessAsync(response);
            return await response.Content.ReadFromJsonAsync<CashierDto>();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Cashiers/{id}");
            await ApiResponseHandler.EnsureSuccessAsync(response);
        }
    }
}