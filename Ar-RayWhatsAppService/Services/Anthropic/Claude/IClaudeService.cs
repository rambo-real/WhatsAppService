namespace Ar_RayWhatsAppService.Services.Anthropic.Claude
{
    public interface IClaudeService
    {
        /// <summary>
        /// Sends a message to Claude and returns the AI-generated response.
        /// Used as a fallback when the user's message does not match any known command.
        /// </summary>
        Task<string> GetResponseAsync(string userMessage);
    }
}
