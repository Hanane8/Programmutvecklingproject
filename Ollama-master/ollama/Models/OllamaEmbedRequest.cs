namespace ViskAnna.Ollama.Models
{
    public class OllamaEmbedRequest
    {
        public string Model { get; set; } = string.Empty;
        public List<string> Input { get; set; } = new();
    }
}
