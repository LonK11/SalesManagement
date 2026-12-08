using Shared.DTOs.Products;
using System.Net.Http;
using System.Net.Http.Json;

namespace DesktopApp.Services
{
    public class ProductApiService
    {
        private readonly HttpClient _httpClient;

        public ProductApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ProductDto>> GetAllAsync()
        {
            var result = await _httpClient.GetFromJsonAsync<List<ProductDto>>(
                "api/Products");

            return result ?? new List<ProductDto>();
        }
        public async Task<ProductDto?> CreateAsync(CreateProductDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Products", dto);

            await ApiResponseHandler.EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }
        public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Products/{id}", dto);

            await ApiResponseHandler.EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<ProductDto>();
        }
        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Products/{id}");
            await ApiResponseHandler.EnsureSuccessAsync(response);
        }
    }
}