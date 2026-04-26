using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Serialization;

namespace WhatsappNet.Api.Services.WhatsappCloud.SendMessage
{
    public class WhatsappCloudSendMessage : IWhatsappCloudSendMessage
    {
        private readonly string _phoneNumberId;
        private readonly string _accessToken;

        public WhatsappCloudSendMessage(IConfiguration configuration)
        {
            _phoneNumberId = configuration["WhatsApp:PhoneNumberId"]
                ?? throw new InvalidOperationException("WhatsApp:PhoneNumberId is not configured.");
            _accessToken = configuration["WhatsApp:AccessToken"]
                ?? throw new InvalidOperationException("WhatsApp:AccessToken is not configured.");
        }

        public async Task<bool> Execute(object model)
        {
            var client = new HttpClient();
            var byteData = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model));
            using (var content = new ByteArrayContent(byteData))
            {
                string endpoint = "https://graph.facebook.com";
                string uri = $"{endpoint}/v22.0/{_phoneNumberId}/messages";
                content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");
                var response = await client.PostAsync(uri, content);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                return false;
            }
        }
    }
}