using ViskAnna.Rag.Models;

namespace ViskAnna.Rag.Services
{
    public interface IQueryClassifierService
    {
        QueryClassification ClassifyQuery(string query);
    }

    public class QueryClassifierService : IQueryClassifierService
    {
        private readonly ILogger<QueryClassifierService> _logger;

        public QueryClassifierService(ILogger<QueryClassifierService> logger)
        {
            _logger = logger;
        }

        public QueryClassification ClassifyQuery(string query)
        {
            var lower = query.ToLower().Trim();
            var classification = new QueryClassification
            {
                OriginalQuery = query,
                QueryType = QueryType.Semantic,
                EntityType = EntityType.Unknown,
                Confidence = 0.5
            };

            // Detect entity type first
            classification.EntityType = DetectEntityType(lower);

            // Check for structured query patterns
            if (IsPriceQuery(lower, out var priceDirection))
            {
                classification.QueryType = QueryType.StructuredPrice;
                classification.SortDirection = priceDirection;
                classification.SortField = "price";
                classification.Confidence = 0.9;
                _logger.LogInformation("Classified as StructuredPrice query: {Query}", query);
                return classification;
            }

            if (IsDateQuery(lower, out var dateDirection))
            {
                classification.QueryType = QueryType.StructuredDate;
                classification.SortDirection = dateDirection;
                classification.SortField = "date";
                classification.Confidence = 0.9;
                _logger.LogInformation("Classified as StructuredDate query: {Query}", query);
                return classification;
            }

            if (IsTopNQuery(lower, out var limit))
            {
                classification.QueryType = QueryType.StructuredTop;
                classification.Limit = limit;
                classification.Confidence = 0.8;
                _logger.LogInformation("Classified as StructuredTop query with limit {Limit}: {Query}", limit, query);
                return classification;
            }

            if (IsCountQuery(lower))
            {
                classification.QueryType = QueryType.StructuredCount;
                classification.Confidence = 0.85;
                _logger.LogInformation("Classified as StructuredCount query: {Query}", query);
                return classification;
            }

            // Default to semantic search
            _logger.LogInformation("Classified as Semantic query: {Query}", query);
            return classification;
        }

        private EntityType DetectEntityType(string query)
        {
            // Product indicators
            if (query.Contains("product") || query.Contains("item") ||
                query.Contains("price") || query.Contains("expensive") ||
                query.Contains("cheap") || query.Contains("brush") ||
                query.Contains("catalog") || query.Contains("article"))
            {
                return EntityType.Product;
            }

            // Order indicators
            if (query.Contains("order") || query.Contains("purchase") ||
                query.Contains("bought") || query.Contains("ordered") ||
                query.Contains("sale") || query.Contains("transaction"))
            {
                return EntityType.Order;
            }

            // Customer indicators
            if (query.Contains("customer") || query.Contains("client") ||
                query.Contains("buyer") || query.Contains("purchaser") ||
                query.Contains("people") || query.Contains("person who"))
            {
                return EntityType.Customer;
            }

            return EntityType.Unknown;
        }

        private bool IsPriceQuery(string query, out SortDirection direction)
        {
            direction = SortDirection.Descending;

            // Highest/most expensive
            if (query.Contains("highest price") || query.Contains("most expensive") ||
                query.Contains("priciest") || query.Contains("costliest") ||
                query.Contains("maximum price") || query.Contains("top price"))
            {
                direction = SortDirection.Descending;
                return true;
            }

            // Lowest/cheapest
            if (query.Contains("lowest price") || query.Contains("cheapest") ||
                query.Contains("least expensive") || query.Contains("minimum price") ||
                query.Contains("most affordable"))
            {
                direction = SortDirection.Ascending;
                return true;
            }

            return false;
        }

        private bool IsDateQuery(string query, out SortDirection direction)
        {
            direction = SortDirection.Descending;

            // Latest/newest/recent
            if (query.Contains("latest") || query.Contains("newest") ||
                query.Contains("most recent") || query.Contains("recent") ||
                query.Contains("last") || query.Contains("new"))
            {
                direction = SortDirection.Descending;
                return true;
            }

            // Oldest/first
            if (query.Contains("oldest") || query.Contains("first") ||
                query.Contains("earliest") || query.Contains("initial"))
            {
                direction = SortDirection.Ascending;
                return true;
            }

            return false;
        }

        private bool IsTopNQuery(string query, out int limit)
        {
            limit = 5; // default

            // Pattern: "top N", "first N", "show me N"
            var patterns = new[]
            {
                @"top\s+(\d+)",
                @"first\s+(\d+)",
                @"show\s+(?:me\s+)?(\d+)",
                @"give\s+(?:me\s+)?(\d+)",
                @"list\s+(\d+)",
                @"(\d+)\s+(?:products|orders|customers|items)"
            };

            foreach (var pattern in patterns)
            {
                var match = System.Text.RegularExpressions.Regex.Match(query, pattern);
                if (match.Success && int.TryParse(match.Groups[1].Value, out var n))
                {
                    limit = Math.Min(n, 100); // Cap at 100 for safety
                    return true;
                }
            }

            return false;
        }

        private bool IsCountQuery(string query)
        {
            return query.Contains("how many") ||
                   query.Contains("count") ||
                   query.Contains("number of") ||
                   query.Contains("total");
        }
    }
}
