using System.Text.Json.Serialization;
namespace ExternalApi.Models;

public class SerpApiResponse
{
    [JsonPropertyName("related_topics")]
    public RelatedTopics? RelatedTopics { get; set; }
}