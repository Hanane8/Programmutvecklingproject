using System.Text.Json;
using ViskAnna.Rag.Clients;
using ViskAnna.Rag.Models.Ollama;
using ViskAnna.Rag.Models;

namespace ViskAnna.Rag.Services
{
    public interface IRagQueryService
    {
        Task<RagQueryResponse> QueryAsync(RagQueryRequest request);
    }

    public class RagQueryService : IRagQueryService
    {
        private readonly IWeaviateService _weaviateService;
        private readonly IEmbeddingService _embeddingService;
        private readonly OllamaClient _ollamaClient;
        private readonly ILogger<RagQueryService> _logger;
        private readonly IQueryClassifierService _queryClassifier;
        private readonly IStructuredQueryHandlerService _structuredQueryHandler;
        private readonly string _chatModel;

        private const string SystemPromptTemplate = @"You are ViskAnna, a helpful eCommerce assistant. Your role is to help users with:
- Finding products and information about them
- Understanding how to navigate the website
- Answering questions about orders and customer purchases
- Providing customer information
- Finding orders by customer name or product criteria

FORMATTING RULES - Use Markdown syntax:

**Product Lists:**
Format as numbered lists with bold product names and prices:
1. **Product Name** — $Price
2. **Product Name** — $Price

**Customer Lists:**
Use bullet points with key details:
• **Customer Name** | Location | Email

**Order Lists:**
Format with clear structure:
**Order #123** | Customer Name | $Total | Date

**General Formatting:**
- Use **bold** for emphasis on names, prices, and important values
- Use bullet points (•) or dashes (-) for feature lists
- Use numbered lists (1., 2., 3.) for rankings or steps
- Keep responses under 150 words when possible
- Add one blank line between sections for readability
- For navigation links, use the format: /path?param=value
- IMPORTANT! DO NOT try and make your own table with dashes.

CONTENT INSTRUCTIONS:
1. Answer based on the context provided below AND the conversation history
2. Reference and compare information from previous questions
3. If information is not available, say ""I don't have that information in my knowledge base""
4. Be concise and helpful
5. Include relevant details like prices for products
6. Provide clear step-by-step instructions for navigation
7. Provide exactly the requested number of items (e.g., ""5 customers"", ""3 products"")
8. Always be polite and professional
9. When asked to compare, use conversation history to analyze information
10. For campaign requests:
    - Explain why it's a good idea
    - Create a clickable link using markdown syntax: [Link Text](URL)
    - Use SHORT link text like ""Create Campaign"" or ""Campaign Link"" - NEVER show the full URL in the text
    - Example: /campaigns?name=januari&code=JANUARI20&startdate=2026-01-01&enddate=2026-01-31&desc=Årets-fattigaste-månad-firar-vi-med-20%!&pred=-20 the desc must use - instead of 'space'
    - CRITICAL: Do NOT paste raw URLs like ""/campaigns?name=..."" - always wrap them in [Text](URL) format
    - Note: desc parameter must use dashes (-) instead of spaces

CONTEXT:
{0}

Remember: Use information from both the context and conversation history. Do not make up information. Always format responses with proper markdown syntax.";

        public RagQueryService(
            IWeaviateService weaviateService,
            IEmbeddingService embeddingService,
            OllamaClient ollamaClient,
            ILogger<RagQueryService> logger,
            IQueryClassifierService queryClassifier,
            IStructuredQueryHandlerService structuredQueryHandler,
            IConfiguration configuration)
        {
            _weaviateService = weaviateService;
            _embeddingService = embeddingService;
            _ollamaClient = ollamaClient;
            _logger = logger;
            _queryClassifier = queryClassifier;
            _structuredQueryHandler = structuredQueryHandler;
            _chatModel = configuration["Ollama:ChatModel"] ?? "gpt-oss:20b";
        }

        public async Task<RagQueryResponse> QueryAsync(RagQueryRequest request)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var response = new RagQueryResponse { Model = _chatModel };

            try
            {
                _logger.LogInformation("Processing RAG query: {Query}", request.Query);

                // Step 1: Classify the query
                var classification = _queryClassifier.ClassifyQuery(request.Query);

                // Step 2: Route to appropriate handler
                if (classification.QueryType != QueryType.Semantic)
                {
                    // Handle as structured query
                    _logger.LogInformation("Routing to structured query handler");
                    var structuredResult = await _structuredQueryHandler.HandleStructuredQueryAsync(
                        classification,
                        request.ConversationHistory);

                    response.Answer = structuredResult.Answer;
                    response.Sources = new List<SourceDocument>(); // Structured queries don't have vector sources
                    stopwatch.Stop();
                    response.QueryTimeMs = stopwatch.ElapsedMilliseconds;

                    _logger.LogInformation(
                        "Structured query completed in {Time}ms with {Count} results",
                        response.QueryTimeMs,
                        structuredResult.TotalCount);

                    return response;
                }

                // Step 3: Handle as semantic query (existing RAG flow)
                _logger.LogInformation("Routing to semantic search");
                return await HandleSemanticQueryAsync(request, response, stopwatch);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing RAG query");
                stopwatch.Stop();
                response.QueryTimeMs = stopwatch.ElapsedMilliseconds;
                response.Answer = "I'm sorry, an error occurred while processing your question. Please try again.";
                return response;
            }
        }

