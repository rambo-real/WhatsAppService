using System.Dynamic;

namespace WhatsappNet.Api.Util
{
    // Nested helper classes for dynamic list structure
    public class Button
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
    }

    public class ListSection
    {
        public string? Title { get; set; }
        public List<ListRow> Rows { get; set; } = new List<ListRow>();
    }

    public class ListRow
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }  // Optional: can be null/empty
    }

    public class Util: IUtil
    {
        public object SendTextMessage(string message, string number)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "text",
                text = new
                {
                    preview_url = false,
                    body = message
                }
            };
        }

        public object SendReplyToTextMessage(string message, string number, string msgId)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "text",
                text = new
                {
                    preview_url = false,
                    body = message
                }
            };
        }

        public object SendTextWithPreviewURL(string message, string number)
        {
            return new
            {
                messaging_product = "whatsapp",
                to = number,
                text = new
                {
                    preview_url = true,
                    body = message
                }
            };
        }

        public object SendReplyWithReactionMessage(string number, string msgId, string emoji = "\u23F3")
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "reaction",
                reaction = new
                {
                    message_id = msgId,
                    emoji = emoji
                }
            };
        }

        public object SendImageMessageByID(string number, string imageId)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "image",
                image = new
                {
                    id = imageId
                }
            };
        }

        public object SendReplyToImageMessageByID(string number, string msgId, string imageId)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "image",
                image = new
                {
                    id = imageId
                }
            };
        }

        public object SendImageMessageByURL(string number, string url)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "image",
                image = new
                {
                    link = url
                }
            };
        }

        public object SendReplyToImageMessageByURL(string number, string msgId, string url, string caption)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "image",
                image = new
                {
                    link = url,
                    caption = caption
                }
            };
        }

        public object SendAudioMessageByID(string number, string audioId)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "audio",
                audio = new
                {
                    id = audioId
                }
            };
        }

        public object SendReplyToAudioMessageByID(string number, string msgId, string audioId)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "audio",
                audio = new
                {
                    id = audioId
                }
            };
        }

        public object SendAudioMessageByURL(string number, string url)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "audio",
                audio = new
                {
                    link = url
                }
            };
        }

        public object SendReplyToAudioMessageByURL(string number, string msgId, string url)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "audio",
                audio = new
                {
                    link = url
                }
            };
        }

        public object SendDocumentMessageByID(string number, string docId, string caption, string fileName)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "document",
                document = new
                {
                    id = docId,
                    caption = caption,
                    filename = fileName
                }
            };
        }

        public object SendReplyToDocumentMessageByID(string number, string msgId, string docId, string caption, string fileName)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "document",
                document = new
                {
                    id = docId,
                    caption = caption,
                    filename = fileName
                }
            };
        }

        public object SendDocumentMessageByURL(string number, string url, string caption)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "document",
                document = new
                {
                    link = url,
                    caption = caption
                }
            };
        }

        public object SendReplyToDocumentMessageByURL(string number, string msgId, string url, string caption)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "document",
                document = new
                {
                    link = url,
                    caption = caption
                }
            };
        }

        public object SendStickerMessageByID(string number, string stickerId)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "sticker",
                sticker = new
                {
                    id = stickerId
                }
            };
        }

        public object SendReplyToStickerMessageByID(string number, string msgId, string stickerId)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "sticker",
                sticker = new
                {
                    id = stickerId
                }
            };
        }

        public object SendStickerMessageByURL(string number, string url)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "sticker",
                sticker = new
                {
                    link = url
                }
            };
        }

        public object SendReplyToStickerMessageByURL(string number, string msgId, string url)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "sticker",
                sticker = new
                {
                    link = url
                }
            };
        }

        public object SendVideoMessageByID(string number, string videoId, string caption)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "video",
                video = new
                {
                    id = videoId,
                    caption = caption
                }
            };
        }

        public object SendReplyToVideoMessageByID(string number, string msgId, string videoId, string caption)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "video",
                video = new
                {
                    id = videoId,
                    caption = caption
                }
            };
        }

        public object SendVideoMessageByURL(string number, string url, string caption)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "video",
                video = new
                {
                    link = url,
                    caption = caption
                }
            };
        }

        public object SendReplyToVideoMessageByURL(string number, string msgId, string url, string caption)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "video",
                video = new
                {
                    link = url,
                    caption = caption
                }
            };
        }

        public object SendContactMessage(string number, string contactName, string contactPhone, string contactEmail)
        {
            return new
            {
                messaging_product = "whatsapp",
                to = number,
                type = "contacts",
                contacts = new List<object>
                {
                    new
                    {
                        emails = new List<object>
                        {
                            new
                            {
                                email = contactEmail,
                                type = "WORK"
                            }
                        },
                        name = new
                        {
                            formatted_name = contactName
                        },
                        phones = new List<object>
                        {
                            new
                            {
                                phone = contactPhone,
                                wa_id = contactPhone,
                                type = "MOBILE"
                            }
                        }
                    }
                }
            };
        }

        public object SendReplyToContactMessage(string number, string msgId, string contactName, string contactPhone, string contactEmail)
        {
            return new
            {
                messaging_product = "whatsapp",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "contacts",
                contacts = new List<object>
                {
                    new
                    {
                        emails = new List<object>
                        {
                            new
                            {
                                email = contactEmail,
                                type = "WORK"
                            }
                        },
                        name = new
                        {
                            formatted_name = contactName
                        },
                        phones = new List<object>
                        {
                            new
                            {
                                phone = contactPhone,
                                wa_id = contactPhone,
                                type = "MOBILE"
                            }
                        }
                    }
                }
            };
        }

        public object SendLocationMessage(string number, double lat, double lng, string locationName, string locationAddress)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "location",
                location = new
                {
                    latitude = lat,
                    longitude = lng,
                    name = locationName,
                    address = locationAddress
                }
            };
        }

        public object SendReplyToLocationMessage(string number, string msgId, double lat, double lng, string locationName, string locationAddress)
        {
            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                context = new
                {
                    message_id = msgId
                },
                type = "location",
                location = new
                {
                    latitude = lat,
                    longitude = lng,
                    name = locationName,
                    address = locationAddress
                }
            };
        }

        public object SendListMessage(string number, string bodyText, string buttonText, List<ListSection> sections, string headerText, string footerText)
        {
            dynamic interactive = new ExpandoObject();
            interactive.type = "list";

            if (!string.IsNullOrEmpty(headerText))
            {
                interactive.header = new { type = "text", text = headerText };
            }

            interactive.body = new { text = bodyText };

            if (!string.IsNullOrEmpty(footerText))
            {
                interactive.footer = new { text = footerText };
            }

            interactive.action = new
            {
                button = buttonText,
                sections = sections.Select(s => new
                {
                    title = s.Title,
                    rows = s.Rows.Select(r => new
                    {
                        id = r.Id,
                        title = r.Title,
                        description = r.Description
                    }).ToList()
                }).ToList()
            };

            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "interactive",
                interactive
            };
        }

        public object SendReplyToListMessage(string number, string msgId, string bodyText, string buttonText, List<ListSection> sections, string headerText, string footerText)
        {
            dynamic message = SendListMessage(number, bodyText, buttonText, sections, headerText, footerText);
            return new
            {
                messaging_product = message.messaging_product,
                recipient_type = message.recipient_type,
                to = message.to,
                context = new { message_id = msgId },
                type = message.type,
                interactive = message.interactive
            };
        }

        public object SendButtonMessage(string number, string bodyText, List<Button> buttons, string headerText, string footerText)
        {
            dynamic interactive = new ExpandoObject();
            interactive.type = "button";

            if (!string.IsNullOrEmpty(headerText))
            {
                interactive.header = new { type = "text", text = headerText };
            }

            interactive.body = new { text = bodyText };

            if (!string.IsNullOrEmpty(footerText))
            {
                interactive.footer = new { text = footerText };
            }

            interactive.action = new
            {
                buttons = buttons.Select(b => new
                {
                    type = "reply",
                    reply = new
                    {
                        id = b.Id,
                        title = b.Title
                    }
                }).ToList()
            };

            return new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = number,
                type = "interactive",
                interactive
            };
        }

        public object SendReplyToButtonMessage(string number, string msgId, string bodyText, List<Button> buttons, string headerText, string footerText)
        {
            dynamic message = SendButtonMessage(number, bodyText, buttons, headerText, footerText);
            return new
            {
                messaging_product = message.messaging_product,
                recipient_type = message.recipient_type,
                to = message.to,
                context = new { message_id = msgId },
                type = message.type,
                interactive = message.interactive
            };
        }
    }
}
