using Microsoft.AspNetCore.Mvc;
using ViskAnna.Gateway.Clients;
using ViskAnna.Gateway.Models;

namespace ViskAnna.Gateway.Controllers
{
    [ApiController]
    [Route("api/ollama")]
    public class GatewayOllamaController : ControllerBase
    {
        private readonly OllamaServiceClient _ollamaServiceClient;
        private readonly ILogger<GatewayOllamaController> _logger;

        public GatewayOllamaController(OllamaServiceClient ollamaServiceClient, ILogger<GatewayOllamaController> logger)
        {
            _ollamaServiceClient = ollamaServiceClient;
            _logger = logger;
        }

        [HttpGet("models")]
        public async Task<IActionResult> ListModels()
        {
            try
            {
                var models = await _ollamaServiceClient.ListModelsAsync();
                return Ok(models);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing models");
                return StatusCode(500, new { error = "Failed to list models" });
            }
        }

        [HttpPost("embed")]
        public async Task<IActionResult> Embed([FromBody] OllamaEmbedRequest request)
        {
            try
            {
                var result = await _ollamaServiceClient.EmbedAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating embeddings");
                return StatusCode(500, new { error = "Failed to generate embeddings" });
            }
        }

        [HttpPost("chat")]
        public async Task<IActionResult> Chat([FromBody] OllamaChatRequest request)
        {
            try
            {
                var result = await _ollamaServiceClient.ChatAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error chatting");
                return StatusCode(500, new { error = "Failed to chat with model" });
            }
        }
    }
}
