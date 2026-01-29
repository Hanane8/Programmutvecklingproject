using System.Text.Json;
using ExternalApi.Models;

namespace ExternalApi.Services;

public class SminkTrendService : ISminkTrendService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private const string BaseUrl = "https://serpapi.com/search";

    public SminkTrendService(IHttpClientFactory httpClientFactory, string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new ArgumentException("API key is required", nameof(apiKey));
        }

        _httpClient = httpClientFactory.CreateClient();
        _apiKey = apiKey;
    }

    public async Task<string> GetRelatedTopicsAsync()
    {
        var queryParams = new Dictionary<string, string>
        {
            { "engine", "google_trends" },
            { "q", "smink" },
            { "data_type", "RELATED_TOPICS" },
            { "date", "today 1-m" },
            { "geo", "SE" },
            { "api_key", _apiKey }
        };

        var queryString = string.Join("&", queryParams.Select(kvp => 
            $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));
        Console.WriteLine($"Request URL: {BaseUrl}?{queryString.Replace(_apiKey, "***HIDDEN***")}");

        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}?{queryString}");
            response.EnsureSuccessStatusCode();
            Console.WriteLine($"Response status: {response.StatusCode}");

            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Response preview: {content}...");
            var data = JsonSerializer.Deserialize<SerpApiResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (data?.RelatedTopics == null)
            {
                return "There are currently no trends found";
            }

            var topics = new List<string>();

            // Get top 5 topics (prioritize rising, then top)
            if (data.RelatedTopics.Rising != null)
            {
                Console.WriteLine($"Rising topics count: {data.RelatedTopics.Rising.Count}");
                topics.AddRange(data.RelatedTopics.Rising
                    .Take(5)
                    .Where(t => t.Topic != null)
                    .Select(t => t.Topic!.Title));
            }

            if (topics.Count < 5 && data.RelatedTopics.Top != null)
            {
                Console.WriteLine($"Top topics count: {data.RelatedTopics.Top.Count}");
                var remaining = 5 - topics.Count;
                topics.AddRange(data.RelatedTopics.Top
                    .Take(remaining)
                    .Where(t => t.Topic != null)
                    .Select(t => t.Topic!.Title));
            }

            if (topics.Count == 0)
            {
                return "The trending things currently is no trends found";
            }

            return $"The trending things currently is {string.Join(", ", topics)}";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching trends: {ex.Message}");
            throw;
        }
    }
}
