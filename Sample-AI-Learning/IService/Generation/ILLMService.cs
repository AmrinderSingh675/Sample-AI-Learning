namespace Sample_AI_Learning
{
    public interface ILLMService
    {
        Task<string> GenerateAsync(string question, string context);
    }
}
