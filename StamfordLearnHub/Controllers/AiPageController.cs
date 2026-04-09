using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using StamfordLearnHub.Services;

namespace StamfordLearnHub.Controllers
{
    public class AiPageController : Controller
    {
        public IActionResult Assistant()
        {
            return View();
        }
        private readonly IAiService _aiService;

        public AiPageController(IAiService aiService)
        {
            _aiService = aiService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ask(string question)
        {
            var response = await _aiService.AskQuestionAsync(question, HttpContext);
            ViewBag.Response = response;
            return View("Index");
        }

        public IActionResult Clear()
        {
            _aiService.ClearChat(HttpContext);
            return RedirectToAction("Index");
        }
    }
}
