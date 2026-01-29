using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
public class TrendServiceClient
{
    private readonly HttpClient _client;

    public TrendServiceClient(IHttpClientFactory factory)
    {
        _client = factory.CreateClient("TrendServiceClient");
    }

    public async Task<T?> GetTrendsAsync<T>()
    {
        var response = await _client.GetAsync($"/api/trends/related");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) {
        return default;}
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }
}