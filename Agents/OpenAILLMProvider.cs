using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;
using AIDashboard.Services;
namespace AIDashboard.Agents;

public class OpenAILLMProvider : ILLMProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public OpenAILLMProvider(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["LLM:OpenAI:ApiKey"];
        _model = config["LLM:OpenAI:Model"] ?? "gpt-3.5-turbo";
    }

    public async Task<string> GenerateSqlAsync(string userPrompt, string systemContext)
    {
        var requestBody = new
        {
            model = _model,
            temperature = 0, // strictness is key for code generation
            messages = new[]
            {
                new { role = "system", content = systemContext },
                new { role = "user", content = userPrompt }
            }
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

        var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
        response.EnsureSuccessStatusCode();

        var jsonResponse = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(jsonResponse);
        
        // Extract content from: choices[0].message.content
        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();
    }
}