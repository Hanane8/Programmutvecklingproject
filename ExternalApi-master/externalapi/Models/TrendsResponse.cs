using System.Text.Json.Serialization;
namespace ExternalApi.Models;

public class TrendsResponse
{
    public bool Success { get; set; }
    public string? Data { get; set; }
    public string? Error { get; set; }
    public DateTime Timestamp { get; set; }
}