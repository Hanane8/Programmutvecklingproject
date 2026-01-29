using Microsoft.EntityFrameworkCore;
using Webapp;
using Webapp.Data;
using Webapp.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Optional: apply migrations & seed on startup (dev only or guarded)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Always ensure schema is up to date
    db.Database.Migrate();
    
    // Only seed in Development
    if (app.Environment.IsDevelopment())
    {
        if (!db.WeatherForecasts.Any())
        {
            db.WeatherForecasts.AddRange(
                Enumerable.Range(1, 5).Select(i => new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Today.AddDays(i)),
                    TemperatureC = Random.Shared.Next(-20, 55),
                    Summary = "Seeded"
                }));
            db.SaveChanges();
        }
    }
}

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

app.MapFallbackToFile("index.html");

app.Run();
