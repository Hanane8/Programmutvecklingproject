namespace ViskAnna.Gateway.Models
{
    public class RagQueryRequest
    {
        public string Query { get; set; } = string.Empty;
        public List<string> Collections { get; set; } = new() { "Products", "WebsiteNavigation" };
        public int MaxResults { get; set; } = 5;
        public bool IncludeSources { get; set; } = true;
    }

    public class RagChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public bool IncludeSources { get; set; } = false;
        public bool UseRag { get; set; } = true;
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

    public class IndexingRequest
    {
        public List<string> Collections { get; set; } = new() { "Products", "WebsiteNavigation" };
        public bool ForceReindex { get; set; } = false;
    }

    public class IndexingResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public Dictionary<string, IndexingStats> CollectionStats { get; set; } = new();
    }

    public class IndexingStats
    {
        public int DocumentsIndexed { get; set; }
        public int DocumentsSkipped { get; set; }
        public int Errors { get; set; }
        public double TimeMs { get; set; }
    }

    public class IndexingStatus
    {
        public bool IsIndexing { get; set; }
        public string CurrentCollection { get; set; } = string.Empty;
        public int Progress { get; set; }
        public int Total { get; set; }
        public DateTime? LastIndexedAt { get; set; }
        public Dictionary<string, int> DocumentCounts { get; set; } = new();
    }
}
