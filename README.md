# WhatsApp HR Service

An ASP.NET Core (.NET 8) webhook service integrating the WhatsApp Cloud API with Claude AI (Anthropic). Employees interact via WhatsApp with an interactive HR self-service menu — leave requests, payslip access, and policy queries — with Claude as the AI fallback for natural language queries. Deployed on Azure.

---

## Features

- **WhatsApp Webhook Integration** — Receives and verifies incoming WhatsApp messages via the Meta Cloud API
- **Interactive HR Menu** — List-based menu allowing employees to select HR services directly in WhatsApp
- **Leave Requests** — Employees can initiate leave applications through the chat
- **Payslip Access** — Retrieve salary details on demand
- **HR Policies** — Access company guidelines and documentation
- **Claude AI Fallback** — Any message that doesn't match a known command is handled by Claude (Anthropic) with an HR-focused system prompt
- **Multi-Message Type Handling** — Supports text messages, interactive list replies, button replies, and quick reply buttons
- **Azure Deployment** — Published and deployed via Azure Web Deploy / FTP

---

## Tech Stack

| Technology | Purpose |
|---|---|
| ASP.NET Core (.NET 8.0) | Web API framework |
| WhatsApp Cloud API (Meta) | Messaging platform integration |
| Claude AI (Anthropic) | Natural language fallback |
| Newtonsoft.Json 13.0.4 | JSON serialisation |
| Azure App Service | Cloud deployment |

---

## Project Structure

```
Ar-RayWhatsAppService/
├── Controllers/
│   ├── WhatsAppController.cs       # Webhook handler — receives & routes all messages
│   └── HomeController.cs           # Health/home endpoint
├── Services/
│   ├── Anthropic/
│   │   └── Claude/
│   │       ├── IClaudeService.cs   # Claude service interface
│   │       └── ClaudeService.cs    # Calls Anthropic API — AI fallback handler
│   ├── HR/
│   │   └── HrChatService.cs        # Builds HR interactive menu payloads
│   └── WhatsappCloud/
│       └── SendMessage/
│           ├── IWhatsappCloudSendMessage.cs
│           └── WhatsappCloudSendMessage.cs  # Sends messages via WhatsApp API
├── Models/
│   └── WhatsappCloud/
│       └── WhatsAppCloudModel.cs   # Deserialisation models for incoming payloads
├── Util/
│   ├── IUtil.cs
│   └── Util.cs                     # Message payload builders (text, list, buttons)
├── appsettings.json                # Configuration (use environment variables in production)
└── Program.cs                      # DI registration and app configuration
```

---

## How It Works

### Message Flow

```
WhatsApp User
    → Meta Cloud API
        → POST /api/whatsapp
            → WhatsAppController.ReceivedMessage()
                → ParseIncomingMessage()      # Extracts type, text, interactive selection
                → HandleIncomingMessage()     # Routes to text / interactive / button handler
                    ├── Known command         → HrChatService (HR menu, leave, payslip)
                    └── Unknown message       → ClaudeService (AI natural language response)
                → WhatsappCloudSendMessage    # Sends response back via WhatsApp API
```

### Text Message Routing

| User Message | Handler |
|---|---|
| `hi` / `hello` | Greeting response |
| `menu` / `hr menu` | HR interactive menu |
| `thanks` / `thank you` | Acknowledgement response |
| Anything else | Claude AI handles it |

### HR Menu Options

| Selection ID | Action |
|---|---|
| `hr_leave` | Initiates a leave request |
| `hr_payslip` | Returns payslip details |
| `hr_policies` | Sends HR policy documents |
| `main_menu` | Returns to main menu |

---

## Claude AI Integration

Unrecognised messages and general questions are handled by `ClaudeService`, which calls the Anthropic API directly using `HttpClient`. Claude operates with an HR-specific system prompt that keeps responses concise for WhatsApp, avoids fabricating company policies, and guides off-topic queries back to the HR menu.

---

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- A Meta Developer account with a WhatsApp Business App configured
- A public HTTPS URL for the webhook (use [ngrok](https://ngrok.com) for local development)
- An Anthropic API key from [console.anthropic.com](https://console.anthropic.com)

### Configuration

Update `appsettings.json` — **never commit real credentials to source control**:

```json
{
  "WhatsApp": {
    "VerifyToken": "your-secure-verify-token-here",
    "AccessToken": "your-permanent-access-token",
    "PhoneNumberId": "your-phone-number-id"
  },
  "Anthropic": {
    "ApiKey": "your-anthropic-api-key-here",
    "Model": "claude-sonnet-4-20250514"
  }
}
```

Store real values as Azure App Service Application Settings (environment variables) in production:

```
WhatsApp__VerifyToken
WhatsApp__AccessToken
WhatsApp__PhoneNumberId
Anthropic__ApiKey
Anthropic__Model
```

### Run Locally

```bash
# Clone the repository
git clone https://github.com/rambo-real/WhatsAppService.git
cd WhatsAppService/Ar-RayWhatsAppService

# Restore dependencies
dotnet restore

# Run the application
dotnet run
```

Expose your local server for WhatsApp webhook testing:

```bash
ngrok http 5001
```

Register the ngrok HTTPS URL as your webhook in the Meta Developer Console.

---

## Webhook Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/whatsapp` | Webhook verification by Meta |
| POST | `/api/whatsapp` | Receive incoming WhatsApp messages |

---

## Screenshots

> _Coming soon_

---

## Author

**Abdur-Rahman Aregbeshola**
- Portfolio: [abdurrahman-batman.vercel.app](https://abdurrahman-batman.vercel.app)
- GitHub: [@rambo-real](https://github.com/rambo-real)
- LinkedIn: [linkedin.com/in/abdur-rahman-aregbeshola](https://linkedin.com/in/abdur-rahman-aregbeshola)
