using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.SemanticKernel;
using Microsoft.Extensions.VectorData;
using Pgvector;
using UglyToad.PdfPig;
using Sample_AI_Learning.RAGService;
namespace Sample_AI_Learning.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentController : ControllerBase
    {
        private readonly ILogger<DocumentController> _logger;
        //private readonly Kernel _kernel;
        //private readonly IEmbeddingService _embeddingService;
        private readonly IDocumentService _documentService;
        private readonly IRagService _ragService;
        public DocumentController(ILogger<DocumentController> logger,
               IDocumentService documentService, 
               IRagService ragService)
        {
            _logger = logger;
            //_kernel = kernel;
            //_embeddingService = embeddingService;
            _documentService = documentService;
            _ragService = ragService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if(file.Length <= 0)
            {
                return BadRequest("Not valid file");
            }
            string textContent = "";
            if (file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                using var stream = file.OpenReadStream();
                using var pdf = PdfDocument.Open(stream);
                foreach (var page in pdf.GetPages())
                {
                    textContent += page.Text + " ";
                }
            }
            else
            {
                using var reader = new StreamReader(file.OpenReadStream());
                textContent = await reader.ReadToEndAsync();
            }
            textContent = textContent.Replace("\0", string.Empty);
            await _documentService.ProcessAndIngestDocumentAsync(textContent, file.FileName);
            return Ok("Indexed successfully");
        }

        [HttpPost("uploaddocument")]
        public async Task<IActionResult> UploadDocument([FromForm] string content, [FromForm] string source, [FromForm] string? metadata = null)
        {
            if (string.IsNullOrWhiteSpace(content)) return BadRequest("Content cannot be empty.");

            await _documentService.ProcessAndIngestDocumentAsync(content, source, metadata);
            return Ok(new { message = $"Document '{source}' successfully chunked and ingested." });
        }

        /// The final RAG Pipeline endpoint. Fetches context from database and generates an answer.
        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromForm] string question)
        {
            if (string.IsNullOrWhiteSpace(question)) return BadRequest("Question cannot be empty.");

            try
            {
                var answer = await _ragService.AskAsync(question);
                return Ok(new { Question = question, Answer = answer });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during RAG generation pipeline execution.");
                return StatusCode(500, ex.Message);
            }
        }
    }
}
