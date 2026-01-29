using ViskAnna.Rag.Services;

namespace ViskAnna.Rag.BackgroundServices
{
    public class IndexingBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<IndexingBackgroundService> _logger;
        private readonly TimeSpan _indexInterval;
        private readonly bool _indexOnStartup;

        public IndexingBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<IndexingBackgroundService> logger,
            IConfiguration configuration)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;

            var intervalMinutes = configuration.GetValue<int>("Indexing:IntervalMinutes", 30);
            _indexInterval = TimeSpan.FromMinutes(intervalMinutes);
            _indexOnStartup = configuration.GetValue<bool>("Indexing:IndexOnStartup", true);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Indexing background service started");

            if (_indexOnStartup)
            {
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

                if (!stoppingToken.IsCancellationRequested)
                {
                    await RunIndexingAsync(stoppingToken);
                }
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await Task.Delay(_indexInterval, stoppingToken);

                    if (!stoppingToken.IsCancellationRequested)
                    {
                        await RunIndexingAsync(stoppingToken);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in indexing background service");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }

            _logger.LogInformation("Indexing background service stopped");
        }

        private async Task RunIndexingAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Starting scheduled indexing run");

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var indexerService = scope.ServiceProvider.GetRequiredService<IDocumentIndexerService>();
                var weaviateService = scope.ServiceProvider.GetRequiredService<IWeaviateService>();

                var isHealthy = await weaviateService.IsHealthyAsync();
                if (!isHealthy)
                {
                    _logger.LogWarning("Weaviate is not healthy, skipping indexing");
                    return;
                }

                if (indexerService.IsIndexing)
                {
                    _logger.LogInformation("Indexing already in progress, skipping");
                    return;
                }

                var productStats = await indexerService.IndexProductsAsync();
                _logger.LogInformation(
                    "Products indexed: {Indexed}, Errors: {Errors}, Time: {Time}ms",
                    productStats.DocumentsIndexed,
                    productStats.Errors,
                    productStats.TimeMs);

                if (stoppingToken.IsCancellationRequested)
                    return;

                var navStats = await indexerService.IndexWebsiteNavigationAsync();
                _logger.LogInformation(
                    "Navigation indexed: {Indexed}, Errors: {Errors}, Time: {Time}ms",
                    navStats.DocumentsIndexed,
                    navStats.Errors,
                    navStats.TimeMs);

                _logger.LogInformation("Scheduled indexing run completed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during scheduled indexing");
            }
        }
    }
}
