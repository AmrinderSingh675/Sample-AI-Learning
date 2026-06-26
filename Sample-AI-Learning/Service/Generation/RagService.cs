using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;

namespace Sample_AI_Learning.RAGService
{
    public class RagService : IRagService
    {
        private readonly Kernel _kernel;

        public RagService(Kernel kernel)
        {
            _kernel = kernel;
        }

        public async Task<string> AskAsync(string question)
        {
            var chatHistory = new ChatHistory();
            chatHistory.AddSystemMessage("You are an advanced AI Router. Determine if you need to look at internal documentation, search the web, or answer directly. Always use your tools when external knowledge is requested.");
            chatHistory.AddUserMessage(question);

            // Enable automatic tool selection and invocation
            PromptExecutionSettings settings = new()
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };

            var chatCompletionService = _kernel.GetRequiredService<IChatCompletionService>();

            // The kernel will analyze the question, call the plugin methods if needed,
            // append the tool results back into context, and generate the final answer.
            var response = await chatCompletionService.GetChatMessageContentAsync(
                chatHistory,
                settings,
                _kernel);

            return response.ToString();
        }
    }
}


//using Microsoft.EntityFrameworkCore;
//using Microsoft.SemanticKernel;
//using Pgvector;
//using Pgvector.EntityFrameworkCore;
//using Sample_AI_Learning.CommonService;

//namespace Sample_AI_Learning.RAGService
//{
//    public class RagService : IRagService
//    {
//        private readonly AppDbContext _context;
//        private readonly ILLMService _llmService;
//        private readonly IVectorSearchService _vectorSearchService;
//        private readonly IWebSearchService _webSearchService;
//        public RagService(
//            AppDbContext context,
//            ILLMService llmService,
//            IVectorSearchService vectorSearchService,
//            IWebSearchService webSearchService)
//        {
//            _context = context;
//            _llmService = llmService;
//            _vectorSearchService = vectorSearchService;
//            _webSearchService = webSearchService;
//        }

//        public async Task<string> AskAsync(string question)
//        {
//            var searchResults = await _vectorSearchService.SearchAsync(question);

//            var webResults = await _webSearchService.SearchAsync(question);

//            var context = string.Join("\n\n", searchResults.Select(x => x.Document.content));

//            var webContext = string.Join("\n", webResults);

//            var combinedContext = $"Database Context:\n{context}\n\nWeb Context:\n{webContext}";

//            //var queryVector = await _embeddingService.GetEmbeddingAsync(question);
//            //var results = await _context.Documents
//            //    .OrderBy(x => x.embedding.CosineDistance(new Vector(queryVector)))
//            //    .Take(5)
//            //    .ToListAsync();
//            //var context = string.Join("\n\n", results.Select(x => x.content));

//            return await _llmService.GenerateAsync(question, combinedContext);
//        }
//    }
//}
