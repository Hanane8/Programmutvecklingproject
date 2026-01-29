namespace ViskAnna.Rag.Models.Ollama
{
    public class OllamaModelInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public long Size { get; set; }
        public string Digest { get; set; } = string.Empty;
    }

    public class OllamaModelsResponse
    {
        public List<OllamaModelInfo> Models { get; set; } = new();
    }
}
