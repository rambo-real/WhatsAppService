using System.Text.Json.Serialization;
using System.Xml.Linq;

namespace Ar_RayWhatsAppService.Models.WhatsappCloud
{
    public class WhatsAppCloudModel
    {
        [JsonPropertyName("object")]
        public string? Object { get; set; } // e.g., "whatsapp_business_account"

        [JsonPropertyName("entry")]
        public List<Entry>? Entry { get; set; }
    }

    public class Entry
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; } // e.g., WhatsApp Business Account ID

        [JsonPropertyName("changes")]
        public List<Change>? Changes { get; set; }
    }

    public class Change
    {
        [JsonPropertyName("value")]
        public Value? Value { get; set; }

        [JsonPropertyName("field")]
        public string? Field { get; set; } // e.g., "messages"
    }

    public class Value
    {
        [JsonPropertyName("messaging_product")]
        public string? Messaging_Product { get; set; } // e.g., "whatsapp"

        [JsonPropertyName("metadata")]
        public Metadata? Metadata { get; set; }

        [JsonPropertyName("contacts")]
        public List<Contact>? Contacts { get; set; }

        [JsonPropertyName("messages")]
        public List<Message>? Messages { get; set; }

        [JsonPropertyName("statuses")]
        public List<Statuses>? Statuses { get; set; } // For status updates
    }

    public class Metadata
    {
        [JsonPropertyName("display_phone_number")]
        public string? Display_Phone_Number { get; set; }

        [JsonPropertyName("phone_number_id")]
        public string? Phone_Number_Id { get; set; }
    }

    public class Contact
    {
        [JsonPropertyName("profile")]
        public Profile? Profile { get; set; }

        [JsonPropertyName("wa_id")]
        public string? Wa_Id { get; set; } // WhatsApp ID, same as phone number
    }

    public class Profile
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    public class Message
    {
        [JsonPropertyName("context")]
        public Context? Context { get; set; } // Optional context for replies

        [JsonPropertyName("from")]
        public string? From { get; set; } // Sender's phone number

        [JsonPropertyName("id")]
        public string? Id { get; set; } // Message ID

        [JsonPropertyName("timestamp")]
        public string? Timestamp { get; set; } // Unix timestamp

        [JsonPropertyName("type")]
        public string? Type { get; set; } // e.g., "text", "interactive", "button", "image", etc.

        [JsonPropertyName("text")]
        public Text? Text { get; set; } // For type "text"

        [JsonPropertyName("interactive")]
        public Interactive? Interactive { get; set; } // For type "interactive"

        [JsonPropertyName("button")]
        public Button? Button { get; set; } // For type "button" (quick reply buttons)

        // Additional message types can be added as needed:
        [JsonPropertyName("image")]
        public Image? Image { get; set; } // For type "image"

        [JsonPropertyName("video")]
        public Video? Video { get; set; } // For type "video"

        [JsonPropertyName("audio")]
        public Audio? Audio { get; set; } // For type "audio"

        [JsonPropertyName("document")]
        public Document? Document { get; set; } // For type "document"

        [JsonPropertyName("location")]
        public Location? Location { get; set; } // For type "location"

        [JsonPropertyName("contacts")]
        public ContactsMessage? ContactsMessage { get; set; } // For type "contacts" (shared contacts)

        [JsonPropertyName("reaction")]
        public Reaction? Reaction { get; set; } // For type "reaction"

        // Note: Expand with more types (e.g., sticker, order) based on future needs
    }

    public class Context
    {
        [JsonPropertyName("from")]
        public string? From { get; set; } // Phone number of the original message sender

        [JsonPropertyName("id")]
        public string? Id { get; set; } // ID of the original message

        // Additional fields like forwarded, frequently_forwarded, etc., if needed
    }

    public class Text
    {
        [JsonPropertyName("body")]
        public string? Body { get; set; }
    }

    public class Interactive
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; } // e.g., "list_reply", "button_reply", "nfm_reply" (for flows), etc.

        [JsonPropertyName("list_reply")]
        public ListReply? List_Reply { get; set; }

        [JsonPropertyName("button_reply")]
        public ButtonReply? Button_Reply { get; set; }

        // Additional interactive types:
        [JsonPropertyName("nfm_reply")]
        public NfmReply? Nfm_Reply { get; set; } // For Native Flow Message replies
    }

    public class ListReply
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }

    public class ButtonReply
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }
    }

    public class NfmReply
    {
        [JsonPropertyName("body")]
        public string? Body { get; set; } // JSON string or parsed object

        [JsonPropertyName("response_json")]
        public string? Response_Json { get; set; } // For flow responses

        // Parse as needed in controller
    }

    public class Button
    {
        [JsonPropertyName("payload")]
        public string? Payload { get; set; }

        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }

    // Additional message type classes
    public class Image
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; } // Media ID

        [JsonPropertyName("mime_type")]
        public string? Mime_Type { get; set; }

        [JsonPropertyName("sha256")]
        public string? Sha256 { get; set; }

        [JsonPropertyName("caption")]
        public string? Caption { get; set; } // Optional
    }

    public class Video
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("mime_type")]
        public string? Mime_Type { get; set; }

        [JsonPropertyName("sha256")]
        public string? Sha256 { get; set; }

        [JsonPropertyName("caption")]
        public string? Caption { get; set; } // Optional
    }

    public class Audio
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("mime_type")]
        public string? Mime_Type { get; set; }

        [JsonPropertyName("sha256")]
        public string? Sha256 { get; set; }

        [JsonPropertyName("voice")]
        public bool? Voice { get; set; } // For voice messages
    }

    public class Document
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("mime_type")]
        public string? Mime_Type { get; set; }

        [JsonPropertyName("sha256")]
        public string? Sha256 { get; set; }

        [JsonPropertyName("caption")]
        public string? Caption { get; set; }

        [JsonPropertyName("filename")]
        public string? Filename { get; set; }
    }

    public class Location
    {
        [JsonPropertyName("longitude")]
        public double? Longitude { get; set; }

        [JsonPropertyName("latitude")]
        public double? Latitude { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("address")]
        public string? Address { get; set; }
    }

    public class ContactsMessage
    {
        [JsonPropertyName("contacts")]
        public List<SharedContact>? Contacts { get; set; } // List of shared contacts
    }

    public class SharedContact
    {
        [JsonPropertyName("name")]
        public Name? Name { get; set; }

        [JsonPropertyName("phones")]
        public List<Phone>? Phones { get; set; }

        [JsonPropertyName("org")]
        public Org? Org { get; set; } // Added to capture "org" from payload

        [JsonPropertyName("addresses")]
        public List<Address>? Addresses { get; set; }

        [JsonPropertyName("birthday")]
        public string? Birthday { get; set; } // e.g., "YYYY-MM-DD"

        [JsonPropertyName("emails")]
        public List<Email>? Emails { get; set; }

        [JsonPropertyName("urls")]
        public List<Url>? Urls { get; set; }
    }

    public class Name
    {
        [JsonPropertyName("first_name")]
        public string? FirstName { get; set; } // Renamed without underscore for cleaner C# style

        [JsonPropertyName("last_name")]
        public string? LastName { get; set; }

        [JsonPropertyName("formatted_name")]
        public string? FormattedName { get; set; }

        // Optional extras from docs
        [JsonPropertyName("middle_name")]
        public string? MiddleName { get; set; }

        [JsonPropertyName("suffix")]
        public string? Suffix { get; set; }

        [JsonPropertyName("prefix")]
        public string? Prefix { get; set; }
    }

    public class Phone
    {
        [JsonPropertyName("phone")]
        public string? PhoneNumber { get; set; } // Renamed without underscore

        [JsonPropertyName("type")]
        public string? Type { get; set; } // e.g., "MOBILE", "WORK", "HOME"

        [JsonPropertyName("wa_id")]
        public string? WaId { get; set; } // Added to capture from payload
    }

    public class Org
    {
        [JsonPropertyName("company")]
        public string? Company { get; set; }

        // Optional extras
        [JsonPropertyName("department")]
        public string? Department { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }
    }

    // Additional optional classes
    public class Address
    {
        [JsonPropertyName("street")]
        public string? Street { get; set; }

        [JsonPropertyName("city")]
        public string? City { get; set; }

        [JsonPropertyName("state")]
        public string? State { get; set; }

        [JsonPropertyName("zip")]
        public string? Zip { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("country_code")]
        public string? CountryCode { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; } // e.g., "HOME", "WORK"
    }

    public class Email
    {
        [JsonPropertyName("email")]
        public string? EmailAddress { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; } // e.g., "WORK", "HOME"
    }

    public class Url
    {
        [JsonPropertyName("url")]
        public string? UrlString { get; set; }

        [JsonPropertyName("type")]
        public string? Type { get; set; } // e.g., "WORK", "HOME"
    }

    public class Reaction
    {
        [JsonPropertyName("emoji")]
        public string? Emoji { get; set; }

        [JsonPropertyName("message_id")]
        public string? Message_Id { get; set; } // ID of the reacted message
    }

    public class Statuses
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; } // Message ID being updated

        [JsonPropertyName("status")]
        public string? Status { get; set; } // e.g., "sent", "delivered", "read", "failed"

        [JsonPropertyName("timestamp")]
        public string? Timestamp { get; set; } // Unix timestamp as string

        [JsonPropertyName("recipient_id")]
        public string? Recipient_Id { get; set; } // Recipient's phone number

        [JsonPropertyName("conversation")]
        public Conversation? Conversation { get; set; } // Optional, for sent/delivered

        [JsonPropertyName("pricing")]
        public Pricing? Pricing { get; set; } // Optional, for sent/delivered

        [JsonPropertyName("errors")]
        public List<Error>? Errors { get; set; } // Optional, for failed
    }

    public class Conversation
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("expiration_timestamp")]
        public string? Expiration_Timestamp { get; set; } // Unix timestamp as string (direct, not nested)

        [JsonPropertyName("origin")]
        public Origin? Origin { get; set; } // Optional
    }

    public class Origin
    {
        [JsonPropertyName("type")]
        public string? Type { get; set; } // e.g., "marketing", "user_initiated", "business_initiated", "referral_conversion"
    }

    public class Pricing
    {
        [JsonPropertyName("billable")]
        public bool? Billable { get; set; } // true/false

        [JsonPropertyName("pricing_model")]
        public string? Pricing_Model { get; set; } // e.g., "CBP", "PMP"

        [JsonPropertyName("category")]
        public string? Category { get; set; } // e.g., "marketing", "service", "business-initiated", "referral_conversion"

        [JsonPropertyName("type")]
        public string? Type { get; set; } // Optional, as seen in your payload ("regular"), though not in standard docs
    }

    public class Error
    {
        [JsonPropertyName("code")]
        public int? Code { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("message")]
        public string? Message { get; set; } // Optional

        [JsonPropertyName("error_data")]
        public ErrorData? Error_Data { get; set; } // Nested details

        [JsonPropertyName("href")]
        public string? Href { get; set; }
    }

    public class ErrorData
    {
        [JsonPropertyName("details")]
        public string? Details { get; set; }
    }
}