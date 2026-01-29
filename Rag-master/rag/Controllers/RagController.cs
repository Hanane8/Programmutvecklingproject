using Microsoft.AspNetCore.Mvc;
using ViskAnna.Rag.Clients;
using ViskAnna.Rag.Models.Ollama;
using ViskAnna.Rag.Models;
using ViskAnna.Rag.Services;

namespace ViskAnna.Rag.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RagController : ControllerBase
    {
        private readonly IRagQueryService _ragQueryService;
        private readonly IDocumentIndexerService _documentIndexerService;
        private readonly IWeaviateService _weaviateService;
        private readonly OllamaClient _ollamaClient;
        private readonly ILogger<RagController> _logger;
        private readonly string _chatModel;

        public RagController(
            IRagQueryService ragQueryService,
            IDocumentIndexerService documentIndexerService,
            IWeaviateService weaviateService,
            OllamaClient ollamaClient,
            ILogger<RagController> logger,
            IConfiguration configuration)
        {
            _ragQueryService = ragQueryService;
            _documentIndexerService = documentIndexerService;
            _weaviateService = weaviateService;
            _ollamaClient = ollamaClient;
            _logger = logger;
            _chatModel = configuration["Ollama:ChatModel"] ?? "gpt-oss:20b";
        }

        [HttpPost("query")]
        public async Task<ActionResult<RagQueryResponse>> Query([FromBody] RagQueryRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Query))
            {
                return BadRequest(new { error = "Query is required" });
            }

            try
            {
                var response = await _ragQueryService.QueryAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing RAG query");
                return StatusCode(500, new { error = "An error occurred processing your request" });
            }
        }

        [HttpPost("chat")]
        public async Task<ActionResult<RagQueryResponse>> Chat([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { error = "Message is required" });
            }

            try
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                // If useRag is false, call LLM directly without retrieval
                if (!request.UseRag)
                {
                    _logger.LogInformation("Processing direct chat (no RAG): {Message}", request.Message);

                    var messages = new List<OllamaChatMessage>
                    {
                        new()
                        {
                            Role = "system",
                            Content = "You are a helpful eCommerce assistant for ViskAnna. Help users with product questions, orders, and website navigation. Be concise and professional."
                        }
                    };

                    if (request.ConversationHistory != null && request.ConversationHistory.Any())
                    {
                        foreach (var msg in request.ConversationHistory)
                        {
                            messages.Add(new OllamaChatMessage
                            {
                                Role = msg.Role,
                                Content = msg.Content
                            });
                        }
                    }

                    messages.Add(new OllamaChatMessage
                    {
                        Role = "user",
                        Content = request.Message
                    });

                    var chatRequest = new OllamaChatRequest
                    {
                        Model = _chatModel,
                        Stream = false,
                        Messages = messages
                    };

                    var chatResponse = await _ollamaClient.ChatAsync(chatRequest);
                    stopwatch.Stop();

                    return Ok(new RagQueryResponse
                    {
                        Answer = chatResponse.Message?.Content ?? "I'm sorry, I couldn't generate a response.",
                        Model = _chatModel,
                        QueryTimeMs = stopwatch.ElapsedMilliseconds,
                        Sources = new List<SourceDocument>()
                    });
                }

                // Use RAG with retrieval
                _logger.LogInformation("Processing RAG chat: {Message}", request.Message);

                // Detect the type of query
                var lowerQuery = request.Message.ToLower();

                var isOrderQuery = lowerQuery.Contains("order") || lowerQuery.Contains("purchase") ||
                                   lowerQuery.Contains("bought") || lowerQuery.Contains("ordered") ||
                                   lowerQuery.Contains("brushes") || lowerQuery.Contains("products in");

                var isCustomerQuery = lowerQuery.Contains("customer") || lowerQuery.Contains("person") ||
                                     lowerQuery.Contains("people") || lowerQuery.Contains("who") ||
                                     lowerQuery.Contains("buyer") || lowerQuery.Contains("purchaser");

                List<string> collections;
                int maxResults;

                if (isOrderQuery)
                {
                    // For order queries, search orders and optionally customers
                    collections = new List<string> { "Orders" };
                    if (isCustomerQuery)
                    {
                        collections.Add("Customers");
                    }
                    maxResults = 10;
                }
                else if (isCustomerQuery)
                {
                    // Search only customers for customer queries
                    collections = new List<string> { "Customers" };
                    maxResults = 10;
                }
                else
                {
                    // Default: search products and navigation
                    collections = new List<string> { "Products", "WebsiteNavigation" };
                    maxResults = 5;
                }

                var ragRequest = new RagQueryRequest
                {
                    Query = request.Message,
                    Collections = collections,
                    MaxResults = maxResults,
                    IncludeSources = request.IncludeSources,
                    ConversationHistory = request.ConversationHistory
                };

                var response = await _ragQueryService.QueryAsync(ragRequest);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat message");
                return StatusCode(500, new { error = "An error occurred processing your request" });
            }
        }

        [HttpPost("index")]
        public async Task<ActionResult<IndexingResponse>> Index([FromBody] IndexingRequest request)
        {
            if (_documentIndexerService.IsIndexing)
            {
                return Conflict(new { error = "Indexing is already in progress" });
            }

            try
            {
                var response = new IndexingResponse
                {
                    Success = true,
                    Message = "Indexing started",
                    CollectionStats = new Dictionary<string, IndexingStats>()
                };

                foreach (var collection in request.Collections)
                {
                    IndexingStats stats;
                    switch (collection.ToLower())
                    {
                        case "products":
                            stats = await _documentIndexerService.IndexProductsAsync(request.ForceReindex);
                            response.CollectionStats["Products"] = stats;
                            break;
                        case "websitenavigation":
                            stats = await _documentIndexerService.IndexWebsiteNavigationAsync(request.ForceReindex);
                            response.CollectionStats["WebsiteNavigation"] = stats;
                            break;
                        case "customers":
                            stats = await _documentIndexerService.IndexCustomersAsync(request.ForceReindex);
                            response.CollectionStats["Customers"] = stats;
                            break;
                        case "orders":
                            stats = await _documentIndexerService.IndexOrdersAsync(request.ForceReindex);
                            response.CollectionStats["Orders"] = stats;
                            break;
                        default:
                            _logger.LogWarning("Unknown collection: {Collection}", collection);
                            break;
                    }
                }

                response.Message = $"Indexed {response.CollectionStats.Count} collection(s) successfully";
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during indexing");
                return StatusCode(500, new { error = "An error occurred during indexing" });
            }
        }

        [HttpGet("index/status")]
        public async Task<ActionResult<IndexingStatus>> GetIndexingStatus()
        {
            try
            {
                var status = await _documentIndexerService.GetStatusAsync();
                return Ok(status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting indexing status");
                return StatusCode(500, new { error = "An error occurred getting indexing status" });
            }
        }

        [HttpGet("health")]
        public async Task<ActionResult> Health()
        {
            var weaviateHealthy = await _weaviateService.IsHealthyAsync();

            if (weaviateHealthy)
            {
                return Ok(new { status = "healthy", weaviate = "connected" });
            }

            return StatusCode(503, new { status = "degraded", weaviate = "disconnected" });
        }

        [HttpDelete("index/{collection}")]
        public async Task<ActionResult> DeleteCollection(string collection)
        {
            try
            {
                var success = await _weaviateService.DeleteCollectionAsync(collection);
                if (success)
                {
                    return Ok(new { message = $"Collection {collection} deleted successfully" });
                }
                return StatusCode(500, new { error = $"Failed to delete collection {collection}" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting collection {Collection}", collection);
                return StatusCode(500, new { error = "An error occurred deleting the collection" });
            }
        }
    }

    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public bool IncludeSources { get; set; } = false;
        public bool UseRag { get; set; } = true;
        public List<ConversationMessage>? ConversationHistory { get; set; }
    }
}
