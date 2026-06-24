namespace Sample_AI_Learning.CommonService
{
    public interface IVectorSearchService
    {
        Task<List<DocumentSearchResult>> SearchAsync(string userQuery, int topK = 5);
    }
}
