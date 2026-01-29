namespace ViskAnna.Rag.Models
{
    public enum QueryType
    {
        Semantic,           // Use vector search
        StructuredPrice,    // SQL sorting by price
        StructuredDate,     // SQL sorting by date
        StructuredCount,    // SQL with aggregation/counting
        StructuredTop       // SQL with TOP/LIMIT
    }

    public enum EntityType
    {
        Unknown,
        Product,
        Order,
        Customer
    }

    public enum SortDirection
    {
        Ascending,
        Descending
    }

    public class QueryClassification
    {
        public QueryType QueryType { get; set; }
        public EntityType EntityType { get; set; }
        public SortDirection? SortDirection { get; set; }
        public string? SortField { get; set; }
        public int? Limit { get; set; }
        public Dictionary<string, object> Filters { get; set; } = new();
        public string OriginalQuery { get; set; } = string.Empty;
        public double Confidence { get; set; }
    }

    public class StructuredQueryResult
    {
        public string Answer { get; set; } = string.Empty;
        public List<object> Data { get; set; } = new();
        public int TotalCount { get; set; }
        public string QueryType { get; set; } = string.Empty;
    }
}
