using Microsoft.AspNetCore.Mvc;
using AIDashboard.Services; 

namespace AIDashboard.Controllers;

// !!! This Class Wrapper was likely missing !!!
[ApiController]
[Route("api/[controller]")]
public class QueryController : ControllerBase
{
    private readonly SqlGenerationService _sqlGenerator;
    private readonly QueryExecutorService _executor;

    // The Constructor (Dependency Injection happens here)
    public QueryController(SqlGenerationService sqlGenerator, QueryExecutorService executor)
    {
        _sqlGenerator = sqlGenerator;
        _executor = executor;
    }

    // The Endpoint
    [HttpPost]
    public async Task<IActionResult> Ask([FromBody] QueryRequest request)
    {
        try
        {
            // 1. Generate SQL
            string generatedSql = await _sqlGenerator.GenerateSqlQuery(request.Text);

            // 2. Execute SQL
            var data = await _executor.ExecuteSafeAsync(generatedSql);

            // 3. Return Result
            return Ok(new 
            { 
                query = generatedSql, 
                results = data 
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}

// The Helper Class (DTO)
public class QueryRequest 
{ 
    public string Text { get; set; } 
}