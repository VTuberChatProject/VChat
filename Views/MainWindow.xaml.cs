using System.ComponentModel;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VChatTiny.Services;
using VChatTiny.ViewModels;

namespace VChatTiny.Views
{
    public partial class MainWindow : Window
    {
        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_WIN = 0x0008;
        private const uint MOD_NOREPEAT = 0x4000;
        private const int HOTKEY_ID = 0x1001;
        private HwndSource? _source;
        private MainWindowViewModel? _vm;
        private bool _hotKeyRegistered;
        private bool _hotKeyAutoRegisterDisabled;

        public MainWindow()
        {
            InitializeComponent();
            _vm = new MainWindowViewModel();
            DataContext = _vm;
            _vm.PropertyChanged += Vm_PropertyChanged;
            //TextCompositionManager.AddPreviewTextInputHandler(ContentTextBox, OnTextInput);
            //TextCompositionManager.AddTextInputUpdateHandler(ContentTextBox, OnTextInputUpdate);
            //ContentTextBox.PreviewKeyDown += OnPreviewKeyDown;
            Debug.WriteLine("MainWindow constructed");
        }

        private void ConfigPopup_Closed(object sender, EventArgs e)
        {
            Activate();
            Focus();
            Debug.WriteLine("Config popup closed, focus returned to main window");
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            if (EnsureHwndSource())
            {
                RegisterHotKeyString(_vm?.HotKey);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            UnregisterHotKey();
            base.OnClosed(e);
            Debug.WriteLine("MainWindow closed, hotkey unregistered");
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            if (!_hotKeyRegistered && !_hotKeyAutoRegisterDisabled)
            {
                if (EnsureHwndSource())
                {
                    RegisterHotKeyString(_vm?.HotKey);
                }
            }
        }

        private void Vm_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (sender is MainWindowViewModel vm && e.PropertyName == nameof(MainWindowViewModel.HotKey))
            {
                _hotKeyAutoRegisterDisabled = false;
                RegisterHotKeyString(vm.HotKey);
                Debug.WriteLine($"HotKey changed to {vm.HotKey}");
            }
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
            {
                var lp = lParam.ToInt64();
                var mods = (uint)(lp & 0xFFFF);
                var vk = (uint)((lp >> 16) & 0xFFFF);
                Debug.WriteLine($"WM_HOTKEY received: mods={mods}, vk={vk}");
                ShowQuickSend();
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void ShowQuickSend()
        {
            //if (DataContext is MainWindowViewModel vm)
            //{
            //    vm.MessageInput = string.Empty;
            //}
            var qs = new VChatTiny.Views.QuickSend
            {
                DataContext = DataContext
            };
            qs.Show();
            qs.Activate();
            Debug.WriteLine("QuickSend window shown and activated");
        }

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private void UnregisterHotKey()
        {
            if (_source != null)
            {
                var handle = _source.Handle;
                UnregisterHotKey(handle, HOTKEY_ID);
                Debug.WriteLine("HotKey unregistered");
            }
            _hotKeyRegistered = false;
        }

        private void RegisterHotKeyString(string? hotKey)
        {
            UnregisterHotKey();
            if (_source == null)
            {
                Debug.WriteLine("RegisterHotKey skipped: _source is null");
                return;
            }
            if (string.IsNullOrWhiteSpace(hotKey))
            {
                Debug.WriteLine("RegisterHotKey skipped: hotKey is null or empty");
                return;
            }
            var handle = _source.Handle;
            if (!TryParseHotKey(hotKey, out var mods, out var vk)) return;
            mods |= MOD_NOREPEAT;
            var ok = RegisterHotKey(handle, HOTKEY_ID, mods, vk);
            Debug.WriteLine($"RegisterHotKey('{hotKey}') mods={mods} vk={vk} ok={ok}");
            if (!ok)
            {
                MessageBox.Show("全局快捷键注册失败，可能已被其他程序占用。", "快捷键", MessageBoxButton.OK, MessageBoxImage.Warning);
                _hotKeyAutoRegisterDisabled = true;
            }
            _hotKeyRegistered = ok;
        }

        private static bool TryParseHotKey(string s, out uint mods, out uint vk)
        {
            mods = 0;
            vk = 0;
            var parts = s.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 0) return false;
            for (int i = 0; i < parts.Length; i++)
            {
                var token = parts[i];
                var t = token.ToLowerInvariant();
                if (t == "ctrl" || t == "control") { mods |= MOD_CONTROL; continue; }
                if (t == "alt") { mods |= MOD_ALT; continue; }
                if (t == "shift") { mods |= MOD_SHIFT; continue; }
                if (t == "win" || t == "windows") { mods |= MOD_WIN; continue; }
                if (i == parts.Length - 1)
                {
                    if (Enum.TryParse<Key>(token, true, out var parsedKey))
                    {
                        vk = (uint)KeyInterop.VirtualKeyFromKey(parsedKey);
                        return true;
                    }
                    if (TryMapSpecialKey(t, out var mappedKey))
                    {
                        vk = (uint)KeyInterop.VirtualKeyFromKey(mappedKey);
                        return true;
                    }
                    if (token.Length == 1)
                    {
                        var ch = token.ToUpperInvariant()[0];
                        if (ch >= 'A' && ch <= 'Z')
                        {
                            var k = Key.A + (ch - 'A');
                            vk = (uint)KeyInterop.VirtualKeyFromKey(k);
                            return true;
                        }
                        if (ch >= '0' && ch <= '9')
                        {
                            var k = Key.D0 + (ch - '0');
                            vk = (uint)KeyInterop.VirtualKeyFromKey(k);
                            return true;
                        }
                    }
                    if (t.StartsWith("f") && int.TryParse(t.Substring(1), out var fn) && fn >= 1 && fn <= 24)
                    {
                        var k = Key.F1 + (fn - 1);
                        vk = (uint)KeyInterop.VirtualKeyFromKey(k);
                        return true;
                    }
                    return false;
                }
            }
            return false;
        }

        private static bool TryMapSpecialKey(string t, out Key key)
        {
            key = Key.None;
            if (t is "enter" or "return") { key = Key.Return; return true; }
            if (t is "esc" or "escape") { key = Key.Escape; return true; }
            if (t is "space" or "spacebar") { key = Key.Space; return true; }
            if (t is "tab") { key = Key.Tab; return true; }
            if (t is "backspace" or "back") { key = Key.Back; return true; }
            if (t is "delete" or "del") { key = Key.Delete; return true; }
            if (t is "insert" or "ins") { key = Key.Insert; return true; }
            if (t is "up" or "uparrow") { key = Key.Up; return true; }
            if (t is "down" or "downarrow") { key = Key.Down; return true; }
            if (t is "left" or "leftarrow") { key = Key.Left; return true; }
            if (t is "right" or "rightarrow") { key = Key.Right; return true; }
            return false;
        }

        private bool EnsureHwndSource()
        {
            if (_source != null) return true;
            var handle = new WindowInteropHelper(this).Handle;
            if (handle != IntPtr.Zero)
            {
                _source = HwndSource.FromHwnd(handle);
            }
            if (_source == null)
            {
                _source = HwndSource.FromVisual(this) as HwndSource;
            }
            if (_source != null)
            {
                _source.AddHook(HwndHook);
                Debug.WriteLine($"EnsureHwndSource success, handle={_source.Handle}");
                return true;
            }
            Debug.WriteLine("EnsureHwndSource failed");
            return false;
        }

        //// 输入法组成阶段（拼音/候选中）
        //private void OnTextInputUpdate(object sender, TextCompositionEventArgs e)
        //{
        //    Trace.WriteLine($"⌨️ 拼音阶段 (Composition): \"{e.TextComposition.CompositionText}\"");
        //}

        //// ✅ 处理按键（空格、删除等）
        //private async void OnPreviewKeyDown(object sender, KeyEventArgs e)
        //{
        //    string operaKey = "";

        //    // 捕获空格键
        //    if (e.Key == Key.Space)
        //    {
        //        Trace.WriteLine("🟩 空格被按下");
        //        operaKey = "/space";
        //        //e.Handled = true; // 可选
        //    }
        //    // 捕获删除键
        //    else if (e.Key == Key.Back)
        //    {
        //        Trace.WriteLine("🟥 删除键被按下 (Backspace)");
        //        operaKey = "/backspace";
        //        //e.Handled = true; // 可选
        //    }
        //    else if (e.Key == Key.Delete)
        //    {
        //        Trace.WriteLine("🟥 删除键被按下 (Delete)");
        //        operaKey = "/delete";
        //        //e.Handled = true; // 可选
        //    }
        //    //else if (e.Key == Key.Enter)
        //    //{
        //    //    Trace.WriteLine("🟥 回车被按下 (Enter)");
        //    //    operaKey = "/enter";
        //    //    //e.Handled = true; // 可选
        //    //}
            

        //    try
        //    {
        //        ChatMessageService.WriteMessageForCharTypeWriter(_vm.Nickname, true, operaKey);
        //        Console.WriteLine("✅ 发送成功");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("❌ 发送失败: " + ex.Message);
        //    }
        //}

        //// 输入法确认阶段（真正的文字上屏）
        //private async void OnTextInput(object sender, TextCompositionEventArgs e)
        //{
        //    string confirmedText = e.TextComposition.Text; // ✅ 确认后的文字
        //    Trace.WriteLine($"✅ 确认输入: \"{confirmedText}\"");

        //    if (!string.IsNullOrEmpty(confirmedText))
        //    {
        //        try
        //        {
        //            ChatMessageService.WriteMessageForCharTypeWriter(_vm.Nickname, false, confirmedText);
        //            Console.WriteLine("✅ 发送成功");
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine("❌ 发送失败: " + ex.Message);
        //        }
        //    }
        //}
    }
}
