using System.Text;
using System.Linq;
namespace Sample_AI_Learning
{
    public static class PromptBuilder
    {
        public static string Build(string question, IEnumerable<string> relevantChunks)
        {
            var sb = new StringBuilder();

            sb.AppendLine("You are a retrieval-augmented AI assistant.");
            sb.AppendLine("Answer ONLY using the provided context.");
            sb.AppendLine("If the answer is not in the context, say: I don't know.");
            sb.AppendLine();

            sb.AppendLine("### CONTEXT:");

            foreach (var chunk in relevantChunks)
            {
                sb.AppendLine(chunk);
                sb.AppendLine("---");
            }

            sb.AppendLine();
            sb.AppendLine("### QUESTION:");
            sb.AppendLine(question);

            sb.AppendLine();
            sb.AppendLine("### ANSWER:");

            return sb.ToString();
        }

        public static string BuildPromptRewriteAsync(string question)
        {
            return $"""
                        You are an expert query rewriting system for a Retrieval-Augmented Generation (RAG) pipeline.

                        Rewrite the user question into a clear, specific, search-optimized query for vector search.

                        Rules:
                        - Preserve intent
                        - Expand technical terms
                        - Add missing context
                        - Remove ambiguity
                        - Do NOT answer the question

                        User question:
                        {question}

                        Return ONLY the rewritten query.
                    """;
        }
    }
}
