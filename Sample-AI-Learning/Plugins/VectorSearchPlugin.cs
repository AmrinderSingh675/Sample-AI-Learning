using System.ComponentModel;
using Microsoft.SemanticKernel;
using Sample_AI_Learning.CommonService;

namespace Sample_AI_Learning.Plugins
{
    public class VectorSearchPlugin
    {
        private readonly IVectorSearchService _vectorSearchService;

        public VectorSearchPlugin(IVectorSearchService vectorSearchService)
        {
            _vectorSearchService = vectorSearchService;
        }

        [KernelFunction, Description("Searches the internal company knowledge base and uploaded PDF documentation for technical answers.")]
        public async Task<string> SearchInternalDocs(
            [Description("The optimized search query related to internal documentation")] string query)
        {
            Console.WriteLine("******** INTERNAL DOC PLUGIN ********");
            Console.WriteLine(query);

            var results = await _vectorSearchService.SearchAsync(query, topK: 3);

            if (!results.Any()) return "No internal documentation found for this query.";

            return string.Join("\n\n", results.Select(x => x.DocumentDTO.content));
        }
    }
}