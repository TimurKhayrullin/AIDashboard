using AIDashboard.Services;
using AIDashboard.Agents;
using AIDashboard.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add Services
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()   // Allow localhost:5000, localhost:5001, etc.
              .AllowAnyMethod()   // Allow GET, POST, PUT, OPTIONS
              .AllowAnyHeader();  // Allow Content-Type: application/json
    });
});

// Connect DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

// Dependency Injection
// Option A: OpenAI
builder.Services.AddScoped<ILLMProvider, OpenAILLMProvider>();
// Option B: Gemini
//builder.Services.AddScoped<ILLMProvider, GeminiLLMProvider>(); 
builder.Services.AddScoped<SchemaService>();
builder.Services.AddScoped<SqlGenerationService>();
builder.Services.AddScoped<QueryExecutorService>();

var app = builder.Build();

app.UseCors();
app.MapControllers();
app.Run();