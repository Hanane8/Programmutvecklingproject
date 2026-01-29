using System.Text;
using System.Text.Json;

public class CampaignServiceClient
{
    private readonly HttpClient _client;
    private readonly ILogger<CampaignServiceClient> _logger;

    public CampaignServiceClient(
        IHttpClientFactory factory,
        ILogger<CampaignServiceClient> logger)
    {
        _client = factory.CreateClient("CampaignServiceClient");
        _logger = logger;
    }

    public async Task<T?> GetCampaignsAsync<T>()
    {
        var response = await _client.GetAsync("/api/campaign");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<T?> GetCampaignsAmountAsync<T>(int amount)
    {
        var response = await _client.GetAsync($"/api/campaign/amount?amount={amount}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<T?> GetCampaignsPagedAsync<T>(int pageNumber, int pageSize)
    {
        var response = await _client.GetAsync($"/api/campaign/page?pageNumber={pageNumber}&pageSize={pageSize}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<T?> GetCampaignByIdAsync<T>(int id)
    {
        var response = await _client.GetAsync($"/api/campaign/{id}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<T?> CreateCampaignAsync<T>(object campaign)
    {
        var json = JsonSerializer.Serialize(campaign);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/api/campaign", content);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task UpdateCampaignAsync(int id, object campaign)
    {
        var json = JsonSerializer.Serialize(campaign);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PutAsync($"/api/campaign/{id}", content);
        response.EnsureSuccessStatusCode();
    }
}

