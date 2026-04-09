using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using StamfordLearnHub.Services;
using Microsoft.AspNetCore.Http;

namespace StamfordLearnHub.Controllers
{
    [ApiController]
    [Route("api/ai")]
    public class AiController : ControllerBase
    {
        private readonly IAiService _aiService;

        public AiController(IAiService aiService)
        {
            _aiService = aiService;
        }

        // =========================
        // 🔹 TEXT QUESTION
        // =========================
        [HttpPost("question")]
        public async Task<IActionResult> Ask([FromBody] QuestionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Question))
                return BadRequest(new { error = "Question cannot be empty." });

            var answer = await _aiService.AskQuestionAsync(request.Question, HttpContext);

            return Ok(new { answer });
        }

        // =========================
        // 🔹 FILE SUMMARIZE
        // =========================
        [HttpPost("summarize")]
        public async Task<IActionResult> Summarize([FromForm] IFormFile file)
        {
            if (file == null)
                return BadRequest(new { error = "Please upload a file." });

            var summary = await _aiService.SummarizeFileAsync(file, HttpContext);

            return Ok(new { summary });
        }

        // =========================
        // 🔹 CLEAR CHAT
        // =========================
        [HttpPost("clear")]
        public IActionResult Clear()
        {
            _aiService.ClearChat(HttpContext);
            return Ok(new { message = "Chat cleared." });
        }
    }

    public class QuestionRequest
    {
        public string Question { get; set; } = string.Empty;
    }
}