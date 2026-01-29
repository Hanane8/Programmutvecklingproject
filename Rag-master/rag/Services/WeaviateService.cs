using System.Net.Http.Json;
using System.Text.Json;
using ViskAnna.Rag.Models;

namespace ViskAnna.Rag.Services
{
    public interface IWeaviateService
    {
        Task<bool> EnsureCollectionExistsAsync(string collectionName);
        Task<bool> UpsertDocumentAsync(string collection, DocumentChunk document);
        Task<bool> UpsertDocumentsBatchAsync(string collection, List<DocumentChunk> documents);
        Task<List<WeaviateSearchResult>> SemanticSearchAsync(List<double> queryVector, string collection, int limit = 5);
        Task<bool> DeleteCollectionAsync(string collectionName);
        Task<int> GetDocumentCountAsync(string collection);
        Task<bool> IsHealthyAsync();
    }

    public class WeaviateService : IWeaviateService
    {
        private readonly HttpClient _client;
        private readonly ILogger<WeaviateService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public WeaviateService(IHttpClientFactory httpClientFactory, ILogger<WeaviateService> logger)
        {
            _client = httpClientFactory.CreateClient("WeaviateClient");
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<bool> IsHealthyAsync()
        {
            try
            {
                var response = await _client.GetAsync("/v1/.well-known/ready");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Weaviate health check failed");
                return false;
            }
        }

        public async Task<bool> EnsureCollectionExistsAsync(string collectionName)
        {
            try
            {
                var schemaResponse = await _client.GetAsync("/v1/schema");
                if (!schemaResponse.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to get Weaviate schema");
                    return false;
                }

                var schema = await schemaResponse.Content.ReadFromJsonAsync<WeaviateSchemaResponse>(_jsonOptions);
                var exists = schema?.Classes?.Any(c => c.ClassName.Equals(collectionName, StringComparison.OrdinalIgnoreCase)) ?? false;

                if (exists)
                {
                    _logger.LogInformation("Collection {Collection} already exists", collectionName);
                    return true;
                }

                var createRequest = new WeaviateCreateClassRequest
                {
                    ClassName = collectionName,
                    Vectorizer = "none",
                    Properties = new List<WeaviateProperty>
                    {
                        new() { Name = "content", DataType = new List<string> { "text" } },
                        new() { Name = "documentType", DataType = new List<string> { "text" } },
                        new() { Name = "metadata", DataType = new List<string> { "text" } }
                    }
                };

                var response = await _client.PostAsJsonAsync("/v1/schema", createRequest, _jsonOptions);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Created collection {Collection}", collectionName);
                    return true;
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to create collection {Collection}: {Error}", collectionName, error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ensuring collection {Collection} exists", collectionName);
                return false;
            }
        }

        public async Task<bool> UpsertDocumentAsync(string collection, DocumentChunk document)
        {
            try
            {
                var weaviateObj = new WeaviateObject
                {
                    ClassName = collection,
                    Id = GenerateUuid(document.Id),
                    Properties = new Dictionary<string, object>
                    {
                        ["content"] = document.Content,
                        ["documentType"] = document.DocumentType,
                        ["metadata"] = JsonSerializer.Serialize(document.Metadata, _jsonOptions)
                    },
                    Vector = document.Embedding
                };

                var response = await _client.PostAsJsonAsync("/v1/objects", weaviateObj, _jsonOptions);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                if (response.StatusCode == System.Net.HttpStatusCode.UnprocessableEntity)
                {
                    var putResponse = await _client.PutAsJsonAsync($"/v1/objects/{collection}/{weaviateObj.Id}", weaviateObj, _jsonOptions);
                    return putResponse.IsSuccessStatusCode;
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to upsert document {Id}: {Error}", document.Id, error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting document {Id}", document.Id);
                return false;
            }
        }

