using System.Text.Json.Serialization;
namespace ExternalApi.Models;

public class TrendTopic
{
    [JsonPropertyName("topic")]
    public TopicInfo? Topic { get; set; }  // Matches the nested "topic" object
}

public class TopicInfo
{
    [JsonPropertyName("title")]
    public string Title { get; set; }  // This is where the name actually is
}