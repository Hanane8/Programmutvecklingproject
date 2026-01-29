namespace ViskAnna.Rag.Models
{
    public class RagQueryRequest
    {
        public string Query { get; set; } = string.Empty;
        public List<string> Collections { get; set; } = new() { "Products", "WebsiteNavigation" };
        public int MaxResults { get; set; } = 5;
        public bool IncludeSources { get; set; } = true;
        public List<ConversationMessage>? ConversationHistory { get; set; }
    }

    public class ConversationMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    public class RagQueryResponse
    {
        public string Answer { get; set; } = string.Empty;
        public List<SourceDocument> Sources { get; set; } = new();
        public string Model { get; set; } = string.Empty;
        public double QueryTimeMs { get; set; }
    }

    public class SourceDocument
    {
        public string Collection { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public double Score { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new();
    }
}
