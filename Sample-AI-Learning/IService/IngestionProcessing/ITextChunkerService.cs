namespace Sample_AI_Learning
{
    public interface ITextChunkerService
    {
        //List<string> SplitText(string text, int maxTokens = 500, int overlapTokens = 100);
        List<string> SplitText(string text);
    }

}
