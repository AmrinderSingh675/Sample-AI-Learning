namespace Sample_AI_Learning.CommonService
{
    public interface IQueryRewriterService
    {
        Task<string> RewriteAsync(string question);
    }
}
