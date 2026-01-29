namespace ViskAnna.Rag.Models
{
    public class CustomerEntity
    {
        public int CustId { get; set; }
        public string? CustDesc1 { get; set; }
        public string? CustDesc2 { get; set; }
        public string? InvAdress { get; set; }
        public string? InvZipcode { get; set; }
        public string? InvCity { get; set; }
        public DateOnly? AddressDate { get; set; }
        public int? LangId { get; set; }
        public DateOnly? PurchaseFirst { get; set; }
        public DateOnly? PurchaseLast { get; set; }
        public decimal? PurchaseSum { get; set; }
        public int? PurchaseCnt { get; set; }
        public int? PrevcuupdateReason { get; set; }
        public decimal? AmountCredited { get; set; }
        public int? CnaId { get; set; }
        public string? CustomerUuid { get; set; }
    }

    public class ProductEntity
    {
        public int ProdId { get; set; }
        public int ArtId { get; set; }
        public string ArtName { get; set; } = string.Empty;
        public string AttrCode { get; set; } = string.Empty;
        public string AttrDescription { get; set; } = string.Empty;
        public double PriceSales { get; set; }
        public double CurrentPrice { get; set; }
        public decimal Vat { get; set; }
    }

    public class DocumentChunk
    {
        public string Id { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public List<double> Embedding { get; set; } = new();
        public string DocumentType { get; set; } = string.Empty;
        public Dictionary<string, object> Metadata { get; set; } = new();
    }

    public class ProductDocument
    {
        public int ProductId { get; set; }
        public int ArticleId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AttributeCode { get; set; } = string.Empty;
        public string AttributeDescription { get; set; } = string.Empty;
        public double PriceSales { get; set; }
        public double CurrentPrice { get; set; }
        public decimal Vat { get; set; }

        public string ToSearchableContent()
        {
            var parts = new List<string>
            {
                $"Product: {Name}",
                $"Product ID: {ProductId}",
                $"Article ID: {ArticleId}"
            };

            if (!string.IsNullOrWhiteSpace(AttributeCode))
                parts.Add($"Attribute Code: {AttributeCode}");

            if (!string.IsNullOrWhiteSpace(AttributeDescription))
                parts.Add($"Attribute: {AttributeDescription}");

            if (PriceSales > 0)
                parts.Add($"Sales Price: {PriceSales:F2}");

            if (CurrentPrice > 0)
                parts.Add($"Current Price: {CurrentPrice:F2}");

            if (Vat > 0)
                parts.Add($"VAT: {Vat:F2}%");

            return string.Join("\n", parts);
        }
    }

    public class WebsiteNavigationDocument
    {
        public string PageName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public List<string> Features { get; set; } = new();

        public string ToSearchableContent()
        {
            var parts = new List<string>
            {
                $"Page: {PageName}",
                $"Path: {Path}",
                $"Description: {Description}"
            };

            if (Features.Any())
                parts.Add($"Features: {string.Join(", ", Features)}");

            return string.Join("\n", parts);
        }
    }

    public class CustomerDocument
    {
        public int CustomerId { get; set; }
        public short CompanyId { get; set; }
        public string CustomerNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string InvoiceAddress { get; set; } = string.Empty;
        public string InvoiceCity { get; set; } = string.Empty;
        public string InvoiceZipcode { get; set; } = string.Empty;
        public decimal PurchaseSum { get; set; }
        public int PurchaseCount { get; set; }
        public bool IsActive { get; set; }
        public Guid CustomerUuid { get; set; }

        public string ToSearchableContent()
        {
            var parts = new List<string>
            {
                $"Customer: {Name}",
                $"Customer Number: {CustomerNumber}"
            };

            if (!string.IsNullOrWhiteSpace(Description))
                parts.Add($"Description: {Description}");

            if (!string.IsNullOrWhiteSpace(Email))
                parts.Add($"Email: {Email}");

            if (!string.IsNullOrWhiteSpace(Phone))
                parts.Add($"Phone: {Phone}");

            // Emphasize location information by listing city separately and first
            if (!string.IsNullOrWhiteSpace(InvoiceCity))
                parts.Add($"City: {InvoiceCity}");

            if (!string.IsNullOrWhiteSpace(InvoiceAddress))
            {
                var address = $"{InvoiceAddress}, {InvoiceZipcode}".Trim(' ', ',');
                parts.Add($"Address: {address}");
            }

            parts.Add($"Total Purchases: {PurchaseSum:F2}");
            parts.Add($"Number of Orders: {PurchaseCount}");

            return string.Join("\n", parts);
        }
    }

    public class OrderDocument
    {
        public int OrderId { get; set; }
        public short CompanyId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime MinDeliveryDate { get; set; }
        public double TotalValue { get; set; }
        public double Discount { get; set; }
        public string DeliveryCity { get; set; } = string.Empty;
        public string InvoiceCity { get; set; } = string.Empty;
        public int CampaignId { get; set; }
        public int BundleId { get; set; }
        public List<OrderProductInfo> Products { get; set; } = new();

        public string ToSearchableContent()
        {
            var parts = new List<string>
            {
                $"Order ID: {OrderId}",
                $"Customer: {CustomerName}",
                $"Order Date: {OrderDate:yyyy-MM-dd}",
                $"Total Value: {TotalValue:F2}",
            };

            if (Discount > 0)
                parts.Add($"Discount: {Discount:F2}");

            if (!string.IsNullOrWhiteSpace(DeliveryCity))
                parts.Add($"Delivery City: {DeliveryCity}");

            if (!string.IsNullOrWhiteSpace(InvoiceCity))
                parts.Add($"Invoice City: {InvoiceCity}");

            parts.Add($"Delivery Date: {MinDeliveryDate:yyyy-MM-dd}");

            if (Products.Any())
            {
                parts.Add($"Number of Products: {Products.Count}");
                parts.Add("Products:");
                foreach (var product in Products)
                {
                    var productLine = $"  - {product.ProductName}";
                    if (product.Quantity.HasValue && product.Quantity > 0)
                        productLine += $" (Quantity: {product.Quantity})";
                    if (product.Price.HasValue && product.Price > 0)
                        productLine += $" (Price: {product.Price:F2})";
                    parts.Add(productLine);
                }
            }

            return string.Join("\n", parts);
        }
    }

    public class OrderProductInfo
    {
        public int? ArticleId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ArticleNumber { get; set; } = string.Empty;
        public int? Quantity { get; set; }
        public double? Price { get; set; }
        public double? Discount { get; set; }
    }
}
