using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace VChatTiny.ViewModels
{
    public partial class QuickMessageItemViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _qmessage;

        public IRelayCommand SendCommand { get; }
        public IRelayCommand DeleteCommand { get; }


        public QuickMessageItemViewModel(
            string message,
            Action<QuickMessageItemViewModel> onSend,
            Action<QuickMessageItemViewModel> onDelete)
        {
            Qmessage = message;
           

            SendCommand = new RelayCommand(() => onSend(this));
            DeleteCommand = new RelayCommand(() => onDelete(this));
        }
    }
}
