using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

public class PredictorServiceClient
{
    private readonly HttpClient _client;

    public PredictorServiceClient(IHttpClientFactory factory)
    {
        // Name must match your registration in Program.cs
        _client = factory.CreateClient("PredictorServiceClient");
    }

    // Calls the predictor and returns the raw JSON as a JsonElement.

    public async Task<JsonElement?> GetPredictionAsync(string dateStr)
    {
        var response = await _client.GetAsync($"/predict?date_str={dateStr}");

        if (response.StatusCode == HttpStatusCode.BadRequest)
            return null;

        response.EnsureSuccessStatusCode();

        // Returns the data as a generic JsonElement
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    // Basic health check for the Docker container
    public async Task<bool> IsHealthyAsync()
    {
        try
        {
            var response = await _client.GetAsync("/health");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}