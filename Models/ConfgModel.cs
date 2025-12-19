using System;
using System.Collections.Generic;
using System.Text;

namespace VChatTiny.Models
{
    public class ConfgModel
    {
        // web服务器端口
        public int WebPort { get; set; } = 5000;

        // 快捷发送快捷键
        public string QuickSendHotKey { get; set; } = "Ctrl+Enter";
    }
}
