using System.Net.Http;
using System.Text.Json;

namespace DesktopApp.Services
{
    public static class ApiResponseHandler
    {
        public static async Task EnsureSuccessAsync(HttpResponseMessage response)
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
                    // Ответ сервера не является корректным JSON.
                }
            }

            throw new HttpRequestException(
                $"Ошибка {(int)response.StatusCode}: {errorMessage}",
                null,
                response.StatusCode);
        }
    }
}
