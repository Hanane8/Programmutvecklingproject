namespace ViskAnna.Rag.Models.Ollama
{
    public class OllamaEmbedResponse
    {
        public string Model { get; set; } = string.Empty;
        public List<List<double>> Embeddings { get; set; } = new();
    }
}
