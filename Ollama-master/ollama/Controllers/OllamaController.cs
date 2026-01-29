using Microsoft.AspNetCore.Mvc;
using ViskAnna.Ollama.Clients;
using ViskAnna.Ollama.Models;

namespace ViskAnna.Ollama.Controllers
{
    [ApiController]
    [Route("api/ollama")]
    public class OllamaController : ControllerBase
    {
        private readonly OllamaClient _ollamaClient;
        private readonly ILogger<OllamaController> _logger;

        public OllamaController(OllamaClient ollamaClient, ILogger<OllamaController> logger)
        {
            _ollamaClient = ollamaClient;
            _logger = logger;
        }

        [HttpGet("models")]
        public async Task<IActionResult> ListModels()
        {
            try
            {
                var models = await _ollamaClient.ListModelsAsync();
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
                var result = await _ollamaClient.EmbedAsync(request);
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
                var result = await _ollamaClient.ChatAsync(request);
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
