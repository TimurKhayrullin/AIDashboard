using System.Text;
using System.Text.Json;
using AIDashboard.Services;
namespace AIDashboard.Agents;
public class GeminiLLMProvider : ILLMProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public GeminiLLMProvider(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["LLM:Gemini:ApiKey"]; 
        // Example model: "gemini-1.5-flash"
        _model = config["LLM:Gemini:Model"] ?? "gemini-1.5-flash";
    }

    public async Task<string> GenerateSqlAsync(string userPrompt, string systemContext)
    {
        // Gemini API URL structure
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

        var requestBody = new
        {
            // System instructions guide the model behavior (the schema goes here)
            system_instruction = new 
            {
                parts = new[] { new { text = systemContext } }
            },
            contents = new[]
            {
                new 
                {
                    role = "user",
                    parts = new[] { new { text = userPrompt } }
                }
            },
            generationConfig = new
            {
                temperature = 0.0 // Ensure deterministic SQL
            }
        };

        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync(url, content);
        
        response.EnsureSuccessStatusCode();

        var jsonResponse = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(jsonResponse);

        // Extract content from: candidates[0].content.parts[0].text
        return doc.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString();
    }
}