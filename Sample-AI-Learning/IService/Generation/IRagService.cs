namespace Sample_AI_Learning.RAGService
{
    public interface IRagService
    {
        Task<string> AskAsync(string question);
    }
}
