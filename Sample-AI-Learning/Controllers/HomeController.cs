using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Sample_AI_Learning.Models;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace Sample_AI_Learning.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly Kernel _kernel;
        private readonly IEmbeddingService _embeddingService;

        public HomeController(ILogger<HomeController> logger, Kernel kernel, IEmbeddingService embeddingService)
        {
            _logger = logger;
            _kernel = kernel;
            _embeddingService = embeddingService;
        }

        public async Task<IActionResult> Index()
        {
            var vector = await _embeddingService.GetEmbeddingAsync("error");
            //vector = await _embeddingService.GetEmbeddingAsync("mapping");
            //vector = await _embeddingService.GetEmbeddingAsync("not able");
            //vector = await _embeddingService.GetEmbeddingAsync("how to handle");
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public async Task<IActionResult> AnalyzeFeedback([FromForm] string userReview)
        {
            if (string.IsNullOrWhiteSpace(userReview))
            {
                return BadRequest("Review text cannot be empty.");
            }

            var chatService = _kernel.GetRequiredService<IChatCompletionService>();

            var history = new ChatHistory();
            history.AddSystemMessage(
                 "Analyze the user's software review text. Classify its sentiment and determine if it is a bug report."
             );
            history.AddUserMessage(userReview);

            var executionSettings = new OpenAIPromptExecutionSettings
            {
                ResponseFormat = typeof(FeedbackAnalysis)
            };

            try
            {
                var aiResponse = await chatService.GetChatMessageContentAsync(history, executionSettings);
                string rawContent = aiResponse.Content ?? "{}";

                var validatedData = JsonSerializer.Deserialize<FeedbackAnalysis>(rawContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return Ok(validatedData);
            }
            catch (JsonException ex)
            {
                return StatusCode(500, new { error = "AI failed to generate valid structured data.", details = ex.Message });
            }
        }
    }
}
