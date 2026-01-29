using Microsoft.AspNetCore.Mvc;
using ViskAnna.Gateway.Models;
using ViskAnna.Gateway.Clients;

namespace ViskAnna.Gateway.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class AiController : ControllerBase
    {
        private readonly AiClient _aiClient;
        public AiController(AiClient aiClient)
        {
            _aiClient = aiClient;
        }
        //exempel
        [HttpPost("query")]
        public async Task<IActionResult> QueryAi([FromBody] AiRequest request)
        {
            var result = await _aiClient.QueryAsync(request);
            return Ok(result);
        }        
    }
}