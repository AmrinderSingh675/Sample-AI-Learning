using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace Sample_AI_Learning.Plugins
{
    public class WebSearchPlugin
    {
        private readonly IWebSearchService _webSearchService;

        public WebSearchPlugin(IWebSearchService webSearchService)
        {
            _webSearchService = webSearchService;
        }

        [KernelFunction, Description("Searches the live internet for recent events, news, or public information not found in internal documents.")]
        public async Task<string> SearchTheWeb(
            [Description("The search engine query")] string query)
        {
            Console.WriteLine("******** WEB SEARCH PLUGIN ********");
            Console.WriteLine(query);

            var webResults = await _webSearchService.SearchAsync(query);
            return string.Join("\n", webResults);
        }
    }
}