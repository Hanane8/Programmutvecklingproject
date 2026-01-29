using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace ViskAnna.Gateway.Clients
{
    public class ProductsServiceClient
    {
        private readonly HttpClient _client;
        private readonly ILogger<ProductsServiceClient> _logger;

        public ProductsServiceClient(
            IHttpClientFactory httpClientFactory, 
            ILogger<ProductsServiceClient> logger)
        {
            _client = httpClientFactory.CreateClient("ProductsServiceClient");
            _logger = logger;
        }

        public async Task<T?> SearchAndChunkAsync<T>(
            string attribute, 
            string searchText, 
            int page = 0, 
            CancellationToken cancellationToken = default)
        {
            try
            {
                var queryString = $"?attribute={Uri.EscapeDataString(attribute)}&searchText={Uri.EscapeDataString(searchText)}&page={page}";
                var response = await _client.GetAsync(
                    $"/api/products/searchAndChunk{queryString}", 
                    cancellationToken);

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching and chunking products with attribute: {Attribute}, searchText: {SearchText}, page: {Page}", 
                    attribute, searchText, page);
                throw;
            }
        }

        public async Task<T?> GetAllAsync<T>(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.GetAsync("/api/products", cancellationToken);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all products");
                throw;
            }
        }

        public async Task<T?> GetByIdAsync<T>(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.GetAsync($"/api/products/{id}", cancellationToken);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product with id: {Id}", id);
                throw;
            }
        }

        public async Task<T?> CreateAsync<T>(object product, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/products", product, cancellationToken);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, object product, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.PutAsJsonAsync($"/api/products/{id}", product, cancellationToken);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product with id: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.DeleteAsync($"/api/products/{id}", cancellationToken);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product with id: {Id}", id);
                throw;
            }
        }
    }
}