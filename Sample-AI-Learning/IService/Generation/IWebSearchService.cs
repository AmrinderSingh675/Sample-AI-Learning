namespace Sample_AI_Learning
{
    public interface IWebSearchService
    {
        Task<List<string>> SearchAsync(string query);
    }
}
