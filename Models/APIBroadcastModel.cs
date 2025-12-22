using System;
using System.Collections.Generic;
using System.Text;

namespace VChatTiny.Models
{
    public class APIBroadcastModel
    {
        public int Version { get; set; } = 1;
        public string Service { get; set; } = "VChatTiny";

        public int ApiPort { get; set; }
    }
}
