using Microsoft.EntityFrameworkCore;
using ViskAnna.Rag.Data;
using ViskAnna.Rag.Models;
using ViskAnna.Rag.Clients;
using ViskAnna.Rag.Models.Ollama;

namespace ViskAnna.Rag.Services
{
    public interface IStructuredQueryHandlerService
    {
        Task<StructuredQueryResult> HandleStructuredQueryAsync(
            QueryClassification classification,
            List<ConversationMessage>? conversationHistory = null);
    }

    public class StructuredQueryHandlerService : IStructuredQueryHandlerService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly OllamaClient _ollamaClient;
        private readonly ILogger<StructuredQueryHandlerService> _logger;
        private readonly string _chatModel;

        public StructuredQueryHandlerService(
            IServiceScopeFactory scopeFactory,
            OllamaClient ollamaClient,
            ILogger<StructuredQueryHandlerService> logger,
            IConfiguration configuration)
        {
            _scopeFactory = scopeFactory;
            _ollamaClient = ollamaClient;
            _logger = logger;
            _chatModel = configuration["Ollama:ChatModel"] ?? "gpt-oss:20b";
        }

        public async Task<StructuredQueryResult> HandleStructuredQueryAsync(
            QueryClassification classification,
            List<ConversationMessage>? conversationHistory = null)
        {
            _logger.LogInformation(
                "Handling structured query: Type={Type}, Entity={Entity}, SortField={Field}, Direction={Direction}",
                classification.QueryType,
                classification.EntityType,
                classification.SortField,
                classification.SortDirection);

            return classification.EntityType switch
            {
                EntityType.Product => await HandleProductQueryAsync(classification, conversationHistory),
                EntityType.Order => await HandleOrderQueryAsync(classification, conversationHistory),
                EntityType.Customer => await HandleCustomerQueryAsync(classification, conversationHistory),
                _ => await HandleUnknownEntityQueryAsync(classification, conversationHistory)
            };
        }

        private async Task<StructuredQueryResult> HandleProductQueryAsync(
            QueryClassification classification,
            List<ConversationMessage>? conversationHistory)
        {
            using var scope = _scopeFactory.CreateScope();
            var productDbContext = scope.ServiceProvider.GetRequiredService<ProductDbContext>();

            IQueryable<ProductEntity> query = productDbContext.Products;

            // Apply sorting based on query type
            query = classification.QueryType switch
            {
                QueryType.StructuredPrice when classification.SortDirection == SortDirection.Descending =>
                    query.OrderByDescending(p => p.CurrentPrice),
                QueryType.StructuredPrice when classification.SortDirection == SortDirection.Ascending =>
                    query.OrderBy(p => p.CurrentPrice),
                _ => query.OrderByDescending(p => p.CurrentPrice) // Default to highest price
            };

            // Apply limit
            var limit = classification.Limit ?? 10;
            var products = await query.Take(limit).ToListAsync();

            // Build context from results
            var context = BuildProductContext(products);

            // Generate natural language response using LLM
            var answer = await GenerateNaturalResponseAsync(
                classification.OriginalQuery,
                context,
                conversationHistory);

            return new StructuredQueryResult
            {
                Answer = answer,
                Data = products.Cast<object>().ToList(),
                TotalCount = products.Count,
                QueryType = "StructuredProduct"
            };
        }

