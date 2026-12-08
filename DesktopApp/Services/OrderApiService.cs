
using Shared.DTOs.Orders;
using System.Net.Http;
using System.Net.Http.Json;

namespace DesktopApp.Services
{
    public class OrderApiService
    {
        private readonly HttpClient _httpClient;

        public OrderApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<OrderDto>> GetAllAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<OrderDto>>(
                "api/Orders");

            return result ?? new List<OrderDto>();
        }

        public async Task<OrderDto?> CreateAsync(CreateOrderDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/Orders", dto);

            await ApiResponseHandler.EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<OrderDto>();
        }

        public async Task<OrderDto?> UpdateAsync(
            int id, UpdateOrderDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Orders/{id}", dto);

            await ApiResponseHandler.EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<OrderDto>();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync(
                $"api/Orders/{id}");

            await ApiResponseHandler.EnsureSuccessAsync(response);
        }
    }
}
