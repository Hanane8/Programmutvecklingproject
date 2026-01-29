using System.Net.Http.Json;
using ViskAnna.Rag.Models.Ollama;

namespace ViskAnna.Rag.Clients
{
    public class OllamaClient
    {
        private readonly HttpClient _client;
        private readonly ILogger<OllamaClient> _logger;

        public OllamaClient(IHttpClientFactory factory, ILogger<OllamaClient> logger)
        {
            _client = factory.CreateClient("OllamaClient");
            _logger = logger;
        }

        public async Task<OllamaModelsResponse> ListModelsAsync()
        {
            try
            {
                var response = await _client.GetAsync("/api/tags");
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<OllamaModelsResponse>();
                return result ?? new OllamaModelsResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing Ollama models");
                throw;
            }
        }

        public async Task<OllamaEmbedResponse> EmbedAsync(OllamaEmbedRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/embed", request);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<OllamaEmbedResponse>();
                return result ?? new OllamaEmbedResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting embeddings from Ollama");
                throw;
            }
        }

        public async Task<OllamaChatResponse> ChatAsync(OllamaChatRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/chat", request);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>();
                return result ?? new OllamaChatResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error chatting with Ollama");
                throw;
            }
        }
    }
}
