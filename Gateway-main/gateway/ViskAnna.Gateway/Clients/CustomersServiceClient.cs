using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace ViskAnna.Gateway.Clients
{
    public class CustomersServiceClient
    {
        private readonly HttpClient _client;
        private readonly ILogger<CustomersServiceClient> _logger;

        public CustomersServiceClient(
            IHttpClientFactory httpClientFactory, 
            ILogger<CustomersServiceClient> logger)
        {
            _client = httpClientFactory.CreateClient("CustomersServiceClient");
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
                    $"/api/customers/searchAndChunk{queryString}", 
                    cancellationToken);

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching and chunking customers with attribute: {Attribute}, searchText: {SearchText}, page: {Page}", 
                    attribute, searchText, page);
                throw;
            }
        }

        public async Task<T?> GetAllAsync<T>(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.GetAsync("/api/customers", cancellationToken);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all customers");
                throw;
            }
        }

        public async Task<T?> GetByIdAsync<T>(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.GetAsync($"/api/customers/{id}", cancellationToken);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer with id: {Id}", id);
                throw;
            }
        }

        public async Task<T?> CreateAsync<T>(object customer, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/customers", customer, cancellationToken);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, object customer, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.PutAsJsonAsync($"/api/customers/{id}", customer, cancellationToken);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer with id: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _client.DeleteAsync($"/api/customers/{id}", cancellationToken);
                response.EnsureSuccessStatusCode();
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting customer with id: {Id}", id);
                throw;
            }
        }
    }
}