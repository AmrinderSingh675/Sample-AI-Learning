
using System.Net.Http.Json;
namespace Sample_AI_Learning.CommonService
{
    public class QueryRewriterService : IQueryRewriterService
    {
        
        private readonly HttpClient _http;
        public QueryRewriterService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string> RewriteAsync(string question)
        {
            var prompt = PromptBuilder.BuildPromptRewriteAsync(question);

            var response = await _http.PostAsJsonAsync(
                "http://localhost:11434/api/generate",
                new
                {
                    model = "llama3",
                    prompt = prompt,
                    stream = false
                });

            var result = await response.Content
                .ReadFromJsonAsync<OllamaResponse>();

            return result?.response?.Trim() ?? question;
        }
    }
}
