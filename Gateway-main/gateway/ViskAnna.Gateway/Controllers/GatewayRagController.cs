using Microsoft.AspNetCore.Mvc;
using ViskAnna.Gateway.Clients;
using ViskAnna.Gateway.Models;

namespace ViskAnna.Gateway.Controllers
{
    [ApiController]
    [Route("api/rag")]
    public class GatewayRagController : ControllerBase
    {
        private readonly RagServiceClient _ragClient;
        private readonly ILogger<GatewayRagController> _logger;

        public GatewayRagController(RagServiceClient ragClient, ILogger<GatewayRagController> logger)
        {
            _ragClient = ragClient;
            _logger = logger;
        }

        [HttpPost("query")]
        public async Task<ActionResult<RagQueryResponse>> Query([FromBody] RagQueryRequest request)
        {
            try
            {
                var response = await _ragClient.QueryAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error proxying RAG query request");
                return StatusCode(500, new { error = "Error processing RAG query" });
            }
        }

        [HttpPost("chat")]
        public async Task<ActionResult<RagQueryResponse>> Chat([FromBody] RagChatRequest request)
        {
            try
            {
                var response = await _ragClient.ChatAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error proxying RAG chat request");
                return StatusCode(500, new { error = "Error processing RAG chat" });
            }
        }

        [HttpPost("index")]
        public async Task<ActionResult<IndexingResponse>> Index([FromBody] IndexingRequest request)
        {
            try
            {
                var response = await _ragClient.IndexAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error proxying RAG index request");
                return StatusCode(500, new { error = "Error processing indexing request" });
            }
        }

        [HttpGet("index/status")]
        public async Task<ActionResult<IndexingStatus>> GetIndexingStatus()
        {
            try
            {
                var status = await _ragClient.GetIndexingStatusAsync();
                return Ok(status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error proxying RAG status request");
                return StatusCode(500, new { error = "Error getting indexing status" });
            }
        }

        [HttpGet("health")]
        public async Task<ActionResult> Health()
        {
            try
            {
                var isHealthy = await _ragClient.IsHealthyAsync();
                if (isHealthy)
                {
                    return Ok(new { status = "healthy" });
                }
                return StatusCode(503, new { status = "unhealthy" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking RAG health");
                return StatusCode(503, new { status = "unhealthy", error = ex.Message });
            }
        }
    }
}
