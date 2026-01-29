using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
public class OrdersServiceClient
{
    private readonly HttpClient _client;

    public OrdersServiceClient(IHttpClientFactory factory)
    {
        _client = factory.CreateClient("OrdersServiceClient");
    }

    public async Task<T?> GetOrdersAsync<T>(int page, int pageSize)
    {
        var response = await _client.GetAsync($"/api/orders?page={page}&pageSize={pageSize}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>();
    }

    public async Task<object?> GetOrderAsync(int outorder)
    {
        var response = await _client.GetAsync($"/api/orders/{outorder}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<object>();
    }

    public async Task<object?> GetOrderRowsAsync(int outorder)
    {
        var response = await _client.GetAsync($"/api/orders/{outorder}/rows");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<object>();
    }
}