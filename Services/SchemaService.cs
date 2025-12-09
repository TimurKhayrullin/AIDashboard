// Services/SchemaService.cs
using AIDashboard.Data; // <--- ADD THIS
namespace AIDashboard.Services; // matches your folder structure

using System.Text;
using Microsoft.EntityFrameworkCore;
public class SchemaService
{
    private readonly AppDbContext _dbContext;

    public SchemaService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public string GetSchemaDefinition()
    {
        var sb = new StringBuilder();
        
        // We use EF Core's metadata model, NOT the actual data
        var entityType = _dbContext.Model.FindEntityType(typeof(DeviceInventory));
        
        sb.AppendLine($"Table: {entityType.GetTableName()}");
        foreach (var property in entityType.GetProperties())
        {
            // getting the column name and type (e.g., "device_name (string)")
            sb.AppendLine($" - {property.GetColumnName()} ({property.ClrType.Name})");
        }
        
        // SAFETY RULE: Explicitly add allowed values for Enum-like columns
        // This prevents the LLM from hallucinating status codes.
        sb.AppendLine("NOTE: 'intune_status' values are only: 'Healthy', 'Warning', 'Error', 'Disconnected'");
        
        return sb.ToString();
    }
}