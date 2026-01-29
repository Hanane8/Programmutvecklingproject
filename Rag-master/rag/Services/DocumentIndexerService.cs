using Microsoft.EntityFrameworkCore;
using ViskAnna.Rag.Data;
using ViskAnna.Rag.Models;
using Viskanna.Db.Data;

namespace ViskAnna.Rag.Services
{
    public interface IDocumentIndexerService
    {
        Task<IndexingStats> IndexProductsAsync(bool forceReindex = false);
        Task<IndexingStats> IndexWebsiteNavigationAsync(bool forceReindex = false);
        Task<IndexingStats> IndexCustomersAsync(bool forceReindex = false);
        Task<IndexingStats> IndexOrdersAsync(bool forceReindex = false);
        Task<IndexingStatus> GetStatusAsync();
        bool IsIndexing { get; }
    }

    public class DocumentIndexerService : IDocumentIndexerService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IWeaviateService _weaviateService;
        private readonly IEmbeddingService _embeddingService;
        private readonly ILogger<DocumentIndexerService> _logger;

        private bool _isIndexing;
        private string _currentCollection = string.Empty;
        private int _progress;
        private int _total;
        private DateTime? _lastIndexedAt;

        public bool IsIndexing => _isIndexing;

        private const int BatchSize = 10;

        public DocumentIndexerService(
            IServiceScopeFactory scopeFactory,
            IWeaviateService weaviateService,
            IEmbeddingService embeddingService,
            ILogger<DocumentIndexerService> logger)
        {
            _scopeFactory = scopeFactory;
            _weaviateService = weaviateService;
            _embeddingService = embeddingService;
            _logger = logger;
        }

        public async Task<IndexingStatus> GetStatusAsync()
        {
            var productCount = await _weaviateService.GetDocumentCountAsync("Products");
            var navCount = await _weaviateService.GetDocumentCountAsync("WebsiteNavigation");
            var customerCount = await _weaviateService.GetDocumentCountAsync("Customers");
            var orderCount = await _weaviateService.GetDocumentCountAsync("Orders");

            return new IndexingStatus
            {
                IsIndexing = _isIndexing,
                CurrentCollection = _currentCollection,
                Progress = _progress,
                Total = _total,
                LastIndexedAt = _lastIndexedAt,
                DocumentCounts = new Dictionary<string, int>
                {
                    ["Products"] = productCount,
                    ["WebsiteNavigation"] = navCount,
                    ["Customers"] = customerCount,
                    ["Orders"] = orderCount
                }
            };
        }

        public async Task<IndexingStats> IndexProductsAsync(bool forceReindex = false)
        {
            var stats = new IndexingStats();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                _isIndexing = true;
                _currentCollection = "Products";

                await _weaviateService.EnsureCollectionExistsAsync("Products");

                if (forceReindex)
                {
                    await _weaviateService.DeleteCollectionAsync("Products");
                    await _weaviateService.EnsureCollectionExistsAsync("Products");
                }

                using var scope = _scopeFactory.CreateScope();
                var productDbContext = scope.ServiceProvider.GetRequiredService<ProductDbContext>();

                var products = await productDbContext.Products
                    .ToListAsync();

                _total = products.Count;
                _progress = 0;

                _logger.LogInformation("Starting to index {Count} products", products.Count);

                for (int i = 0; i < products.Count; i += BatchSize)
                {
                    var batch = products.Skip(i).Take(BatchSize).ToList();
                    var documents = new List<DocumentChunk>();

                    var productDocs = batch.Select(product =>
                    {
                        return new ProductDocument
                        {
                            ProductId = product.ProdId,
                            ArticleId = product.ArtId,
                            Name = product.ArtName,
                            AttributeCode = product.AttrCode,
                            AttributeDescription = product.AttrDescription,
                            PriceSales = product.PriceSales,
                            CurrentPrice = product.CurrentPrice,
                            Vat = product.Vat
                        };
                    }).ToList();

                    var contents = productDocs.Select(p => p.ToSearchableContent()).ToList();

                    try
                    {
                        var embeddings = await _embeddingService.GetEmbeddingsAsync(contents);

                        for (int j = 0; j < productDocs.Count; j++)
                        {
                            var doc = productDocs[j];
                            documents.Add(new DocumentChunk
                            {
                                Id = $"product_{doc.ProductId}",
                                Content = contents[j],
                                Embedding = embeddings[j],
                                DocumentType = "Product",
                                Metadata = new Dictionary<string, object>
                                {
                                    ["productId"] = doc.ProductId,
                                    ["articleId"] = doc.ArticleId,
                                    ["name"] = doc.Name,
                                    ["attributeCode"] = doc.AttributeCode,
                                    ["attributeDescription"] = doc.AttributeDescription,
                                    ["priceSales"] = doc.PriceSales,
                                    ["currentPrice"] = doc.CurrentPrice,
                                    ["vat"] = (double)doc.Vat
                                }
                            });
                        }

                        await _weaviateService.UpsertDocumentsBatchAsync("Products", documents);
                        stats.DocumentsIndexed += documents.Count;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error indexing batch starting at {Index}", i);
                        stats.Errors += batch.Count;
                    }

                    _progress = Math.Min(i + BatchSize, products.Count);
                }

                _lastIndexedAt = DateTime.UtcNow;
                _logger.LogInformation("Indexed {Count} products successfully", stats.DocumentsIndexed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error indexing products");
                throw;
            }
            finally
            {
                _isIndexing = false;
                _currentCollection = string.Empty;
                stopwatch.Stop();
                stats.TimeMs = stopwatch.ElapsedMilliseconds;
            }

            return stats;
        }

