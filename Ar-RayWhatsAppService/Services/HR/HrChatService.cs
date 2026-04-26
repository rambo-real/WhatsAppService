using Microsoft.Extensions.Configuration;
using WhatsappNet.Api.Util;

namespace Ar_RayWhatsAppService.Services.HR
{
    public class HrChatService
    {
        private readonly IConfiguration _config;
        private readonly IUtil _util;

        public HrChatService(IConfiguration config, IUtil util)
        {
            _config = config;
            _util = util;
        }

        /// <summary>
        /// Builds the HR menu payload using the Util's SendListMessage for consistency.
        /// Options: Apply Leave, View Payslip, HR Policies, Back to Main Menu.
        /// </summary>
        /// <param name="toPhone">User's WhatsApp number (e.g., "12345678901")</param>
        /// <returns>Payload object</returns>
        public object GetHrMenuPayload(string toPhone, string messageId)
        {
            var sections = new List<ListSection>
            {
                new ListSection
                {
                    Title = "HR Services", // Max 24 chars
                    Rows = new List<ListRow>
                    {
                        new ListRow
                        {
                            Id = "hr_leave",
                            Title = "Apply for Leave",
                            Description = "Request time off or vacation" // Optional, max 72 chars
                        },
                        new ListRow
                        {
                            Id = "hr_payslip",
                            Title = "View Payslip",
                            Description = "Access your latest salary details"
                        },
                        new ListRow
                        {
                            Id = "hr_policies",
                            Title = "HR Policies",
                            Description = "Read company guidelines and rules"
                        },
                        new ListRow
                        {
                            Id = "main_menu",
                            Title = "Back to Main",
                            Description = "Return to the primary menu"
                        }
                    }
                }
                // Add more sections for grouping if needed (up to 10 sections, 10 rows each)
            };

            return _util.SendReplyToListMessage(
                toPhone,
                messageId,
                bodyText: "🛡️ Welcome to HR Support! What would you like to do?",
                buttonText: "View Options", // Text for the button that opens the list
                sections: sections,
                headerText: "HR Menu", // Optional header (text type)
                footerText: "Select an option below" // Optional footer
            );
        }
    }
}