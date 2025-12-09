// Services/SqlGenerationService.cs
using AIDashboard.Data;
using AIDashboard.Agents;
namespace AIDashboard.Services;

public class SqlGenerationService
{
    private readonly ILLMProvider _llmProvider;
    private readonly SchemaService _schemaService;

    public SqlGenerationService(ILLMProvider llmProvider, SchemaService schemaService)
    {
        _llmProvider = llmProvider;
        _schemaService = schemaService;
    }

    public async Task<string> GenerateSqlQuery(string userPrompt)
    {
        // 1. Get ONLY the metadata
        var safeSchema = _schemaService.GetSchemaDefinition();

        // 2. Build the prompt
        var systemPrompt = $@"
            You are a SQL generator. 
            You have access to the following database schema:
            {safeSchema}
            
            Rules:
            1. Generate standard PostgreSQL syntax.
            2. Do not explain the query. Return ONLY the SQL string.
            3. Do not assume any data values exist (ids, names) unless provided in the prompt.
        ";

        // 3. Ask the LLM (The LLM sees the schema, but NO data rows)
        var sql = await _llmProvider.GenerateSqlAsync(userPrompt, systemPrompt);
        
        return CleanSql(sql);
    }

    private string CleanSql(string sql) 
    {
        return sql.Replace("```sql", "").Replace("```", "").Trim();
    }
}