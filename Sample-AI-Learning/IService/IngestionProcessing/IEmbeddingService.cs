using System.Text.Json;
using System.Text;

namespace Sample_AI_Learning
{
    public interface IEmbeddingService
    {
        Task<float[]> GetEmbeddingAsync(string text);
    }
}