        public async Task<IndexingStats> IndexWebsiteNavigationAsync(bool forceReindex = false)
        {
            var stats = new IndexingStats();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                _isIndexing = true;
                _currentCollection = "WebsiteNavigation";

                await _weaviateService.EnsureCollectionExistsAsync("WebsiteNavigation");

                if (forceReindex)
                {
                    await _weaviateService.DeleteCollectionAsync("WebsiteNavigation");
                    await _weaviateService.EnsureCollectionExistsAsync("WebsiteNavigation");
                }

                var navigationDocs = GetWebsiteNavigationDocuments();
                _total = navigationDocs.Count;
                _progress = 0;

                _logger.LogInformation("Starting to index {Count} navigation documents", navigationDocs.Count);

                var contents = navigationDocs.Select(n => n.ToSearchableContent()).ToList();
                var embeddings = await _embeddingService.GetEmbeddingsAsync(contents);

                var documents = new List<DocumentChunk>();
                for (int i = 0; i < navigationDocs.Count; i++)
                {
                    var nav = navigationDocs[i];
                    documents.Add(new DocumentChunk
                    {
                        Id = $"nav_{nav.Path.Replace("/", "_")}",
                        Content = contents[i],
                        Embedding = embeddings[i],
                        DocumentType = "Navigation",
                        Metadata = new Dictionary<string, object>
                        {
                            ["pageName"] = nav.PageName,
                            ["path"] = nav.Path,
                            ["features"] = string.Join(", ", nav.Features)
                        }
                    });
                }

                await _weaviateService.UpsertDocumentsBatchAsync("WebsiteNavigation", documents);
                stats.DocumentsIndexed = documents.Count;

                _lastIndexedAt = DateTime.UtcNow;
                _logger.LogInformation("Indexed {Count} navigation documents successfully", stats.DocumentsIndexed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error indexing website navigation");
                throw;
            }
            finally
            {
                _isIndexing = false;
                _currentCollection = string.Empty;
                stopwatch.Stop();
                stats.TimeMs = stopwatch.ElapsedMilliseconds;
            }

            return stats;
        }

