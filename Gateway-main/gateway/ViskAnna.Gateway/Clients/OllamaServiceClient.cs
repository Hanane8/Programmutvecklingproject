using System.Net.Http.Json;
using ViskAnna.Gateway.Models;

namespace ViskAnna.Gateway.Clients
{
    /// <summary>
    /// Client for communicating with the ViskAnna.Ollama microservice
    /// </summary>
    public class OllamaServiceClient
    {
        private readonly HttpClient _client;
        private readonly ILogger<OllamaServiceClient> _logger;

        public OllamaServiceClient(IHttpClientFactory factory, ILogger<OllamaServiceClient> logger)
        {
            _client = factory.CreateClient("OllamaServiceClient");
            _logger = logger;
        }

        public async Task<OllamaModelsResponse> ListModelsAsync()
        {
            try
            {
                var response = await _client.GetAsync("/api/ollama/models");
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<OllamaModelsResponse>();
                return result ?? new OllamaModelsResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Ollama service to list models");
                throw;
            }
        }

        public async Task<OllamaEmbedResponse> EmbedAsync(OllamaEmbedRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/ollama/embed", request);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<OllamaEmbedResponse>();
                return result ?? new OllamaEmbedResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Ollama service for embeddings");
                throw;
            }
        }

        public async Task<OllamaChatResponse> ChatAsync(OllamaChatRequest request)
        {
            try
            {
                var response = await _client.PostAsJsonAsync("/api/ollama/chat", request);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>();
                return result ?? new OllamaChatResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Ollama service for chat");
                throw;
            }
        }
    }
}
