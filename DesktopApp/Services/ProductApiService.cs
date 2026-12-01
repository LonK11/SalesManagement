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
    }
}