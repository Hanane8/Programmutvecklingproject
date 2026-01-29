namespace ViskAnna.Rag.Models
{
    public class IndexingRequest
    {
        public List<string> Collections { get; set; } = new() { "Products", "WebsiteNavigation", "Customers" };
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
