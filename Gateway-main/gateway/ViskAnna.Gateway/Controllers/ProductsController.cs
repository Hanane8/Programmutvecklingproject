using Microsoft.AspNetCore.Mvc;
using ViskAnna.Gateway.Clients;

namespace ViskAnna.Gateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductsServiceClient _productsClient;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            ProductsServiceClient productsClient,
            ILogger<ProductsController> logger)
        {
            _productsClient = productsClient;
            _logger = logger;
        }

        // GET: api/Products/searchAndChunk
        [HttpGet("searchAndChunk")]
        public async Task<IActionResult> SearchAndChunk(
            [FromQuery] string? attribute = "",
            [FromQuery] string? searchText = "",
            [FromQuery] int page = 0)
        {
            try
            {
                var result = await _productsClient.SearchAndChunkAsync<object>(attribute, searchText, page);
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to search and chunk products");
                return StatusCode(503, new { error = "Product service unavailable" });
            }
        }

        // GET: api/Products
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _productsClient.GetAllAsync<object>();
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to get all products");
                return StatusCode(503, new { error = "Product service unavailable" });
            }
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _productsClient.GetByIdAsync<object>(id);
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to get product {Id}", id);
                return StatusCode(503, new { error = "Product service unavailable" });
            }
        }

        // POST: api/Products
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] object product)
        {
            try
            {
                var result = await _productsClient.CreateAsync<object>(product);
                return CreatedAtAction(nameof(GetById), new { id = 0 }, result);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to create product");
                return StatusCode(503, new { error = "Product service unavailable" });
            }
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] object product)
        {
            try
            {
                await _productsClient.UpdateAsync(id, product);
                return NoContent();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to update product {Id}", id);
                return StatusCode(503, new { error = "Product service unavailable" });
            }
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _productsClient.DeleteAsync(id);
                return NoContent();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to delete product {Id}", id);
                return StatusCode(503, new { error = "Product service unavailable" });
            }
        }
    }
}