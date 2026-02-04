using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace ChatAgent.Api.Services;

public class OllamaChatService
{
    private readonly HttpClient _http;

    public OllamaChatService(HttpClient http)
    {
        _http = http;
    }

    public async Task<string> AskAsync(string prompt)
    {
        var payload = new
        {
            model = "llama3",
            prompt = prompt,
            stream = false
        };

        var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _http.PostAsync(
            "http://localhost:11434/api/generate",
            content
        );

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }
}