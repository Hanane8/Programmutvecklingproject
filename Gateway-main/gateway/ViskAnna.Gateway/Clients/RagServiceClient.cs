using System.Net.Http.Json;
using ViskAnna.Gateway.Models;

namespace ViskAnna.Gateway.Clients
{
    public class RagServiceClient
    {
        private readonly HttpClient _client;
        private readonly ILogger<RagServiceClient> _logger;

        public RagServiceClient(IHttpClientFactory factory, ILogger<RagServiceClient> logger)
        {
            _client = factory.CreateClient("RagServiceClient");
            _logger = logger;
        }

        public async Task<RagQueryResponse> QueryAsync(RagQueryRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/rag/query", request);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<RagQueryResponse>();
                return result ?? new RagQueryResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling RAG service for query");
                throw;
            }
        }

        public async Task<RagQueryResponse> ChatAsync(RagChatRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/rag/chat", request);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<RagQueryResponse>();
                return result ?? new RagQueryResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling RAG service for chat");
                throw;
            }
        }

        public async Task<IndexingResponse> IndexAsync(IndexingRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/rag/index", request);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<IndexingResponse>();
                return result ?? new IndexingResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling RAG service for indexing");
                throw;
            }
        }

        public async Task<IndexingStatus> GetIndexingStatusAsync()
        {
            try
            {
                var response = await _client.GetAsync("/api/rag/index/status");
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<IndexingStatus>();
                return result ?? new IndexingStatus();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling RAG service for indexing status");
                throw;
            }
        }

        public async Task<bool> IsHealthyAsync()
        {
            try
            {
                var response = await _client.GetAsync("/api/rag/health");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking RAG service health");
                return false;
            }
        }
    }
}
