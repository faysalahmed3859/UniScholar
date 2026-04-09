using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.IO;
using UglyToad.PdfPig;

namespace StamfordLearnHub.Services
{
    public class AiService : IAiService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiKey;
        private readonly string _model = "gemini-2.5-flash";
        private const string ChatSessionKey = "ChatHistory";

        public AiService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _apiKey = configuration["Gemini:ApiKey"];
        }

        // =====================================
        // 🔹 ASK QUESTION (WITH MEMORY)
        // =====================================
        public async Task<string> AskQuestionAsync(string question, HttpContext context)
        {
            var client = _httpClientFactory.CreateClient();

            var apiUrl =
                $"https://generativelanguage.googleapis.com/v1beta/models/{_model}:generateContent?key={_apiKey}";

            // 🔹 Load previous history
            var historyJson = context.Session.GetString(ChatSessionKey);
            var history = string.IsNullOrEmpty(historyJson)
                ? new List<object>()
                : JsonSerializer.Deserialize<List<object>>(historyJson);

            // 🔹 Add new user message
            history.Add(new
            {
                role = "user",
                parts = new[] { new { text = question } }
            });

            var payload = new
            {
                contents = history
            };

            var json = JsonSerializer.Serialize(payload);

            var response = await client.PostAsync(apiUrl,
                new StringContent(json, Encoding.UTF8, "application/json"));

            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return $"API Error: {body}";

            using var doc = JsonDocument.Parse(body);

            var message = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            // 🔹 Save AI response
            history.Add(new
            {
                role = "model",
                parts = new[] { new { text = message } }
            });

            context.Session.SetString(ChatSessionKey,
                JsonSerializer.Serialize(history));

            return message ?? "No response.";
        }

        // =====================================
        // 🔹 SUMMARIZE FILE (WITH MEMORY)
        // =====================================
        public async Task<string> SummarizeFileAsync(IFormFile file, HttpContext context)
        {
            string text = "";

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (ext == ".txt")
            {
                using var reader = new StreamReader(file.OpenReadStream());
                text = await reader.ReadToEndAsync();
            }
            else if (ext == ".pdf")
            {
                using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                ms.Position = 0;

                using var pdf = PdfDocument.Open(ms);
                var sb = new StringBuilder();
                foreach (var page in pdf.GetPages())
                    sb.AppendLine(page.Text);

                text = sb.ToString();
            }
            else
            {
                return "Unsupported file format.";
            }

            var prompt = $"Please analyze this document:\n{text}";

            return await AskQuestionAsync(prompt, context);
        }

        // =====================================
        // 🔹 CLEAR CHAT
        // =====================================
        public void ClearChat(HttpContext context)
        {
            context.Session.Remove(ChatSessionKey);
        }
    }
}