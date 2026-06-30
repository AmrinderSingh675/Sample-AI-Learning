using Microsoft.Extensions.VectorData;
using NpgsqlTypes;
using Pgvector;
namespace Sample_AI_Learning
{
    public class Document
    {
        public int id { get; set; }
        public string content { get; set; }
        public Vector embedding { get; set; } = default!;
        public string source { get; set; } = string.Empty;
        public int chunk_index { get; set; }
        public DateTime createdat { get; set; } = DateTime.UtcNow;
        public string? metadata { get; set; } // optional JSON (VERY useful later)
        public NpgsqlTsVector tsv { get; set; } = default!;
    }

    public class DocumentDTO
    {
        public int id { get; set; }
        public string content { get; set; }
        public string source { get; set; } = string.Empty;
        public int chunk_index { get; set; }
        public DateTime createdat { get; set; } = DateTime.UtcNow;
        public string? metadata { get; set; } // optional JSON (VERY useful later)
    }

    public class DocumentSearchResult
    {
        public DocumentDTO DocumentDTO { get; set; }
        public double VectorRank { get; set; }

        public double FtsRank { get; set; }

        public double RrfScore { get; set; }

        public double Distance { get; set; }
    }

    public class OllamaChatResponse
    {
        public OllamaMessage message { get; set; }
    }

    public class OllamaMessage
    {
        public string content { get; set; }
    }

    public class OllamaResponse
    {
        public string response { get; set; }
    }
}