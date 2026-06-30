using Dapper;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Pgvector;
using Pgvector.EntityFrameworkCore;
using System.Collections.Generic;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Sample_AI_Learning.CommonService
{
    public class VectorSearchService : IVectorSearchService
    {
        private readonly IQueryRewriterService _rewriter;
        private readonly IEmbeddingService _embeddingService;
        private readonly AppDbContext _context;
        public VectorSearchService(
            IQueryRewriterService rewriter,
            IConfiguration config,
            IEmbeddingService embeddingService,
            AppDbContext context)
        {
            _rewriter = rewriter;
            _embeddingService = embeddingService;
            _context = context;
        }


        public async Task<List<DocumentSearchResult>> SearchAsync(string userQuery, int topK = 5)
        {
            try
            {
                //Rewrite query
                var optimizedQuery = await _rewriter.RewriteAsync(userQuery);

                var queryVector = await GetVector(optimizedQuery);

                //filter the chunks strictly
                var vectorResults = await GetStrictResults(queryVector, 20);

                if (!vectorResults.Any())
                    vectorResults = await GetFallbackResults(queryVector, 20);

                var ftsResults = await StrictFullTextSearchResults(userQuery, queryVector, 20);

                for (int i = 0; i < vectorResults.Count; i++)
                {
                    vectorResults[i].VectorRank = i + 1;
                }

                for (int i = 0; i < ftsResults.Count; i++)
                {
                    ftsResults[i].FtsRank = i + 1;
                }

                var combined = await ReciprocalRankFusion(vectorResults, ftsResults, topK);

                return combined;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private async Task<List<DocumentSearchResult>> ReciprocalRankFusion(List<DocumentSearchResult> vectorResults, List<DocumentSearchResult> ftsResults, int topK)
        {
            const int k = 60;
            var combined = vectorResults
                .Concat(ftsResults)
                .GroupBy(x => x.DocumentDTO.id)
                .Select(g =>
                {
                    var item = g.First();
                    double score = 0;
                    var vectorItem = g.FirstOrDefault(x => x.VectorRank > 0);
                    if (vectorItem != null)
                    {
                        score += 1.0 / (k + vectorItem.VectorRank);
                    }
                    var ftsItem = g.FirstOrDefault(x => x.FtsRank > 0);
                    if (ftsItem != null)
                    {
                        score += 1.0 / (k + ftsItem.FtsRank);
                    }
                    item.RrfScore = score;
                    return item;
                })
                .OrderByDescending(x => x.RrfScore)
                .Take(topK)
                .ToList();

            return combined;
        }


        private async Task<Vector> GetVector(string query)
        {
            return new Vector(await _embeddingService.GetEmbeddingAsync(query));
        }


        private async Task<List<DocumentSearchResult>> GetStrictResults(Vector queryVector, int topK)
        {
            return await _context.Documents
                .Select(x => new DocumentSearchResult
                {
                    DocumentDTO = new DocumentDTO
                    {
                        id = x.id,
                        content = x.content,
                        source = x.source,
                        chunk_index = x.chunk_index
                    },
                    Distance = x.embedding.CosineDistance(queryVector)
                })
                .Where(x => x.Distance < 0.40)
                .OrderBy(x => x.Distance)
                .Take(topK)
                .ToListAsync();
        }


        private async Task<List<DocumentSearchResult>> StrictFullTextSearchResults(string query, Vector queryVector, int topK)
        {
            return await _context.Documents
                    .Where(x => x.tsv.Matches(
                        EF.Functions.PlainToTsQuery("english", query)))
                    .Select(x => new DocumentSearchResult
                    {
                        DocumentDTO = new DocumentDTO
                        {
                            id = x.id,
                            content = x.content,
                            source = x.source,
                            chunk_index = x.chunk_index
                        },
                        Distance = x.embedding.CosineDistance(queryVector)
                    })
                    .OrderBy(x => x.Distance)
                    .Take(topK)
                    .ToListAsync();
            //var tsQuery = EF.Functions.PlainToTsQuery("english", query);
            //return await _context.Documents
            //     .Where(x => x.tsv.Matches(tsQuery))
            //     .Select(x => new DocumentSearchResult
            //     {
            //         Document = x,
            //         Distance = x.embedding.CosineDistance(queryVector)
            //     })
            //     .OrderBy(x => x.Distance)
            //     .Take(topK)
            //     .ToListAsync();
        }


        private async Task<List<DocumentSearchResult>> GetFallbackResults(Vector queryVector, int topK)
        {
            return await _context.Documents
                .Select(x => new DocumentSearchResult
                {
                    DocumentDTO = new DocumentDTO
                    {
                        id = x.id,
                        content = x.content,
                        source = x.source,
                        chunk_index = x.chunk_index
                    },
                    Distance = x.embedding.CosineDistance(queryVector)
                })
                .OrderBy(x => x.Distance)
                .Take(topK)
                .ToListAsync();
        }
    }
}
