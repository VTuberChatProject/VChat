using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace VChatTiny.ViewModels
{
    public partial class ConfigWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _port = 5000;
    }
}