        private async Task<StructuredQueryResult> HandleOrderQueryAsync(
            QueryClassification classification,
            List<ConversationMessage>? conversationHistory)
        {
            using var scope = _scopeFactory.CreateScope();
            var orderDbContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();

            IQueryable<OutOrder> query = orderDbContext.OutOrders;

            // Apply sorting based on query type
            query = classification.QueryType switch
            {
                QueryType.StructuredDate when classification.SortDirection == SortDirection.Descending =>
                    query.OrderByDescending(o => o.orderdate),
                QueryType.StructuredDate when classification.SortDirection == SortDirection.Ascending =>
                    query.OrderBy(o => o.orderdate),
                QueryType.StructuredPrice when classification.SortDirection == SortDirection.Descending =>
                    query.OrderByDescending(o => o.tot_value),
                QueryType.StructuredPrice when classification.SortDirection == SortDirection.Ascending =>
                    query.OrderBy(o => o.tot_value),
                _ => query.OrderByDescending(o => o.orderdate) // Default to latest
            };

            // Apply limit
            var limit = classification.Limit ?? 10;
            var orders = await query.Take(limit).ToListAsync();

            // Build context from results
            var context = BuildOrderContext(orders);

            // Generate natural language response using LLM
            var answer = await GenerateNaturalResponseAsync(
                classification.OriginalQuery,
                context,
                conversationHistory);

            return new StructuredQueryResult
            {
                Answer = answer,
                Data = orders.Cast<object>().ToList(),
                TotalCount = orders.Count,
                QueryType = "StructuredOrder"
            };
        }

        private async Task<StructuredQueryResult> HandleCustomerQueryAsync(
            QueryClassification classification,
            List<ConversationMessage>? conversationHistory)
        {
            using var scope = _scopeFactory.CreateScope();
            var customerDbContext = scope.ServiceProvider.GetRequiredService<CustomerDbContext>();

            IQueryable<CustomerEntity> query = customerDbContext.Customers;

            // Apply sorting based on query type
            query = classification.QueryType switch
            {
                QueryType.StructuredPrice when classification.SortDirection == SortDirection.Descending =>
                    query.OrderByDescending(c => c.PurchaseSum),
                QueryType.StructuredPrice when classification.SortDirection == SortDirection.Ascending =>
                    query.OrderBy(c => c.PurchaseSum),
                QueryType.StructuredDate when classification.SortDirection == SortDirection.Descending =>
                    query.OrderByDescending(c => c.PurchaseLast),
                QueryType.StructuredDate when classification.SortDirection == SortDirection.Ascending =>
                    query.OrderBy(c => c.PurchaseFirst),
                QueryType.StructuredCount when classification.SortDirection == SortDirection.Descending =>
                    query.OrderByDescending(c => c.PurchaseCnt),
                QueryType.StructuredCount when classification.SortDirection == SortDirection.Ascending =>
                    query.OrderBy(c => c.PurchaseCnt),
                _ => query.OrderByDescending(c => c.PurchaseSum) // Default to highest spenders
            };

            // Apply limit
            var limit = classification.Limit ?? 10;
            var customers = await query.Take(limit).ToListAsync();

            // Build context from results
            var context = BuildCustomerContext(customers);

            // Generate natural language response using LLM
            var answer = await GenerateNaturalResponseAsync(
                classification.OriginalQuery,
                context,
                conversationHistory);

            return new StructuredQueryResult
            {
                Answer = answer,
                Data = customers.Cast<object>().ToList(),
                TotalCount = customers.Count,
                QueryType = "StructuredCustomer"
            };
        }

        private Task<StructuredQueryResult> HandleUnknownEntityQueryAsync(
            QueryClassification classification,
            List<ConversationMessage>? conversationHistory)
        {
            // Try all entity types and combine results
            _logger.LogWarning("Unknown entity type, trying multiple queries");

            // For now, default to a simple response
            var result = new StructuredQueryResult
            {
                Answer = "I'm not sure what type of data you're looking for. Could you be more specific? For example, ask about products, orders, or customers.",
                Data = new List<object>(),
                TotalCount = 0,
                QueryType = "Unknown"
            };

            return Task.FromResult(result);
        }

