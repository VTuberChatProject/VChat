using System;
using System.Collections.Generic;
using System.Text;

namespace VChatTiny.Interfaces
{
    public interface ISmallTXTFileStore
    {
        IReadOnlyList<string> Load();
        void Save(IEnumerable<string> messages);
    }
}
