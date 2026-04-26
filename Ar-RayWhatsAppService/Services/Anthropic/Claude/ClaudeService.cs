using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text;

namespace Ar_RayWhatsAppService.Services.Anthropic.Claude
{
    public class ClaudeService : IClaudeService
    {
        private readonly string _apiKey;
        private readonly string _model;
        private readonly ILogger<ClaudeService> _logger;

        private const string ApiUrl = "https://api.anthropic.com/v1/messages";
        private const string AnthropicVersion = "2023-06-01";

        private const string SystemPrompt =
            "You are a helpful HR assistant for a company. You assist employees with HR-related " +
            "questions such as leave policies, payslips, company guidelines, benefits, and general " +
            "workplace queries. Keep your responses concise and friendly — you are replying via " +
            "WhatsApp so avoid long paragraphs. If an employee asks something completely unrelated " +
            "to HR or work, kindly let them know you are an HR assistant and suggest they type " +
            "'menu' to see available HR services. Never make up specific company policies — if you " +
            "are unsure, advise the employee to contact HR directly.";

        public ClaudeService(IConfiguration configuration, ILogger<ClaudeService> logger)
        {
            _apiKey = configuration["Anthropic:ApiKey"]
                ?? throw new InvalidOperationException("Anthropic:ApiKey is not configured.");
            _model = configuration["Anthropic:Model"] ?? "claude-sonnet-4-20250514";
            _logger = logger;
        }

        public async Task<string> GetResponseAsync(string userMessage)
        {
            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("x-api-key", _apiKey);
                client.DefaultRequestHeaders.Add("anthropic-version", AnthropicVersion);

                var requestBody = new
                {
                    model = _model,
                    max_tokens = 1024,
                    system = SystemPrompt,
                    messages = new[]
                    {
                        new { role = "user", content = userMessage }
                    }
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(ApiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Claude API error: {StatusCode} - {Body}", response.StatusCode, errorBody);
                    return "I'm having trouble connecting right now. Please try again shortly or type 'menu' to see available HR services. 😊";
                }

                var responseBody = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(responseBody)!;

                string reply = result?.content?[0]?.text ?? string.Empty;

                if (string.IsNullOrWhiteSpace(reply))
                {
                    return "I wasn't able to generate a response. Please try again or type 'menu' for HR services.";
                }

                return reply;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception calling Claude API");
                return "Something went wrong on my end. Please try again or type 'menu' to see available HR services. 😊";
            }
        }
    }
}