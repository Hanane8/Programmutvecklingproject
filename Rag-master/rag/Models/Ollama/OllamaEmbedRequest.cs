namespace ViskAnna.Rag.Models.Ollama
{
    public class OllamaEmbedRequest
    {
        public string Model { get; set; } = string.Empty;
        public List<string> Input { get; set; } = new();
    }
}