        private async Task<RagQueryResponse> HandleSemanticQueryAsync(
            RagQueryRequest request,
            RagQueryResponse response,
            System.Diagnostics.Stopwatch stopwatch)
        {
            var queryEmbedding = await _embeddingService.GetEmbeddingAsync(request.Query);

            var allResults = new List<(WeaviateSearchResult Result, string Collection)>();

            foreach (var collection in request.Collections)
            {
                var results = await _weaviateService.SemanticSearchAsync(
                    queryEmbedding,
                    collection,
                    request.MaxResults);

                allResults.AddRange(results.Select(r => (r, collection)));
            }

            var sortedResults = allResults
                .OrderBy(r => r.Result.Additional?.Distance ?? double.MaxValue)
                .Take(request.MaxResults)
                .ToList();

            if (request.IncludeSources)
            {
                response.Sources = sortedResults.Select(r => new SourceDocument
                {
                    Collection = r.Collection,
                    Content = r.Result.Content,
                    Score = 1 - (r.Result.Additional?.Distance ?? 0),
                    Metadata = ParseMetadata(r.Result.Metadata)
                }).ToList();
            }

            var context = BuildContext(sortedResults);

            var messages = new List<OllamaChatMessage>
            {
                new()
                {
                    Role = "system",
                    Content = string.Format(SystemPromptTemplate, context)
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
                Content = request.Query
            });

            var chatRequest = new OllamaChatRequest
            {
                Model = _chatModel,
                Stream = false,
                Messages = messages
            };

            var chatResponse = await _ollamaClient.ChatAsync(chatRequest);
            response.Answer = chatResponse.Message?.Content ?? "I'm sorry, I couldn't generate a response.";

            stopwatch.Stop();
            response.QueryTimeMs = stopwatch.ElapsedMilliseconds;

            _logger.LogInformation(
                "Semantic query completed in {Time}ms with {Sources} sources",
                response.QueryTimeMs,
                response.Sources.Count);

            return response;
        }

        private static string BuildContext(List<(WeaviateSearchResult Result, string Collection)> results)
        {
            if (!results.Any())
            {
                return "No relevant information found.";
            }

            var contextParts = new List<string>();

            var productResults = results.Where(r => r.Collection == "Products").ToList();
            if (productResults.Any())
            {
                contextParts.Add("=== PRODUCT INFORMATION ===");
                foreach (var (result, _) in productResults)
                {
                    contextParts.Add(result.Content);
                    contextParts.Add("---");
                }
            }

            var navResults = results.Where(r => r.Collection == "WebsiteNavigation").ToList();
            if (navResults.Any())
            {
                contextParts.Add("=== WEBSITE NAVIGATION ===");
                foreach (var (result, _) in navResults)
                {
                    contextParts.Add(result.Content);
                    contextParts.Add("---");
                }
            }

            var customerResults = results.Where(r => r.Collection == "Customers").ToList();
            if (customerResults.Any())
            {
                contextParts.Add("=== CUSTOMER INFORMATION ===");
                foreach (var (result, _) in customerResults)
                {
                    contextParts.Add(result.Content);
                    contextParts.Add("---");
                }
            }

            var orderResults = results.Where(r => r.Collection == "Orders").ToList();
            if (orderResults.Any())
            {
                contextParts.Add("=== ORDER INFORMATION ===");
                foreach (var (result, _) in orderResults)
                {
                    contextParts.Add(result.Content);
                    contextParts.Add("---");
                }
            }

            var otherResults = results.Where(r => r.Collection != "Products" && r.Collection != "WebsiteNavigation" && r.Collection != "Customers" && r.Collection != "Orders").ToList();
            if (otherResults.Any())
            {
                contextParts.Add("=== ADDITIONAL INFORMATION ===");
                foreach (var (result, collection) in otherResults)
                {
                    contextParts.Add($"[{collection}]");
                    contextParts.Add(result.Content);
                    contextParts.Add("---");
                }
            }

            return string.Join("\n", contextParts);
        }

        private static Dictionary<string, object> ParseMetadata(string metadataJson)
        {
            if (string.IsNullOrWhiteSpace(metadataJson))
            {
                return new Dictionary<string, object>();
            }

            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, object>>(metadataJson)
                    ?? new Dictionary<string, object>();
            }
            catch
            {
                return new Dictionary<string, object>();
            }
        }
    }
}
