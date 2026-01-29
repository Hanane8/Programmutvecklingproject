using System.Text.Json.Serialization;
namespace ExternalApi.Models;

public class RelatedTopics
{
    [JsonPropertyName("rising")]
    public List<TrendTopic>? Rising { get; set; }
    [JsonPropertyName("top")]
    public List<TrendTopic>? Top { get; set; }
}