using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using VChatTiny.Interfaces;

namespace VChatTiny.Store
{
    /// <summary>
    /// 快速消息文本存储
    /// </summary>
    public sealed class SmallTxtFileStore : ISmallTXTFileStore
    {
        private readonly string _filePath;

        public SmallTxtFileStore(string filePath)
        {
            _filePath = filePath;
        }

        public IReadOnlyList<string> Load()
        {
            if (!File.Exists(_filePath))
                return Array.Empty<string>();

            return File.ReadAllLines(_filePath, Encoding.UTF8)
                       .Where(l => !string.IsNullOrWhiteSpace(l))
                       .ToList();
        }

        public void Save(IEnumerable<string> messages)
        {
            var dir = Path.GetDirectoryName(_filePath)!;
            Directory.CreateDirectory(dir);

            File.WriteAllLines(_filePath, messages, Encoding.UTF8);
        }
    }
}