        private string BuildProductContext(List<ProductEntity> products)
        {
            if (!products.Any())
            {
                return "No products found matching the criteria.";
            }

            var lines = new List<string> { "=== PRODUCTS ===" };

            foreach (var product in products)
            {
                lines.Add($"Product: {product.ArtName}");
                lines.Add($"  Product ID: {product.ProdId}");
                lines.Add($"  Article ID: {product.ArtId}");
                if (!string.IsNullOrWhiteSpace(product.AttrDescription))
                    lines.Add($"  Attribute: {product.AttrDescription}");
                lines.Add($"  Current Price: {product.CurrentPrice:F2}");
                if (product.PriceSales > 0 && product.PriceSales != product.CurrentPrice)
                    lines.Add($"  Sales Price: {product.PriceSales:F2}");
                lines.Add($"  VAT: {product.Vat}%");
                lines.Add("---");
            }

            return string.Join("\n", lines);
        }

        private string BuildOrderContext(List<OutOrder> orders)
        {
            if (!orders.Any())
            {
                return "No orders found matching the criteria.";
            }

            var lines = new List<string> { "=== ORDERS ===" };

            foreach (var order in orders)
            {
                lines.Add($"Order ID: {order.outorder}");
                lines.Add($"  Customer: {order.cust_desc1} {order.cust_desc2}".Trim());
                lines.Add($"  Order Date: {order.orderdate:yyyy-MM-dd}");
                lines.Add($"  Total Value: {order.tot_value:F2}");
                if (order.discount > 0)
                    lines.Add($"  Discount: {order.discount:F2}");
                if (!string.IsNullOrWhiteSpace(order.del_city))
                    lines.Add($"  Delivery City: {order.del_city}");
                lines.Add("---");
            }

            return string.Join("\n", lines);
        }

        private string BuildCustomerContext(List<CustomerEntity> customers)
        {
            if (!customers.Any())
            {
                return "No customers found matching the criteria.";
            }

            var lines = new List<string> { "=== CUSTOMERS ===" };

            foreach (var customer in customers)
            {
                var name = $"{customer.CustDesc1} {customer.CustDesc2}".Trim();
                lines.Add($"Customer: {name}");
                lines.Add($"  Customer ID: {customer.CustId}");
                if (!string.IsNullOrWhiteSpace(customer.InvCity))
                    lines.Add($"  City: {customer.InvCity}");
                if (customer.PurchaseSum.HasValue)
                    lines.Add($"  Total Purchases: {customer.PurchaseSum:F2}");
                if (customer.PurchaseCnt.HasValue)
                    lines.Add($"  Number of Orders: {customer.PurchaseCnt}");
                if (customer.PurchaseLast.HasValue)
                    lines.Add($"  Last Purchase: {customer.PurchaseLast:yyyy-MM-dd}");
                lines.Add("---");
            }

            return string.Join("\n", lines);
        }

        private async Task<string> GenerateNaturalResponseAsync(
            string originalQuery,
            string context,
            List<ConversationMessage>? conversationHistory)
        {
            var systemPrompt = @"You are ViskAnna, a helpful eCommerce assistant. You have been provided with structured data from a database query.
Your task is to present this information in a natural, conversational way that directly answers the user's question.

IMPORTANT INSTRUCTIONS:
1. Answer based on the context provided below AND the conversation history
2. Be concise and friendly
3. Format lists clearly with bullet points or numbered lists
4. Include relevant details like prices, dates, and IDs
5. If the data is empty, politely say no results were found
6. Do not make up information not in the context

CONTEXT:
{0}

Remember: Present the data naturally and conversationally.";

            var messages = new List<OllamaChatMessage>
            {
                new()
                {
                    Role = "system",
                    Content = string.Format(systemPrompt, context)
                }
            };

            if (conversationHistory != null && conversationHistory.Any())
            {
                foreach (var msg in conversationHistory)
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
                Content = originalQuery
            });

            try
            {
                var chatRequest = new OllamaChatRequest
                {
                    Model = _chatModel,
                    Stream = false,
                    Messages = messages
                };

                var chatResponse = await _ollamaClient.ChatAsync(chatRequest);
                return chatResponse.Message?.Content ?? "I'm sorry, I couldn't generate a response.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating natural language response");
                return $"I found the data but had trouble formatting it. Here's what I found:\n\n{context}";
            }
        }
    }
}
