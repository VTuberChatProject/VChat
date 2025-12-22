using EchoLiveAPIMsgXMLConventer.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using VChatWebServer.Models.Messages;

namespace VChatTiny.Services
{
    public static class ChatMessageService
    {
        public static void WriteMessageForVTypewriter(string? msg)
        {
            if (string.IsNullOrEmpty(msg)) return;
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "VTypewriter");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, "VTypewriterText.txt");
            File.WriteAllText(path, msg);
        }

        public static void WriteMessageForEchoLive(string name, string? msg)
        {
            if (string.IsNullOrEmpty(msg)) return;
            string xmlmsg = $"<Paragraph>{msg}</Paragraph>";
            var messageData = new EchoLiveAPIMsgXMLConventer.Models.MessageData(name, xmlmsg)
            {
                target = "@__client",
                from = new EchoLiveAPIMsgXMLConventer.Models.EchoLiveBasicAPI.EchoLiveFrom()
                {
                    name = "VChatTiny",
                    uuid = Guid.NewGuid().ToString(),
                    type = "server",
                    timestamp = new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds()
                }
            };
            var jsonStr = messageData.GetJsonStr();
            VChatWebServer.VChatWebServer.SendJsonMsg(jsonStr);
        }

        public static void WriteMessageForVChatDanmaku(string avatar, string name, string? msg)
        {
            if (string.IsNullOrEmpty(msg)) return;
            MessageBase message = new UserMessage()
            {
                Action = "user-message",
                Target = "@vchat_danmaku",
                From = new VChatWebServer.Models.Common.FromInfo()
                {
                    Name = "VChatTiny",
                    Uuid = Guid.NewGuid().ToString(),
                    Type = "user",
                    Timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                },
                Data = new VChatWebServer.Models.Data.UserMessageData()
                {
                    Id = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                    Content = msg,
                    IsImageMsg = false,
                    ImageUrl = string.Empty,
                    User = new VChatWebServer.Models.Common.UserInfo()
                    {
                        Name = name,
                        Avatar = avatar
                    },
                    Right = false,
                    Platform = "VChatTiny"
                }
            };
            var jsonStr = JsonSerializer.Serialize(message);
            VChatWebServer.VChatWebServer.SendJsonMsg(jsonStr);
        }

        public static void WriteMessageForCharTypeWriter(string name, bool isOpera, string? msg)
        {
            MessageBase message;
            if (isOpera)
            {
                message = new OperaMessage()
                {
                    Action = "opera-message",
                    Target = "@char_typewriter",
                    From = new VChatWebServer.Models.Common.FromInfo()
                    {
                        Name = name,
                        Uuid = Guid.NewGuid().ToString(),
                        Type = "user",
                        Timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                    },
                    Data = new VChatWebServer.Models.Data.OperaData()
                    {
                        Id = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                        Opera = msg,
                        User = new VChatWebServer.Models.Common.UserInfo()
                        {
                            Name = name,
                            Avatar = ""
                        },
                        Platform = "VChatTiny"
                    }
                };
            } else
            {
                message = new CharMessage()
                {
                    Action = "char-message",
                    Target = "@char_typewriter",
                    From = new VChatWebServer.Models.Common.FromInfo()
                    {
                        Name = name,
                        Uuid = Guid.NewGuid().ToString(),
                        Type = "user",
                        Timestamp = DateTimeOffset.Now.ToUnixTimeMilliseconds()
                    },
                    Data = new VChatWebServer.Models.Data.CharData()
                    {
                        Id = DateTimeOffset.Now.ToUnixTimeMilliseconds(),
                        Char = msg,
                        User = new VChatWebServer.Models.Common.UserInfo()
                        {
                            Name = name,
                            Avatar = ""
                        },
                        Platform = "VChatTiny"
                    }
                };
            }
            var jsonStr = JsonSerializer.Serialize(message);
            VChatWebServer.VChatWebServer.SendJsonMsg(jsonStr);
        }
    }
}
