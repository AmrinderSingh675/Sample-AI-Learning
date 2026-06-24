using System.Text.Json;
using System.Text;

namespace Sample_AI_Learning
{
    public class LLMService : ILLMService
    {
        private readonly HttpClient _httpClient;

        public LLMService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GenerateAsync(string question, string context)
        {
            var prompt = $@"
                    You are a helpful AI assistant.

                    Use the context below to answer the question.

                    Context:
                    {context}

                    Question:
                    {question}

                    Answer clearly and concisely:";

            var request = new
            {
                model = "phi3:mini",
                prompt,
                stream = false
            };

            var response = await _httpClient.PostAsync(
                "http://localhost:11434/api/generate",
                new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json")
            );

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);

            return doc.RootElement.GetProperty("response").GetString();
        }
    }
}