        public async Task<IndexingStats> IndexCustomersAsync(bool forceReindex = false)
        {
            var stats = new IndexingStats();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                _isIndexing = true;
                _currentCollection = "Customers";

                await _weaviateService.EnsureCollectionExistsAsync("Customers");

                if (forceReindex)
                {
                    await _weaviateService.DeleteCollectionAsync("Customers");
                    await _weaviateService.EnsureCollectionExistsAsync("Customers");
                }

                using var scope = _scopeFactory.CreateScope();
                var customerDbContext = scope.ServiceProvider.GetRequiredService<CustomerDbContext>();

                var customers = await customerDbContext.Customers
                    .ToListAsync();

                _total = customers.Count;
                _progress = 0;

                _logger.LogInformation("Starting to index {Count} customers", customers.Count);

                for (int i = 0; i < customers.Count; i += BatchSize)
                {
                    var batch = customers.Skip(i).Take(BatchSize).ToList();
                    var documents = new List<DocumentChunk>();

                    var customerDocs = batch.Select(customer =>
                    {
                        return new CustomerDocument
                        {
                            CustomerId = customer.CustId,
                            CompanyId = 0, // Not available in Customer table
                            CustomerNumber = customer.CustomerUuid ?? "",
                            Name = $"{customer.CustDesc1} {customer.CustDesc2}".Trim(),
                            Description = customer.CustDesc2 ?? "",
                            Email = "", // Not available in this table
                            Phone = "", // Not available in this table
                            InvoiceAddress = customer.InvAdress ?? "",
                            InvoiceCity = customer.InvCity ?? "",
                            InvoiceZipcode = customer.InvZipcode ?? "",
                            PurchaseSum = customer.PurchaseSum ?? 0,
                            PurchaseCount = customer.PurchaseCnt ?? 0,
                            IsActive = true, // All customers in this table are active
                            CustomerUuid = Guid.TryParse(customer.CustomerUuid, out var uuid) ? uuid : Guid.Empty
                        };
                    }).ToList();

                    var contents = customerDocs.Select(c => c.ToSearchableContent()).ToList();

                    try
                    {
                        var embeddings = await _embeddingService.GetEmbeddingsAsync(contents);

                        for (int j = 0; j < customerDocs.Count; j++)
                        {
                            var doc = customerDocs[j];
                            documents.Add(new DocumentChunk
                            {
                                Id = $"customer_{doc.CustomerId}",
                                Content = contents[j],
                                Embedding = embeddings[j],
                                DocumentType = "Customer",
                                Metadata = new Dictionary<string, object>
                                {
                                    ["customerId"] = doc.CustomerId,
                                    ["customerNumber"] = doc.CustomerNumber,
                                    ["name"] = doc.Name,
                                    ["email"] = doc.Email,
                                    ["phone"] = doc.Phone,
                                    ["purchaseSum"] = (double)doc.PurchaseSum,
                                    ["purchaseCount"] = doc.PurchaseCount
                                }
                            });
                        }

                        await _weaviateService.UpsertDocumentsBatchAsync("Customers", documents);
                        stats.DocumentsIndexed += documents.Count;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error indexing batch starting at {Index}", i);
                        stats.Errors += batch.Count;
                    }

                    _progress = Math.Min(i + BatchSize, customers.Count);
                }

                _lastIndexedAt = DateTime.UtcNow;
                _logger.LogInformation("Indexed {Count} customers successfully", stats.DocumentsIndexed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error indexing customers");
                throw;
            }
            finally
            {
                _isIndexing = false;
                _currentCollection = string.Empty;
                stopwatch.Stop();
                stats.TimeMs = stopwatch.ElapsedMilliseconds;
            }

            return stats;
        }

