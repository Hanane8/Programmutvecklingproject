using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using ViskAnna.Gateway.Models;

namespace ViskAnna.Gateway.Clients
{
    public class AiClient
    {
        private readonly HttpClient _client;

        public AiClient(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("AiClient");
        }

        public async Task<string> QueryAsync(AiRequest request)
        {
            var response = await _client.PostAsJsonAsync("/query", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}