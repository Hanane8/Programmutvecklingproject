using Microsoft.EntityFrameworkCore;
using Viskanna.Db.Data;
using ViskAnna.Rag.Clients;
using ViskAnna.Rag.BackgroundServices;
using ViskAnna.Rag.Data;
using ViskAnna.Rag.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Database configuration - WebappDb_group2_Dev (for both AppDbContext and CustomerDbContext)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration["DATABASE_CONNECTION_STRING"]
    ?? "Server=172.31.31.204,15433;Database=WebappDb_group2_Dev;User Id=group2;Password=gr0up2!Webapp#2025;TrustServerCertificate=true;";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<CustomerDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlServer(connectionString));

// HTTP clients configuration
var weaviateHost = builder.Configuration["Weaviate:Host"]
    ?? builder.Configuration["WEAVIATE_HOST"]
    ?? "http://172.31.31.41:8080";

builder.Services.AddHttpClient("WeaviateClient", client =>
{
    client.BaseAddress = new Uri(weaviateHost);
    client.Timeout = TimeSpan.FromMinutes(5);
});

var ollamaHost = builder.Configuration["Ollama:Host"]
    ?? builder.Configuration["OLLAMA_HOST"]
    ?? "http://localhost:11434";

builder.Services.AddHttpClient("OllamaClient", client =>
{
    client.BaseAddress = new Uri(ollamaHost);
    client.Timeout = TimeSpan.FromMinutes(10);
});

// Register services
builder.Services.AddSingleton<IWeaviateService, WeaviateService>();
builder.Services.AddScoped<IEmbeddingService, EmbeddingService>();
builder.Services.AddScoped<IDocumentIndexerService, DocumentIndexerService>();
builder.Services.AddScoped<IQueryClassifierService, QueryClassifierService>();
builder.Services.AddScoped<IStructuredQueryHandlerService, StructuredQueryHandlerService>();
builder.Services.AddScoped<IRagQueryService, RagQueryService>();
builder.Services.AddScoped<OllamaClient>();

// Background service for automatic indexing
var enableBackgroundIndexing = builder.Configuration.GetValue<bool>("Indexing:EnableBackground", true);
if (enableBackgroundIndexing)
{
    builder.Services.AddHostedService<IndexingBackgroundService>();
}

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();
app.UseAuthorization();
app.MapControllers();

// Health check endpoint at root
app.MapGet("/", () => Results.Ok(new { service = "ViskAnna.Rag", status = "running" }));

var port = builder.Configuration["RAG_SERVICE_PORT"] ?? "5002";
app.Run($"http://+:{port}");
