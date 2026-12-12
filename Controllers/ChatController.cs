using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using HSMS.Data;
using Microsoft.EntityFrameworkCore;

namespace HSMS.Controllers
{
    public class ChatController : Controller
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _db;
        private readonly IHttpClientFactory _httpFactory;

        public ChatController(IConfiguration config, AppDbContext db, IHttpClientFactory httpFactory)
        {
            _config = config;
            _db = db;
            _httpFactory = httpFactory;
        }

        // ═══ CUSTOMER PORTAL CHAT ═══
        [HttpPost]
        public async Task<IActionResult> CustomerAsk([FromBody] ChatRequest request)
        {
            try
            {
                var systemPrompt = @"You are a helpful assistant for HSMS — Home Services Management System. 
You help customers in Pakistan book home repair services.
Services available: Electrical, Plumbing, Carpentry, Painting, Flooring & Roofing.
Keep responses short, friendly, and in simple English.
Help customers describe their problem clearly so the right team can be sent.
If they describe a problem, suggest which service category fits best.
Do not discuss anything unrelated to home services.";

                var reply = await CallGemini(systemPrompt, request.Message);
                return Json(new { success = true, reply });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, reply = "Error:"+ex.Message });
            }
        }

        // ═══ ADMIN PORTAL CHAT ═══
        [HttpPost]
        public async Task<IActionResult> AdminAsk([FromBody] ChatRequest request)
        {
            try
            {
                // Pull live stats from database to give Claude context
                var totalRequests = _db.ServiceRequests.Count();
                var pendingRequests = _db.ServiceRequests.Count(r => r.Status == "Pending");
                var availableWorkers = _db.Workers.Count(w => w.IsAvailable);
                var totalWorkers = _db.Workers.Count();
                var totalRevenue = _db.Payments.Sum(p => (decimal?)p.Amount) ?? 0;
                var recentRequests = _db.ServiceRequests
                    .Include(r => r.Customer)
                    .Include(r => r.Category)
                    .OrderByDescending(r => r.RequestDate)
                    .Take(5)
                    .Select(r => $"{r.Category.CategoryName} - {r.Customer.FullName} - {r.Status}")
                    .ToList();

                var systemPrompt = $@"You are an intelligent admin assistant for HSMS — Home Services Management System.
You help administrators manage home repair services operations.

CURRENT SYSTEM STATUS:
- Total Service Requests: {totalRequests}
- Pending Requests: {pendingRequests}
- Available Workers: {availableWorkers} out of {totalWorkers}
- Total Revenue Collected: PKR {totalRevenue:N0}
- Recent Requests: {string.Join(", ", recentRequests)}

You can help with:
- Explaining system workflow and 8 layers
- Suggesting which worker to assign based on specialization
- Answering questions about operations
- Providing insights based on the stats above
- Explaining QC methods per service type
Keep responses concise and professional.";

                var reply = await CallGemini(systemPrompt, request.Message);
                return Json(new { success = true, reply });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, reply = "Assistant unavailable. Please try again." });
            }
        }

        // ═══ SHARED GEMINI CALLER ═══
        private async Task<string> CallGemini(string systemPrompt, string userMessage)
        {
            var _http = _httpFactory.CreateClient();
            var apiKey = _config["GeminiApi:Key"];
            if (string.IsNullOrEmpty(apiKey))
                return "API key not found in configuration.";
            var url = _config["GeminiApi:Url"] + "?key=" + apiKey;

            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = systemPrompt + "\n\nUser: " + userMessage }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.7,
                    maxOutputTokens = 1000
                }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(url, content);
            var responseBody = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseBody);
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return text ?? "No response received.";
        }
    }

    public class ChatRequest
    {
        public string Message { get; set; } = "";
    }
}