using AIDashboard.Services;
namespace AIDashboard.Agents;

public interface ILLMProvider
{
    Task<string> GenerateSqlAsync(string userPrompt, string systemContext);
}