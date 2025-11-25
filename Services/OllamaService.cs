using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using DesktopAIChat.Interfaces;

namespace DesktopAIChat.Services;

public class OllamaService : IOllamaService
{
    private readonly HttpClient _client;
    private string model = "phi3";

    public OllamaService()
    {
        _client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:11434")
        };
    }

    public async Task<string> AskAsync(string prompt)
    {
        var request = new
        {
            model = model,
            prompt = prompt,
            stream = false
        };

        var response = await _client.PostAsJsonAsync("/api/generate", request);
        var json = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("response").GetString();
    }
}