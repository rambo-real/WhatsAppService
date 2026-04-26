namespace WhatsappNet.Api.Util
{
    public interface IUtil
    {
        object SendTextMessage(string message, string number);

        object SendReplyToTextMessage(string message, string number, string msgId);

        object SendTextWithPreviewURL(string message, string number);

        object SendReplyWithReactionMessage(string number, string msgId, string emoji = "\u23F3");

        object SendImageMessageByID(string number, string imageId);

        object SendReplyToImageMessageByID(string number, string msgId, string imageId);

        object SendImageMessageByURL(string number, string url);

        object SendReplyToImageMessageByURL(string number, string msgId, string url, string caption = "");

        object SendAudioMessageByID(string number, string audioId);

        object SendReplyToAudioMessageByID(string number, string msgId, string audioId);

        object SendAudioMessageByURL(string number, string url);

        object SendReplyToAudioMessageByURL(string number, string msgId, string url);

        object SendDocumentMessageByID(string number, string docId, string caption = "", string fileName = "");

        object SendReplyToDocumentMessageByID(string number, string msgId, string docId, string caption = "", string fileName = "");

        object SendDocumentMessageByURL(string number, string url, string caption = "");

        object SendReplyToDocumentMessageByURL(string number, string msgId, string url, string caption = "");

        object SendStickerMessageByID(string number, string stickerId);

        object SendReplyToStickerMessageByID(string number, string msgId, string stickerId);

        object SendStickerMessageByURL(string number, string url);

        object SendReplyToStickerMessageByURL(string number, string msgId, string url);

        object SendVideoMessageByID(string number, string videoId, string caption = "");

        object SendReplyToVideoMessageByID(string number, string msgId, string videoId, string caption = "");

        object SendVideoMessageByURL(string number, string url, string caption = "");

        object SendReplyToVideoMessageByURL(string number, string msgId, string url, string caption = "");

        object SendContactMessage(string number, string contactName, string contactPhone, string contactEmail);

        object SendReplyToContactMessage(string number, string msgId, string contactName, string contactPhone, string contactEmail);

        object SendLocationMessage(string number, double lat, double lng, string locationName = "", string locationAddress = "");

        object SendReplyToLocationMessage(string number, string msgId, double lat, double lng, string locationName = "", string locationAddress = "");

        object SendListMessage(string number, string bodyText, string buttonText, List<ListSection> sections, string headerText = "", string footerText = "");

        object SendReplyToListMessage(string number, string msgId, string bodyText, string buttonText, List<ListSection> sections, string headerText = "", string footerText = "");

        object SendButtonMessage(string number, string bodyText, List<Button> buttons, string headerText = "", string footerText = "");

        object SendReplyToButtonMessage(string number, string msgId, string bodyText, List<Button> buttons, string headerText = "", string footerText = "");
    }
}
