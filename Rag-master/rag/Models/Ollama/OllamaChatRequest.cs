namespace ViskAnna.Rag.Models.Ollama
{
    public class OllamaChatRequest
    {
        public string Model { get; set; } = string.Empty;
        public List<OllamaChatMessage> Messages { get; set; } = new();
        public bool Stream { get; set; } = false;
    }

    public class OllamaChatMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
