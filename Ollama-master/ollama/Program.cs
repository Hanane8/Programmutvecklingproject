var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configure HttpClient for Ollama runtime
builder.Services.AddHttpClient("OllamaClient", client =>
{
    var host = builder.Configuration["OLLAMA_HOST"] ?? "http://localhost:11434";
    client.BaseAddress = new Uri(host);
});

builder.Services.AddScoped<ViskAnna.Ollama.Clients.OllamaClient>();

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

var port = builder.Configuration["OLLAMA_SERVICE_PORT"] ?? "5001";
Console.WriteLine($"ViskAnna.Ollama service listening on port {port}");

app.Run();
