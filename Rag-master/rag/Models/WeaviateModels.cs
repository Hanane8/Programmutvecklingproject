using System.Text.Json.Serialization;

namespace ViskAnna.Rag.Models
{
    public class WeaviateCreateClassRequest
    {
        [JsonPropertyName("class")]
        public string ClassName { get; set; } = string.Empty;

        [JsonPropertyName("vectorizer")]
        public string Vectorizer { get; set; } = "none";

        [JsonPropertyName("properties")]
        public List<WeaviateProperty> Properties { get; set; } = new();
    }

    public class WeaviateProperty
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("dataType")]
        public List<string> DataType { get; set; } = new();
    }

    public class WeaviateObject
    {
        [JsonPropertyName("class")]
        public string ClassName { get; set; } = string.Empty;

        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("properties")]
        public Dictionary<string, object> Properties { get; set; } = new();

        [JsonPropertyName("vector")]
        public List<double>? Vector { get; set; }
    }

    public class WeaviateGraphQLRequest
    {
        [JsonPropertyName("query")]
        public string Query { get; set; } = string.Empty;
    }

    public class WeaviateGraphQLResponse
    {
        [JsonPropertyName("data")]
        public WeaviateGraphQLData? Data { get; set; }

        [JsonPropertyName("errors")]
        public List<WeaviateError>? Errors { get; set; }
    }

    public class WeaviateGraphQLData
    {
        [JsonPropertyName("Get")]
        public Dictionary<string, List<WeaviateSearchResult>>? Get { get; set; }
    }

    public class WeaviateSearchResult
    {
        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("documentType")]
        public string DocumentType { get; set; } = string.Empty;

        [JsonPropertyName("metadata")]
        public string Metadata { get; set; } = string.Empty;

        [JsonPropertyName("_additional")]
        public WeaviateAdditional? Additional { get; set; }
    }

    public class WeaviateAdditional
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("distance")]
        public double? Distance { get; set; }

        [JsonPropertyName("certainty")]
        public double? Certainty { get; set; }
    }

    public class WeaviateError
    {
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
    }

    public class WeaviateSchemaResponse
    {
        [JsonPropertyName("classes")]
        public List<WeaviateClassInfo>? Classes { get; set; }
    }

    public class WeaviateClassInfo
    {
        [JsonPropertyName("class")]
        public string ClassName { get; set; } = string.Empty;
    }
}
