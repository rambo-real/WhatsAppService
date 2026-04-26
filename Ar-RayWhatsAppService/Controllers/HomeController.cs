using Microsoft.AspNetCore.Mvc;

namespace Ar_RayWhatsAppService.Controllers
{
    [ApiController]
    [Route("")] // Handles root path: GET /
    public class HomeController : ControllerBase
    {
        public IActionResult Index()
        {
            return Ok("Bot alive! This is V1.0.0.2"); // Simple text/JSON response—no View needed
            // V1.0.0.1 The Hr meny is working and we are receiving the user input
            // V1.0.0.2 Added that messages now reply to the user message instead of sending new messages
        }
    }
}