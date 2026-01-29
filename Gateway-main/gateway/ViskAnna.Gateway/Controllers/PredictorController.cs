using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;

[Route("api/predictions")]
[ApiController]
public class PredictorController : ControllerBase
{
    private readonly PredictorServiceClient _predictor;

    public PredictorController(PredictorServiceClient predictor)
    {
        _predictor = predictor;
    }

    /// GET /api/predictions?date=2025-12-30
    [HttpGet]
    public async Task<IActionResult> GetPrediction([FromQuery] string date)
    {
        if (string.IsNullOrEmpty(date))
        {
            return BadRequest("Date parameter is required (format: YYYY-MM-DD).");
        }

        var result = await _predictor.GetPredictionAsync(date);

        if (result == null)
        {
            return BadRequest("Invalid date format or error from prediction engine.");
        }

        return Ok(result);
    }

    /// GET /api/predictions/health
    /// Checks if the Python API and data file are healthy
    [HttpGet("health")]
    public async Task<IActionResult> GetHealth()
    {
        var isHealthy = await _predictor.IsHealthyAsync();
        
        if (!isHealthy)
        {
            return StatusCode(503, "Prediction service is unavailable or unhealthy.");
        }

        return Ok(new { status = "Service is reachable" });
    }
}