        public async Task<IndexingStats> IndexOrdersAsync(bool forceReindex = false)
        {
            var stats = new IndexingStats();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                _isIndexing = true;
                _currentCollection = "Orders";

                await _weaviateService.EnsureCollectionExistsAsync("Orders");

                if (forceReindex)
                {
                    await _weaviateService.DeleteCollectionAsync("Orders");
                    await _weaviateService.EnsureCollectionExistsAsync("Orders");
                }

                using var scope = _scopeFactory.CreateScope();
                var orderDbContext = scope.ServiceProvider.GetRequiredService<OrderDbContext>();
                var productDbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                // Get total count for progress tracking
                var totalOrders = await orderDbContext.OutOrders.CountAsync();
                _total = totalOrders;
                _progress = 0;

                _logger.LogInformation("Starting to index {Count} orders", totalOrders);

                // Process orders in batches to avoid loading millions of rows at once
                const int OrderBatchSize = 100;  // Process 100 orders at a time

                for (int i = 0; i < totalOrders; i += OrderBatchSize)
                {
                    // Fetch only this batch of orders
                    var orderBatch = await orderDbContext.OutOrders
                        .OrderBy(o => o.outorder)
                        .Skip(i)
                        .Take(OrderBatchSize)
                        .ToListAsync();

                    if (!orderBatch.Any())
                        break;

                    var orderIds = orderBatch.Select(o => o.outorder).ToList();

                    // Fetch only the rows for this batch of orders
                    var orderRows = await orderDbContext.OutOrderRows
                        .Where(r => orderIds.Contains(r.outorder))
                        .ToListAsync();

                    var orderRowsGrouped = orderRows
                        .GroupBy(r => r.outorder)
                        .ToDictionary(g => g.Key, g => g.ToList());

                    // Get article IDs only for this batch
                    var articleIds = orderRows
                        .Where(r => r.art_id.HasValue && r.art_id > 0)
                        .Select(r => r.art_id!.Value)
                        .Distinct()
                        .ToList();

                    // Fetch article info only for products in this batch
                    Dictionary<int, dynamic> articles;
                    if (articleIds.Any())
                    {
                        articles = (await productDbContext.articles
                            .Where(a => articleIds.Contains(a.art_id))
                            .Select(a => new { a.art_id, a.artname, a.art_no })
                            .ToListAsync())
                            .ToDictionary(a => a.art_id, a => (dynamic)new { a.artname, a.art_no });
                    }
                    else
                    {
                        articles = new Dictionary<int, dynamic>();
                    }

                    // Process in smaller sub-batches for embedding
                    for (int j = 0; j < orderBatch.Count; j += BatchSize)
                    {
                        var subBatch = orderBatch.Skip(j).Take(BatchSize).ToList();
                        var documents = new List<DocumentChunk>();

                        var orderDocs = subBatch.Select(order =>
                        {
                            var rows = orderRowsGrouped.TryGetValue(order.outorder, out var r) ? r : new List<OutOrderRow>();

                            var products = rows.Select(row =>
                            {
                                string productName = "Unknown Product";
                                string articleNumber = "";

                                if (row.art_id.HasValue && row.art_id > 0 && articles.TryGetValue(row.art_id.Value, out var article))
                                {
                                    productName = article.artname;
                                    articleNumber = article.art_no;
                                }

                                return new OrderProductInfo
                                {
                                    ArticleId = row.art_id,
                                    ProductName = productName,
                                    ArticleNumber = articleNumber,
                                    Quantity = row.qty,
                                    Price = row.price_incvat,
                                    Discount = row.discount
                                };
                            }).ToList();

                            return new OrderDocument
                            {
                                OrderId = order.outorder,
                                CompanyId = 0,
                                CustomerId = order.cust_id,
                                CustomerName = $"{order.cust_desc1} {order.cust_desc2}".Trim(),
                                OrderDate = order.orderdate,
                                MinDeliveryDate = order.min_del_date,
                                TotalValue = order.tot_value,
                                Discount = order.discount,
                                DeliveryCity = order.del_city ?? "",
                                InvoiceCity = order.inv_city ?? "",
                                CampaignId = order.camp_id,
                                BundleId = order.bundle_id,
                                Products = products
                            };
                        }).ToList();

                        var contents = orderDocs.Select(o => o.ToSearchableContent()).ToList();

                        try
                        {
                            var embeddings = await _embeddingService.GetEmbeddingsAsync(contents);

                            for (int k = 0; k < orderDocs.Count; k++)
                            {
                                var doc = orderDocs[k];
                                documents.Add(new DocumentChunk
                                {
                                    Id = $"order_{doc.OrderId}",
                                    Content = contents[k],
                                    Embedding = embeddings[k],
                                    DocumentType = "Order",
                                    Metadata = new Dictionary<string, object>
                                    {
                                        ["orderId"] = doc.OrderId,
                                        ["customerId"] = doc.CustomerId,
                                        ["customerName"] = doc.CustomerName,
                                        ["orderDate"] = doc.OrderDate.ToString("yyyy-MM-dd"),
                                        ["totalValue"] = doc.TotalValue,
                                        ["productCount"] = doc.Products.Count
                                    }
                                });
                            }

                            await _weaviateService.UpsertDocumentsBatchAsync("Orders", documents);
                            stats.DocumentsIndexed += documents.Count;
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error indexing sub-batch at order batch {Index}, sub-batch {SubIndex}", i, j);
                            stats.Errors += subBatch.Count;
                        }
                    }

                    _progress = Math.Min(i + OrderBatchSize, totalOrders);
                    _logger.LogInformation("Indexed {Progress}/{Total} orders", _progress, totalOrders);
                }

                _lastIndexedAt = DateTime.UtcNow;
                _logger.LogInformation("Indexed {Count} orders successfully", stats.DocumentsIndexed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error indexing orders");
                throw;
            }
            finally
            {
                _isIndexing = false;
                _currentCollection = string.Empty;
                stopwatch.Stop();
                stats.TimeMs = stopwatch.ElapsedMilliseconds;
            }

            return stats;
        }

