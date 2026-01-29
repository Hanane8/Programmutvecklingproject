namespace ViskAnna.Rag.Models.Ollama
{
    public class OllamaChatResponse
    {
        public string Model { get; set; } = string.Empty;
        public OllamaChatMessage Message { get; set; } = new();
        public bool Done { get; set; }
    }
}
