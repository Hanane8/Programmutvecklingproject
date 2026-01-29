namespace ExternalApi.Services;

public interface ISminkTrendService
{
    Task<string> GetRelatedTopicsAsync();
}