using Microsoft.AspNetCore.Mvc;
using ViskAnna.Gateway.Clients;

namespace ViskAnna.Gateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly CustomersServiceClient _customersClient;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(
            CustomersServiceClient customersClient,
            ILogger<CustomersController> logger)
        {
            _customersClient = customersClient;
            _logger = logger;
        }

        // GET: api/Customers/searchAndChunk
        [HttpGet("searchAndChunk")]
        public async Task<IActionResult> SearchAndChunk(
            [FromQuery] string? attribute = "",
            [FromQuery] string? searchText = "",
            [FromQuery] int page = 0)
        {
            try
            {
                var result = await _customersClient.SearchAndChunkAsync<object>(attribute, searchText, page);
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to search and chunk customers");
                return StatusCode(503, new { error = "Customer service unavailable" });
            }
        }

        // GET: api/Customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _customersClient.GetAllAsync<object>();
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to get all customers");
                return StatusCode(503, new { error = "Customer service unavailable" });
            }
        }

        // GET: api/Customers/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _customersClient.GetByIdAsync<object>(id);
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to get customer {Id}", id);
                return StatusCode(503, new { error = "Customer service unavailable" });
            }
        }

        // POST: api/Customers
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] object customer)
        {
            try
            {
                var result = await _customersClient.CreateAsync<object>(customer);
                return CreatedAtAction(nameof(GetById), new { id = 0 }, result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to create customer");
                return StatusCode(503, new { error = "Customer service unavailable" });
            }
        }

        // PUT: api/Customers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] object customer)
        {
            try
            {
                await _customersClient.UpdateAsync(id, customer);
                return NoContent();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to update customer {Id}", id);
                return StatusCode(503, new { error = "Customer service unavailable" });
            }
        }

        // DELETE: api/Customers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _customersClient.DeleteAsync(id);
                return NoContent();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to delete customer {Id}", id);
                return StatusCode(503, new { error = "Customer service unavailable" });
            }
        }
    }
}