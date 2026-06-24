
using Microsoft.SemanticKernel.Text;
using System.Text.RegularExpressions;
using System.Text;
namespace Sample_AI_Learning
{
    public class TextChunkerService : ITextChunkerService
    {

        public List<string> SplitText(string text)
        {
            // 1. Clean the text of null characters
            text = text.Replace("\0", string.Empty);

            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            // 2. Define your token targets
            // Most embedding models (like nomic-embed-text) max out at 2048 or 8192 tokens,
            // but chunks of 200-500 tokens are optimal for RAG retrieval accuracy.
            int maxTokensPerChunk = 500;
            int overlapTokens = 80;

            // 3. Use Semantic Kernel to split the text cleanly by lines first.
            // This prevents words from being awkwardly sliced in half.
#pragma warning disable SKEXP0050 // Type is for evaluation purposes only in older SK versions

            var lines = TextChunker.SplitPlainTextLines(text, maxTokensPerChunk);

            // 4. Combine those lines into paragraphs/chunks with the exact token overlap.
            var chunks = TextChunker.SplitPlainTextParagraphs(lines, maxTokensPerChunk, overlapTokens);

#pragma warning restore SKEXP0050

            return chunks;
        }

        //public List<string> SplitText(string text)
        //{
        //    // 1. Clean text
        //    text = text.Replace("\0", string.Empty);

        //    // 2. Split into sentences
        //    var sentences = Regex.Split(text, @"(?<=[\.!\?])\s+")
        //                         .Where(s => !string.IsNullOrWhiteSpace(s))
        //                         .ToList();

        //    var chunks = new List<string>();
        //    var current = new StringBuilder();

        //    foreach (var sentence in sentences)
        //    {
        //        // 3. Heuristic: max "semantic size" (NOT tokens)
        //        if (IsNewTopic(current.ToString(), sentence))
        //        {
        //            if (current.Length > 0)
        //            {
        //                chunks.Add(current.ToString().Trim());
        //                current.Clear();
        //            }
        //        }

        //        current.Append(sentence + " ");
        //    }

        //    if (current.Length > 0)
        //        chunks.Add(current.ToString().Trim());

        //    return chunks;
        //}

        //Simple semantic boundary detection
        //private bool IsNewTopic(string currentChunk, string nextSentence)
        //{
        //    if (string.IsNullOrWhiteSpace(currentChunk))
        //        return false;

        //    // Heuristic signals of topic shift:
        //    var lastWords = currentChunk.Split(' ').TakeLast(30);
        //    var nextWords = nextSentence.Split(' ').Take(30);

        //    int overlap = lastWords.Intersect(nextWords, StringComparer.OrdinalIgnoreCase).Count();

        //    // If very low overlap → likely topic shift
        //    return overlap < 2;
        //}

        //        public List<string> SplitText(string longText, int maxTokens = 500, int overlapTokens = 100)
        //        {
        //#pragma warning disable SKEXP0050 // Type is for evaluation purposes only

        //            // 1. Split text cleanly by lines/sentences to avoid middle-of-word cuts
        //            var lines = TextChunker.SplitPlainTextLines(longText, maxTokens);

        //            // 2. Combine those lines into chunks/paragraphs with the specified token overlap
        //            var chunks = TextChunker.SplitPlainTextParagraphs(lines, maxTokens, overlapTokens);

        //            //string massiveText = string.Join(" ", Enumerable.Repeat("The quick brown fox jumps over the lazy dog.", 200));

        //            //var liness = TextChunker.SplitPlainTextLines(massiveText, maxTokens);

        //            //// 2. Combine those lines into chunks/paragraphs with the specified token overlap
        //            //var chunkss = TextChunker.SplitPlainTextParagraphs(liness, maxTokens, overlapTokens);

        //            //var results = SplitText(massiveText, maxTokens: 50);
        //            //Console.WriteLine($"Chunks created: {results.Count}");

        //#pragma warning restore SKEXP0050 // Restore warning for the rest of the file

        //            return chunks;
        //        }
    }
}
