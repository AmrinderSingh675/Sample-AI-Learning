
using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using Sample_AI_Learning.CommonService;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Sample_AI_Learning
{
    public class DocumentService : IDocumentService
    {
        private readonly AppDbContext _context;
        private readonly IEmbeddingService _embeddingService;
        private readonly ILLMService _llmService;
        private readonly ITextChunkerService _chunkerService;
        private readonly IVectorSearchService _vectorSearchService;

        public DocumentService(
            AppDbContext context,
            IEmbeddingService embeddingService,
            ILLMService llmService,
            ITextChunkerService chunkerService,
            IVectorSearchService vectorSearchService)
        {
            _context = context;
            _embeddingService = embeddingService;
            _llmService = llmService;
            _chunkerService = chunkerService;
            _vectorSearchService = vectorSearchService;
        }

        public async Task AddDocumentAsync(Document doc)
        {
            _context.Documents.Add(doc);
            await _context.SaveChangesAsync();
        }

        //Chunking and Processing Flow
        public async Task ProcessAndIngestDocumentAsync(string fullContent, string sourceName, string? metadataJson = null)
        {
            //Break text into semantic chunks
            var textChunks = _chunkerService.SplitText(fullContent);

            var validChunks = textChunks.Select(c => c?.Replace("\0", string.Empty)) // Remove null characters
                                .Where(c => !string.IsNullOrWhiteSpace(c))
                                .ToList();

            if (!validChunks.Any())
                return;

            var createdAt = DateTime.UtcNow;
            var tasks = textChunks.Select(async (chunk, i) =>
            {
                var vectorArray = await _embeddingService.GetEmbeddingAsync(chunk);

                return new Document
                {
                    content = chunk,
                    embedding = new Vector(vectorArray),
                    source = sourceName,
                    chunk_index = i,
                    createdat = createdAt,
                    metadata = metadataJson ?? "{}"
                };
            });

            var documents = await Task.WhenAll(tasks);

            _context.Documents.AddRange(documents);
            await _context.SaveChangesAsync();
        }

        //public async Task<List<DocumentSearchResult>> SearchAsync(string query)
        //{
        //    var queryVector = await GetVector(query);

        //    //filter the chunks strictly
        //    var results = await GetStrictResults(queryVector);

        //    if (!results.Any())
        //    {
        //        results = await GetFallbackResults(queryVector);
        //    }
        //    return results;
        //}

        public async Task<string> AskAsync(string question)
        {
            //Retrieve relevant chunks
            //var relevantChunks = await SearchAsync(question);
            var relevantChunkList = await _vectorSearchService.SearchAsync(question);
            if (!relevantChunkList.Any())
            {
                return "No relevant context found in the database to answer this question.";
            }

           var relevantChunks =  relevantChunkList.Select(x => x.DocumentDTO.content);
            //Build out context window with structural indicators
            var prompt = PromptBuilder.Build(question, relevantChunks);

            //Fire to Phi-3 mini via Ollama
            return await _llmService.GenerateAsync(question, prompt);
        }


        //public async Task<Vector> GetVector(string query)
        //{
        //    return new Vector(await _embeddingService.GetEmbeddingAsync(query));
        //}

        //public async Task<List<DocumentSearchResult>> GetStrictResults(Vector queryVector)
        //{
        //    return await _context.Documents
        //        .Select(x => new DocumentSearchResult
        //        {
        //            Document = x,
        //            Distance = x.embedding.CosineDistance(queryVector)
        //        })
        //        .OrderBy(x => x.Distance)
        //        .Where(x => x.Distance < 0.75)
        //        .Take(5)
        //        .ToListAsync();
        //}

        //public async Task<List<DocumentSearchResult>> GetFallbackResults(Vector queryVector)
        //{
        //    return await _context.Documents
        //        .Select(x => new DocumentSearchResult
        //        {
        //            Document = x,
        //            Distance = x.embedding.CosineDistance(queryVector)
        //        })
        //        .OrderBy(x => x.Distance)
        //        .Take(5)
        //        .ToListAsync();
        //}

    }
}
