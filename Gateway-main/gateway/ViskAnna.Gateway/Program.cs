using ViskAnna.Gateway.Clients;
using ViskAnna.Gateway.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// Add controllers
builder.Services.AddControllers();

builder.Services.AddOpenApi();

// Add HTTP clients
builder.Services.AddHttpClient("AiClient", client =>
{
    var host = builder.Configuration["AI_HOST"] ?? "http://localhost:5001";
    client.BaseAddress = new Uri(host);
});
builder.Services.AddScoped<AiClient>();

builder.Services.AddHttpClient("OllamaServiceClient", client =>
{
    var host = builder.Configuration["OLLAMA_SERVICE_HOST"] ?? "http://localhost:5001";
    client.BaseAddress = new Uri(host);
});
builder.Services.AddScoped<OllamaServiceClient>();

builder.Services.AddHttpClient("CustomersServiceClient", client =>
{
    var host = builder.Configuration["CUSTOMERS_SERVICE_HOST"] ?? "http://customer:8080";
    client.BaseAddress = new Uri(host);
});
builder.Services.AddScoped<CustomersServiceClient>();

builder.Services.AddHttpClient("TrendServiceClient", client =>
{
    var host = builder.Configuration["TREND_SERVICE_HOST"] ?? "http://trend:8080";
    client.BaseAddress = new Uri(host);
});
builder.Services.AddScoped<TrendServiceClient>();

builder.Services.AddHttpClient("ProductsServiceClient", client =>
{
    var host = builder.Configuration["PRODUCTS_SERVICE_HOST"] ?? "http://product:8080";
    client.BaseAddress = new Uri(host);
});
builder.Services.AddScoped<ProductsServiceClient>();

builder.Services.AddHttpClient("RagServiceClient", client =>
{
    var host = builder.Configuration["RAG_SERVICE_HOST"] ?? "http://localhost:5002";
    client.BaseAddress = new Uri(host);
    client.Timeout = TimeSpan.FromMinutes(5);
});
builder.Services.AddScoped<RagServiceClient>();

builder.Services.AddHttpClient("PredictorServiceClient", client =>
{
    var host = builder.Configuration["PREDICTOR_SERVICE_HOST"] ?? "http://predictor:8000";
    client.BaseAddress = new Uri(host);
    client.Timeout = TimeSpan.FromMinutes(5);
});
builder.Services.AddScoped<PredictorServiceClient>();

builder.Services.AddHttpClient("OrdersServiceClient", client =>
{
    var host = builder.Configuration["ORDERS_SERVICE_HOST"] ?? "http://order:8080";
    client.BaseAddress = new Uri(host);
});
builder.Services.AddScoped<OrdersServiceClient>();

builder.Services.AddHttpClient("CampaignServiceClient", client =>
{
    var host = builder.Configuration["CAMPAIGN_SERVICE_HOST"] ?? "http://campaign:8080";
    client.BaseAddress = new Uri(host);
});
builder.Services.AddScoped<CampaignServiceClient>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors("AllowAll");


app.UseHttpsRedirection();


app.UseAuthorization();


app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
// Start app
Console.WriteLine("Gateway listening on port 5000");
app.Run("http://0.0.0.0:5000");