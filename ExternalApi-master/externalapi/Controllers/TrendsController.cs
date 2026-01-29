using Microsoft.AspNetCore.Mvc;
using ExternalApi.Models;
using ExternalApi.Services;

namespace ExternalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrendsController : ControllerBase
{
    private readonly ISminkTrendService _trendService;
    private readonly ILogger<TrendsController> _logger;

    public TrendsController(ISminkTrendService trendService, ILogger<TrendsController> logger)
    {
        _trendService = trendService;
        _logger = logger;
    }

    [HttpGet("related")]
    [ProducesResponseType(typeof(TrendsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(TrendsResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TrendsResponse>> GetRelatedTopics()
    {
        try
        {
            var result = await _trendService.GetRelatedTopicsAsync();
            
            return Ok(new TrendsResponse
            {
                Success = true,
                Data = result,
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching trends");
            
            return StatusCode(500, new TrendsResponse
            {
                Success = false,
                Error = "Failed to fetch trends",
                Timestamp = DateTime.UtcNow
            });
        }
    }
}
