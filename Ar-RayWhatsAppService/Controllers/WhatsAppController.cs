using WhatsappNet.Api.Services.WhatsappCloud.SendMessage;
using Ar_RayWhatsAppService.Services.Anthropic.Claude;
using Ar_RayWhatsAppService.Models.WhatsappCloud;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WhatsappNet.Api.Util;
using Ar_RayWhatsAppService.Services.HR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WhatsappNet.Api.Controllers
{
    [ApiController]
    [Route("api/whatsapp")]
    public class WhatsappController : Controller
    {
        private readonly IWhatsappCloudSendMessage _whatsappCloudSendMessage;
        private readonly IUtil _util;
        private readonly HrChatService _hrChatService;
        private readonly string _verifyToken;
        private readonly ILogger<WhatsappController> _logger;
        private readonly IClaudeService _claudeService;

        public WhatsappController(
            IWhatsappCloudSendMessage whatsappCloudSendMessage,
            IUtil util,
            HrChatService hrChatService,
            IClaudeService claudeService,
            IConfiguration configuration,
            ILogger<WhatsappController> logger)
        {
            _whatsappCloudSendMessage = whatsappCloudSendMessage;
            _util = util;
            _hrChatService = hrChatService;
            _claudeService = claudeService;
            _verifyToken = configuration["WhatsApp:VerifyToken"]
                ?? throw new InvalidOperationException("WhatsApp:VerifyToken is not configured.");
            _logger = logger;
        }

        [HttpGet]
        public IActionResult VerifyToken()
        {
            var hubVerifyToken = Request.Query["hub.verify_token"].ToString();
            var challenge = Request.Query["hub.challenge"].ToString();
            if (!string.IsNullOrEmpty(challenge) && !string.IsNullOrEmpty(hubVerifyToken) && hubVerifyToken == _verifyToken)
            {
                return Ok(challenge);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpPost]
        public async Task<IActionResult> ReceivedMessage([FromBody] WhatsAppCloudModel body)
        {
            try
            {
                var value = body.Entry[0]?.Changes[0]?.Value;
                if (value == null)
                {
                    return Ok("EVENT_RECEIVED");
                }

                if (value.Messages != null && value.Messages.Count > 0)
                {
                    var incomingInfo = ParseIncomingMessage(value);
                    List<object> listObjectMessage = await HandleIncomingMessage(incomingInfo);
                    foreach (var item in listObjectMessage)
                    {
                        await _whatsappCloudSendMessage.Execute(item);
                    }
                }
                else if (value.Statuses != null && value.Statuses.Count > 0)
                {
                    HandleStatusPayload(value.Statuses[0]); // Handle statuses separately (e.g., logging)
                }

                return Ok("EVENT_RECEIVED");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing WhatsApp message");
                return Ok("EVENT_RECEIVED");
            }
        }

        /// <summary>
        /// Parses the incoming message payload into structured info.
        /// Extracts message ID, from, name, timestamp (converted to readable format), type,
        /// and for interactive/button types: subtype, ID, title, description, payload, etc.
        /// </summary>
        private IncomingMessageInfo ParseIncomingMessage(Value value)
        {
            var message = value.Messages[0];
            var contact = value.Contacts?.FirstOrDefault();
            long unixTimestamp;
            DateTime timestamp = long.TryParse(message.Timestamp, out unixTimestamp)
                ? DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).UtcDateTime
                : DateTime.UtcNow;

            var info = new IncomingMessageInfo
            {
                MessageId = message.Id,
                From = message.From,
                Name = contact?.Profile?.Name ?? "Unknown",
                Timestamp = timestamp.ToString("yyyy-MM-dd HH:mm:ss UTC"),
                Type = message.Type?.ToLower() ?? string.Empty
            };

            if (info.Type == "text")
            {
                info.Text = message.Text?.Body ?? string.Empty;
            }
            else if (info.Type == "interactive")
            {
                info.InteractiveType = message.Interactive?.Type?.ToLower() ?? string.Empty;
                if (info.InteractiveType == "list_reply")
                {
                    info.SelectedId = message.Interactive.List_Reply?.Id ?? string.Empty;
                    info.SelectedTitle = message.Interactive.List_Reply?.Title ?? string.Empty;
                    info.SelectedDescription = message.Interactive.List_Reply?.Description ?? string.Empty;
                }
                else if (info.InteractiveType == "button_reply")
                {
                    info.SelectedId = message.Interactive.Button_Reply?.Id ?? string.Empty;
                    info.SelectedTitle = message.Interactive.Button_Reply?.Title ?? string.Empty;
                }
                // Add more interactive subtypes as needed (e.g., nfm_reply for flows)
            }
            else if (info.Type == "button")
            {
                info.ButtonPayload = message.Button?.Payload ?? string.Empty;
                info.ButtonText = message.Button?.Text ?? string.Empty;
                // Treat as selected ID for consistency in handling
                info.SelectedId = info.ButtonPayload;
            }

            // Log the extracted info for debugging
            _logger.LogInformation($"Incoming Message: ID={info.MessageId}, From={info.From}, Name={info.Name}, Time={info.Timestamp}, Type={info.Type}, InteractiveType={info.InteractiveType}, SelectedId={info.SelectedId}");

            return info;
        }

        /// <summary>
        /// Handles status payloads (e.g., sent, delivered, read). Currently logs them.
        /// Can be expanded for separate regulation (e.g., update database).
        /// </summary>
        private void HandleStatusPayload(Statuses status)
        {
            // Example: Log status
            _logger.LogInformation($"Status Update: ID={status.Id}, Status={status.Status}, Timestamp={status.Timestamp}, Recipient={status.Recipient_Id}");
            // Add custom logic here, e.g., update message status in DB
        }

        /// <summary>
        /// Handles the incoming message based on parsed info and returns response payloads.
        /// Delegates to type-specific handlers for separate regulation.
        /// </summary>
        private async Task<List<object>> HandleIncomingMessage(IncomingMessageInfo info)
        {
            var listObjectMessage = new List<object>();

            if (info.Type == "text")
            {
                listObjectMessage.AddRange(await HandleTextMessage(info));
            }
            else if (info.Type == "interactive")
            {
                listObjectMessage.AddRange(await HandleInteractiveMessage(info));
            }
            else if (info.Type == "button")
            {
                listObjectMessage.AddRange(await HandleButtonMessage(info));
            }
            else
            {
                listObjectMessage.Add(_util.SendReplyToTextMessage("Sorry, unsupported message type. 😔", info.From, info.MessageId));
            }

            return listObjectMessage;
        }

        /// <summary>
        /// Handles text messages separately.
        /// </summary>
        private async Task<List<object>> HandleTextMessage(IncomingMessageInfo info)
        {
            var list = new List<object>();
            var userText = info.Text.ToLower();

            if (userText.Contains("hi") || userText.Contains("hello"))
            {
                list.Add(_util.SendReplyToTextMessage(
                    "Hello! 👋 How can I assist you today? Type 'menu' to see available HR services.",
                    info.From, info.MessageId));
            }
            else if (userText.Contains("thanks") || userText.Contains("thank you"))
            {
                list.Add(_util.SendReplyToTextMessage(
                    "You're welcome! If you have any more questions, feel free to ask. 😊",
                    info.From, info.MessageId));
            }
            else if (userText.Contains("hr menu") || userText.Contains("menu"))
            {
                list.Add(_hrChatService.GetHrMenuPayload(info.From, info.MessageId));
            }
            else
            {
                // Claude handles anything that doesn't match a known command
                var aiResponse = await _claudeService.GetResponseAsync(info.Text);
                list.Add(_util.SendReplyToTextMessage(aiResponse, info.From, info.MessageId));
            }

            return list;
        }

        /// <summary>
        /// Handles interactive messages (e.g., list_reply, button_reply) separately.
        /// Uses switch on SelectedId for HR menu options.
        /// </summary>
        private async Task<List<object>> HandleInteractiveMessage(IncomingMessageInfo info)
        {
            var list = new List<object>();

            // Branch based on the selected ID (works for both list_reply and button_reply)
            switch (info.SelectedId.ToLower())
            {
                case "hr_leave":
                    list.Add(await HandleHrLeave(info.From, info.MessageId));
                    break;
                case "hr_payslip":
                    list.Add(await HandleHrPayslip(info.From, info.MessageId));
                    break;
                case "hr_policies":
                    list.Add(await HandleHrPolicies(info.From, info.MessageId));
                    break;
                case "main_menu":
                    list.Add(await HandleMainMenu(info.From, info.MessageId));
                    break;
                default:
                    list.Add(_util.SendReplyToTextMessage("Invalid selection. Please try again.", info.From, info.MessageId));
                    break;
            }

            return list;
        }

        /// <summary>
        /// Handles button messages (older quick replies) separately.
        /// </summary>
        private async Task<List<object>> HandleButtonMessage(IncomingMessageInfo info)
        {
            var list = new List<object>();

            // Example: Handle based on payload or text
            // For now, treat similar to interactive if payload matches IDs
            switch (info.ButtonPayload.ToLower())
            {
                // Add cases as needed, e.g., "unsubscribe"
                default:
                    list.Add(_util.SendReplyToTextMessage($"Received button: {info.ButtonText}", info.From, info.MessageId));
                    break;
            }

            return list;
        }

        // Separate functions for HR options (can be moved to HrChatService if desired)
        private async Task<object> HandleHrLeave(string userNumber, string replyToMsgId)
        {
            // Custom logic: e.g., send form, integrate with HR system
            return _util.SendReplyToTextMessage("Please provide details for your leave request (e.g., dates, type).", userNumber, replyToMsgId);
        }

        private async Task<object> HandleHrPayslip(string userNumber, string replyToMsgId)
        {
            // Custom logic: e.g., fetch payslip PDF, send link or image
            return _util.SendReplyToTextMessage("Fetching your latest payslip... (integrate with API here).", userNumber, replyToMsgId);
        }

        private async Task<object> HandleHrPolicies(string userNumber, string replyToMsgId)
        {
            // Custom logic: e.g., send document or list of policies
            return _util.SendReplyToTextMessage("Here are the HR policies: (link or text).", userNumber, replyToMsgId);
        }

        private async Task<object> HandleMainMenu(string userNumber, string replyToMsgId)
        {
            // Custom logic: e.g., send main menu payload if exists
            return _util.SendReplyToTextMessage("Returning to main menu... (implement main menu here).", userNumber, replyToMsgId);
        }
    }

    /// <summary>
    /// Structured class for parsed incoming message info.
    /// </summary>
    public class IncomingMessageInfo
    {
        public string MessageId { get; set; }
        public string From { get; set; }
        public string Name { get; set; }
        public string Timestamp { get; set; } // Readable format
        public string Type { get; set; }
        public string InteractiveType { get; set; }
        public string SelectedId { get; set; }
        public string SelectedTitle { get; set; }
        public string SelectedDescription { get; set; }
        public string ButtonPayload { get; set; }
        public string ButtonText { get; set; }
        public string Text { get; set; }
    }
}