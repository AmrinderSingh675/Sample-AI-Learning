
using Pgvector;
namespace Sample_AI_Learning
{
    public interface IDocumentService
    {
        //Task AddDocumentAsync(Document doc);
        //Task<List<Document>> SearchAsync(string query);

        Task AddDocumentAsync(Document doc);
        Task ProcessAndIngestDocumentAsync(string fullContent, string sourceName, string? metadataJson = null);
        //Task<List<DocumentSearchResult>> SearchAsync(string query);
        Task<string> AskAsync(string question);
    }
}
