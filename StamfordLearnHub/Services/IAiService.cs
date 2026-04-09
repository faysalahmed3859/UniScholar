using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace StamfordLearnHub.Services
{
    public interface IAiService
    {
        Task<string> AskQuestionAsync(string question, HttpContext context);

        Task<string> SummarizeFileAsync(IFormFile file, HttpContext context);

        void ClearChat(HttpContext context);
    }
}