        public async Task<bool> UpsertDocumentsBatchAsync(string collection, List<DocumentChunk> documents)
        {
            try
            {
                var objects = documents.Select(doc => new WeaviateObject
                {
                    ClassName = collection,
                    Id = GenerateUuid(doc.Id),
                    Properties = new Dictionary<string, object>
                    {
                        ["content"] = doc.Content,
                        ["documentType"] = doc.DocumentType,
                        ["metadata"] = JsonSerializer.Serialize(doc.Metadata, _jsonOptions)
                    },
                    Vector = doc.Embedding
                }).ToList();

                var batchRequest = new { objects };
                var response = await _client.PostAsJsonAsync("/v1/batch/objects", batchRequest, _jsonOptions);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Batch upserted {Count} documents to {Collection}", documents.Count, collection);
                    return true;
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Batch upsert failed: {Error}", error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error batch upserting documents");
                return false;
            }
        }

        public async Task<List<WeaviateSearchResult>> SemanticSearchAsync(List<double> queryVector, string collection, int limit = 5)
        {
            try
            {
                var vectorString = string.Join(",", queryVector.Select(v => v.ToString(System.Globalization.CultureInfo.InvariantCulture)));

                var graphqlQuery = new WeaviateGraphQLRequest
                {
                    Query = $@"
                    {{
                        Get {{
                            {collection}(
                                nearVector: {{ vector: [{vectorString}] }}
                                limit: {limit}
                            ) {{
                                content
                                documentType
                                metadata
                                _additional {{
                                    id
                                    distance
                                    certainty
                                }}
                            }}
                        }}
                    }}"
                };

                var response = await _client.PostAsJsonAsync("/v1/graphql", graphqlQuery, _jsonOptions);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Semantic search failed: {Error}", error);
                    return new List<WeaviateSearchResult>();
                }

                var result = await response.Content.ReadFromJsonAsync<WeaviateGraphQLResponse>(_jsonOptions);

                if (result?.Errors?.Any() == true)
                {
                    _logger.LogError("GraphQL errors: {Errors}", string.Join(", ", result.Errors.Select(e => e.Message)));
                    return new List<WeaviateSearchResult>();
                }

                if (result?.Data?.Get?.TryGetValue(collection, out var results) == true)
                {
                    return results;
                }

                return new List<WeaviateSearchResult>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing semantic search on {Collection}", collection);
                return new List<WeaviateSearchResult>();
            }
        }

        public async Task<bool> DeleteCollectionAsync(string collectionName)
        {
            try
            {
                var response = await _client.DeleteAsync($"/v1/schema/{collectionName}");

                if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogInformation("Deleted collection {Collection}", collectionName);
                    return true;
                }

                var error = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to delete collection {Collection}: {Error}", collectionName, error);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting collection {Collection}", collectionName);
                return false;
            }
        }

        public async Task<int> GetDocumentCountAsync(string collection)
        {
            try
            {
                var graphqlQuery = new WeaviateGraphQLRequest
                {
                    Query = $@"
                    {{
                        Aggregate {{
                            {collection} {{
                                meta {{
                                    count
                                }}
                            }}
                        }}
                    }}"
                };

                var response = await _client.PostAsJsonAsync("/v1/graphql", graphqlQuery, _jsonOptions);

                if (!response.IsSuccessStatusCode)
                {
                    return 0;
                }

                var content = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(content);

                if (doc.RootElement.TryGetProperty("data", out var data) &&
                    data.TryGetProperty("Aggregate", out var aggregate) &&
                    aggregate.TryGetProperty(collection, out var collectionData) &&
                    collectionData.GetArrayLength() > 0)
                {
                    var first = collectionData[0];
                    if (first.TryGetProperty("meta", out var meta) &&
                        meta.TryGetProperty("count", out var count))
                    {
                        return count.GetInt32();
                    }
                }

                return 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting document count for {Collection}", collection);
                return 0;
            }
        }

        private static string GenerateUuid(string id)
        {
            using var md5 = System.Security.Cryptography.MD5.Create();
            var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(id));
            return new Guid(hash).ToString();
        }
    }
}
