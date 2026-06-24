using HtmlAgilityPack;
using System.Net;

namespace Sample_AI_Learning
{
    public class WebSearchService : IWebSearchService
    {
        public async Task<List<string>> SearchAsync(string query)
        {
            using var client = new HttpClient();

            client.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/137.0.0.0 Safari/537.36");

            client.DefaultRequestHeaders.Add("Accept",
                "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");

            client.DefaultRequestHeaders.Add("Accept-Language",
                "en-US,en;q=0.5");

            var response = await client.GetAsync(
                $"https://html.duckduckgo.com/html/?q={WebUtility.UrlEncode(query)}");

            var html = await response.Content.ReadAsStringAsync();

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var results = new List<string>();

            var nodes = doc.DocumentNode.SelectNodes("//a[contains(@class,'result__a')]");

            if (nodes != null)
            {
                foreach (var node in nodes.Take(10))
                {
                    results.Add(node.InnerText.Trim());
                }
            }

            return results;
        }
    }
}
    
