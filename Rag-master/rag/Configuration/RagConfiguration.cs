namespace ViskAnna.Rag.Configuration
{
    public class WeaviateSettings
    {
        public string Host { get; set; } = "http://localhost:8080";
    }

    public class OllamaSettings
    {
        public string Host { get; set; } = "http://localhost:11434";
        public string EmbeddingModel { get; set; } = "embeddinggemma:latest";
        public string ChatModel { get; set; } = "gpt-oss:20b";
    }

    public class IndexingSettings
    {
        public int IntervalMinutes { get; set; } = 30;
        public bool IndexOnStartup { get; set; } = true;
        public int BatchSize { get; set; } = 10;
    }
}
