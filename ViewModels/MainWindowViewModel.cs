using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using VChatTiny.Interfaces;
using VChatTiny.Store;
using VChatTiny.Services;

namespace VChatTiny.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        public ObservableCollection<QuickMessageItemViewModel> QuickMessages { get; } = new();

        private readonly ISmallTXTFileStore _qMsgStore;
        private readonly ISmallTXTFileStore _configStore;

        [ObservableProperty]
        private string? _message;
        [ObservableProperty]
        private int _port = 5000;
        [ObservableProperty]
        private string _hotKey = "Ctrl+Space";
        [ObservableProperty]
        private string _nickname = "未命名";
        [ObservableProperty]
        private string _avatarPath = "/avatar.png";
        private bool _suppressConfigPersist;
        [ObservableProperty]
        private bool _isConfigOpen;

        partial void OnMessageChanged(string? value)
        {
            ChatMessageService.WriteMessageForCharTypeWriter(Nickname, false, value);
        }

        public MainWindowViewModel()
        {
            var baseDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "VChatTiny");

            var qMsgFilePath = Path.Combine(baseDir, "quick_messages.txt");
            var configFilePath = Path.Combine(baseDir, "config.txt");

            _qMsgStore = new SmallTxtFileStore(qMsgFilePath);
            _configStore = new SmallTxtFileStore(configFilePath);

            LoadMessages();
            LoadConfig();
            Task.Run(() =>
            {
                VChatWebServer.VChatWebServer.StartWebServer(Port);
            });
            Task.Run(() =>
            {
                Services.APIBroadcast.StartUdpBroadcast(Port);
            });
        }

        [RelayCommand]
        public void SendMessage() 
        {
            // 将消息发送到VTypeWriter
            Services.ChatMessageService.WriteMessageForVTypewriter(Message);
            // 将消息发送到EchoLive
            Services.ChatMessageService.WriteMessageForEchoLive(Nickname ?? "匿名", Message);
            // 发送历史记录
            Services.ChatMessageService.WriteMessageForVChatDanmaku(AvatarPath ?? string.Empty, Nickname ?? "匿名", Message);
            // CharTypeWriter发送Enter
            //Services.ChatMessageService.WriteMessageForCharTypeWriter(Nickname ?? "匿名", true, "/enter");
            Message = null;
        }

        public void SendMessage(string message)
        {
            // 将消息发送到VTypeWriter
            Services.ChatMessageService.WriteMessageForVTypewriter(message);
            // 将消息发送到EchoLive
            Services.ChatMessageService.WriteMessageForEchoLive(Nickname ?? "匿名", message);
            // 发送历史记录
            Services.ChatMessageService.WriteMessageForVChatDanmaku(AvatarPath ?? string.Empty, Nickname ?? "匿名", message);
        }

        

        [RelayCommand]
        public void OpenConfigWindow()
        {
            IsConfigOpen = true;
        }

        [RelayCommand]
        public void ChangeLanguage(string culture)
        {
            if (string.IsNullOrWhiteSpace(culture)) return;
            I18NExtension.Culture = new CultureInfo(culture);
        }

        [RelayCommand]
        public void AddQMessage()
        {
            if (string.IsNullOrEmpty(Message)) return;
            QuickMessages.Add(CreateItem(Message));
            Persist();
            Message = null;
        }

        [RelayCommand]
        public void CopyComponents(string type)
        {
            // type: 1 = VChatHistory, 2 = EchoLiveHistory, 3 = EchoLive
            switch (type)
            {
                case "VChatHistory":
                    Clipboard.SetText($"http://localhost:{Port}/VChatHistory/index.html");
                    break;
                case "EchoLiveHistory":
                    Clipboard.SetText($"http://localhost:{Port}/Echo-Live/history.html");
                    break;
                case "EchoLiveChat":
                    Clipboard.SetText($"http://localhost:{Port}/Echo-Live/live.html");
                    break;
                case "CharTypeWriter":
                    Clipboard.SetText($"http://localhost:{Port}/CharTypeWriter/index.html");
                    break;
                default:
                    break;
            }
        }

        private void LoadMessages()
        {
            foreach (var line in _qMsgStore.Load())
            {
                QuickMessages.Add(CreateItem(line));
            }
        }

        private void LoadConfig()
        {
            var lines = _configStore.Load();
            var p = 5000;
            var hk = "Ctrl+Space";
            var nn = "未命名";
            var ap = "/avatar.png";
            if (lines.Count > 0 && int.TryParse(lines[0], out var parsed))
            {
                p = parsed;
            }
            if (lines.Count > 1)
            {
                hk = lines[1];
            }
            if (lines.Count > 2)
            {
                nn = lines[2];
            }
            if (lines.Count > 3)
            {
                ap = lines[3];
            }
            _suppressConfigPersist = true;
            try
            {
                Port = p;
                HotKey = hk;
                Nickname = nn;
                AvatarPath = ap;
            }
            finally
            {
                _suppressConfigPersist = false;
            }
            if (lines.Count == 0)
            {
                PersistConfig();
            }
        }

        private QuickMessageItemViewModel CreateItem(string text)
        {
            return new QuickMessageItemViewModel(
                text,
                onSend: vm => SendMessage(vm.Qmessage),
                onDelete: vm =>
                {
                    QuickMessages.Remove(vm);
                    Persist();
                });
        }

        private void Persist()
        {
            _qMsgStore.Save(QuickMessages.Select(x => x.Qmessage));
        }

        private void PersistConfig()
        {
            if (_suppressConfigPersist) return;
            _configStore.Save(new[] { Port.ToString(), HotKey ?? string.Empty, Nickname ?? string.Empty, AvatarPath ?? string.Empty });
        }

        partial void OnPortChanged(int value)
        {
            PersistConfig();
        }

        partial void OnHotKeyChanged(string value)
        {
            PersistConfig();
        }

        partial void OnNicknameChanged(string value)
        {
            PersistConfig();
        }

        partial void OnAvatarPathChanged(string value)
        {
            PersistConfig();
        }

        [RelayCommand]
        public void SelectAvatar()
        {
            var ofd = new OpenFileDialog
            {
                Title = "选择头像",
                Filter = "图片文件|*.png;*.jpg;*.jpeg;*.gif;*.bmp",
                Multiselect = false,
                CheckFileExists = true
            };
            if (ofd.ShowDialog() == true)
            {
                var srcPath = ofd.FileName;
                var ext = Path.GetExtension(srcPath);
                if (string.IsNullOrWhiteSpace(ext))
                {
                    MessageBox.Show("请选择有效的图片文件");
                    return;
                }
                ext = ext.ToLowerInvariant();

                var baseDir = Directory.GetCurrentDirectory();
                var assetsDir = Path.Combine(baseDir, "assets");
                Directory.CreateDirectory(assetsDir);

                var destPath = Path.Combine(assetsDir, "avatar" + ext);

                try
                {
                    foreach (var old in Directory.GetFiles(assetsDir, "avatar.*"))
                    {
                        if (!string.Equals(old, destPath, StringComparison.OrdinalIgnoreCase))
                        {
                            try { File.Delete(old); } catch { }
                        }
                    }

                    File.Copy(srcPath, destPath, true);

                    AvatarPath = "/avatar" + ext;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("复制头像失败: " + ex.Message);
                }
            }
        }
    }
}
