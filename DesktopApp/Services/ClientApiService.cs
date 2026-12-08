
using Shared.DTOs.Clients;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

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
            await EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<ClientDto>();
        }

        public async Task<ClientDto?> UpdateAsync(int id, UpdateClientDto dto)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Clients/{id}", dto);

            await EnsureSuccessAsync(response);

            return await response.Content.ReadFromJsonAsync<ClientDto>();
        }

        public async Task DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Clients/{id}");
            await EnsureSuccessAsync(response);
        }

        private static async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (response.IsSuccessStatusCode)
                return;

            string content = await response.Content.ReadAsStringAsync();
            string errorMessage = "Сервер отклонил запрос.";

            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    using var document = JsonDocument.Parse(content);
                    var root = document.RootElement;

                    if (root.TryGetProperty("errors", out var errors) &&
                        errors.ValueKind == JsonValueKind.Object)
                    {
                        var messages = new List<string>();

                        foreach (var property in errors.EnumerateObject())
                        {
                            if (property.Value.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var error in property.Value.EnumerateArray())
                                {
                                    messages.Add(error.GetString() ?? "");
                                }
                            }
                        }

                        if (messages.Count > 0)
                            errorMessage = string.Join("\n", messages);
                    }
                    else if (root.TryGetProperty("detail", out var detail))
                    {
                        errorMessage = detail.GetString() ?? errorMessage;
                    }
                    else if (root.TryGetProperty("message", out var message))
                    {
                        errorMessage = message.GetString() ?? errorMessage;
                    }
                    else if (root.TryGetProperty("title", out var title))
                    {
                        errorMessage = title.GetString() ?? errorMessage;
                    }
                }
                catch (JsonException)
                {
                    
                }
            }

            throw new HttpRequestException(
                $"Ошибка {(int)response.StatusCode}: {errorMessage}",
                null,
                response.StatusCode);
        }
    }
}
