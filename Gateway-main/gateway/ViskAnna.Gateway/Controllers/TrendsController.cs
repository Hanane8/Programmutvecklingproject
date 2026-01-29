using Microsoft.AspNetCore.Mvc;
using ViskAnna.Gateway.Clients;

[Route("api/trends")]
[ApiController]
public class TrendController : ControllerBase
{
    private readonly TrendServiceClient _trend;

    public TrendController(TrendServiceClient trend)
    {
        _trend = trend;
    }

    [HttpGet]
    public async Task<IActionResult> GetTrends()
    {
        var result = await _trend.GetTrendsAsync<object>();
        return Ok(result);
    }

    [HttpGet("health")]
    public IActionResult HealthCheck()
    {
        return Ok(new { 
            status = "Healthy", 
            timestamp = DateTime.UtcNow,
            service = "TrendService" 
        });
    }
}