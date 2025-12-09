// Services/QueryExecutorService.cs
using Dapper;
using Microsoft.EntityFrameworkCore;
using AIDashboard.Data;

namespace AIDashboard.Services;
public class QueryExecutorService
{
    private readonly AppDbContext _dbContext;

    public QueryExecutorService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<dynamic>> ExecuteSafeAsync(string sqlQuery)
    {
        // SECURITY GATE: Final check before touching the DB
        if (IsDestructive(sqlQuery)) 
            throw new InvalidOperationException("Query denied: Read-only access allowed.");

        // Execute using Dapper for speed and dynamic mapping
        var connection = _dbContext.Database.GetDbConnection();
        return await connection.QueryAsync(sqlQuery);
    }

    private bool IsDestructive(string sql)
    {
        var forbidden = new[] { "DROP", "DELETE", "UPDATE", "ALTER", "TRUNCATE", "INSERT" };
        return forbidden.Any(f => sql.ToUpper().Contains(f));
    }
}