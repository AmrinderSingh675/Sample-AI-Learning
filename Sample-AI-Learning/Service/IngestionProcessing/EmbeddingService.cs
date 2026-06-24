

using System.Net.Http;
using System.Text;
using System.Text.Json;
namespace Sample_AI_Learning
{
    public class EmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;

        public EmbeddingService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            var requestBody = new
            {
                model = "nomic-embed-text",
                prompt = text
            };

            var json = JsonSerializer.Serialize(requestBody);

            var response = await _httpClient.PostAsync(
                "http://localhost:11434/api/embeddings",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            response.EnsureSuccessStatusCode();

            var responseString = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseString);

            var embeddingArray = doc.RootElement
                .GetProperty("embedding");

            var embedding = new float[embeddingArray.GetArrayLength()];

            int i = 0;
            foreach (var item in embeddingArray.EnumerateArray())
            {
                embedding[i++] = item.GetSingle();
            }

            return embedding;
        }

    }
}