        private static List<WebsiteNavigationDocument> GetWebsiteNavigationDocuments()
        {
            return new List<WebsiteNavigationDocument>
            {
                new()
                {
                    PageName = "Home",
                    Path = "/",
                    Description = "The home page displays sales predictions including expected sales for tomorrow and this week. It provides quick navigation links to Campaigns and Orders sections.",
                    Features = new List<string> { "Sales predictions", "Tomorrow's expected sales", "Weekly expected sales", "Quick links to Campaigns and Orders" }
                },
                new()
                {
                    PageName = "Products",
                    Path = "/products",
                    Description = "The products page displays the product catalog with advanced search capabilities. You can search by product ID, article ID, name, attribute code, description, or sales price. View and edit product details including prices, attributes, and descriptions. Products can be updated or deleted directly from this page with pagination support.",
                    Features = new List<string> { "Product catalog", "Search by multiple attributes", "View product details", "Edit prices and attributes", "Update and delete products", "Paginated results" }
                },
                new()
                {
                    PageName = "Customers",
                    Path = "/customers",
                    Description = "The customers page manages customer information with search functionality. Search customers by ID, firstname, lastname, city, zipcode, or address. View and edit customer details including names, addresses, and location information. Customers can be updated or deleted with pagination support.",
                    Features = new List<string> { "Customer management", "Search by multiple attributes", "View customer details", "Edit customer information", "Update addresses and contact info", "Delete customers", "Paginated results" }
                },
                new()
                {
                    PageName = "Orders",
                    Path = "/orders",
                    Description = "The orders page displays order information with search and detailed view capabilities. Search orders by ID to find specific orders. View order details including customer information, order date, and total value. Expand orders to see individual order rows with article details, quantities, and prices. Orders are displayed with pagination.",
                    Features = new List<string> { "Order management", "Search by order ID", "View order details", "Expandable order rows", "View article quantities and prices", "Paginated results" }
                },
                new()
                {
                    PageName = "Campaigns",
                    Path = "/campaigns",
                    Description = "The campaigns page allows creation of new marketing campaigns and promotional offers. Create campaigns with name, code, description, start and end dates. Set price reductions as fixed amounts or percentages. Campaigns can be configured with URL parameters for quick setup.",
                    Features = new List<string> { "Create campaigns", "Set campaign name and code", "Configure start and end dates", "Set price reductions", "Configure percentage discounts", "URL parameter support" }
                },
                new()
                {
                    PageName = "Campaign Search",
                    Path = "/campaigns/search",
                    Description = "The campaign search page allows you to search and find existing campaigns in the system.",
                    Features = new List<string> { "Search campaigns", "Find existing campaigns" }
                },
                new()
                {
                    PageName = "Campaign Update",
                    Path = "/campaigns/update",
                    Description = "The campaign update page allows you to modify existing campaign details and settings.",
                    Features = new List<string> { "Update campaigns", "Modify campaign details" }
                },
                new()
                {
                    PageName = "Web",
                    Path = "/web",
                    Description = "The web section is currently under construction. This page will handle web-related features and settings.",
                    Features = new List<string> { "Under construction" }
                },
                new()
                {
                    PageName = "Finance",
                    Path = "/finance",
                    Description = "The finance section is currently under construction. This page will manage financial data, reports, and transactions.",
                    Features = new List<string> { "Under construction" }
                },
                new()
                {
                    PageName = "Configuration",
                    Path = "/configuration",
                    Description = "The configuration section is currently under construction. This page will handle system settings and configurations.",
                    Features = new List<string> { "Under construction" }
                },
                new()
                {
                    PageName = "Admin",
                    Path = "/admin",
                    Description = "The admin section is currently under construction. This page will provide administrative controls and user management.",
                    Features = new List<string> { "Under construction" }
                },
                new()
                {
                    PageName = "Developer",
                    Path = "/developer",
                    Description = "The developer section is currently under construction. This page will provide developer tools and debugging features.",
                    Features = new List<string> { "Under construction" }
                },
                new()
                {
                    PageName = "In-Store",
                    Path = "/in-store",
                    Description = "The in-store section is currently under construction. This page will manage in-store operations and point-of-sale features.",
                    Features = new List<string> { "Under construction" }
                },
                new()
                {
                    PageName = "Warehouse",
                    Path = "/warehouse",
                    Description = "The warehouse section is currently under construction. This page will handle inventory management and warehouse operations.",
                    Features = new List<string> { "Under construction" }
                }
            };
        }
    }
}
