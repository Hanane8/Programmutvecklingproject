using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Webapp.Data;
using Webapp.Models;

namespace Webapp.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    // private static readonly string[] Summaries = new[]
    // {
    //     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    // };

    private readonly ILogger<WeatherForecastController> _logger;
    private readonly AppDbContext _db;

    public WeatherForecastController(ILogger<WeatherForecastController> logger, AppDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    // [HttpGet]
    // public IEnumerable<WeatherForecast> Get()
    // {
    //     return Enumerable.Range(1, 5).Select(index => new WeatherForecast
    //     {
    //         Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
    //         TemperatureC = Random.Shared.Next(-20, 55),
    //         // Summary = Summaries[Random.Shared.Next(Summaries.Length)]
    //         Summary = "Summary"
    //     })
    //     .ToArray();
    // }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WeatherForecast>>> GetAll()
        => await _db.WeatherForecasts
                    .OrderBy(w => w.Date)
                    .AsNoTracking()
                    .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WeatherForecast>> Get(int id)
        => await _db.WeatherForecasts.FindAsync(id) is { } wf ? wf : NotFound();

    [HttpPost]
    public async Task<ActionResult<WeatherForecast>> Create(WeatherForecast wf)
    {
        _db.WeatherForecasts.Add(wf);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = wf.Id }, wf);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, WeatherForecast wf)
    {
        if (id != wf.Id) return BadRequest();
        var exists = await _db.WeatherForecasts.AnyAsync(x => x.Id == id);
        if (!exists) return NotFound();
        _db.Entry(wf).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var wf = await _db.WeatherForecasts.FindAsync(id);
        if (wf is null) return NotFound();
        _db.Remove(wf);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
