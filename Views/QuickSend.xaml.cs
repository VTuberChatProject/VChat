using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace VChatTiny.Views
{
    /// <summary>
    /// QuickSend.xaml 的交互逻辑
    /// </summary>
    public partial class QuickSend : Window
    {
        public QuickSend()
        {
            InitializeComponent();
            DataContext = (Application.Current.MainWindow as MainWindow)?.DataContext;
            if (Application.Current.MainWindow != null)
            {
                Application.Current.MainWindow.Closed += (s, e) => { if (IsVisible) Close(); };
            }
            CenterOnMouseScreen();
            Loaded += (s, e) =>
            {
                Activate();
                try
                {
                    var handle = new WindowInteropHelper(this).Handle;
                    ShowWindow(handle, SW_SHOW);
                    SetForegroundWindow(handle);
                }
                catch { }
                QuickInput.Focus();
                Keyboard.Focus(QuickInput);
                Dispatcher.BeginInvoke(() => { QuickInput.Focus(); Keyboard.Focus(QuickInput); QuickInput.SelectAll(); }, System.Windows.Threading.DispatcherPriority.Input);
            };
            Deactivated += (s, e) => { if (IsVisible) Close(); };
        }

        private void QuickInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                if (DataContext is VChatTiny.ViewModels.MainWindowViewModel vm)
                {
                    if (vm.SendMessageCommand.CanExecute(null)) vm.SendMessageCommand.Execute(null);
                }
                Close();
            }
            else if (e.Key == Key.Escape)
            {
                Close();
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        struct POINT { public int X; public int Y; }
        [StructLayout(LayoutKind.Sequential)]
        struct RECT { public int Left; public int Top; public int Right; public int Bottom; }
        [StructLayout(LayoutKind.Sequential)]
        struct MONITORINFO { public int cbSize; public RECT rcMonitor; public RECT rcWork; public int dwFlags; }
        const uint MONITOR_DEFAULTTONEAREST = 2;
        [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT lpPoint);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);
        [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
        const int SW_SHOW = 5;

        private void CenterOnMouseScreen()
        {
            GetCursorPos(out var pt);
            var hMon = MonitorFromPoint(pt, MONITOR_DEFAULTTONEAREST);
            var mi = new MONITORINFO { cbSize = Marshal.SizeOf<MONITORINFO>() };
            if (GetMonitorInfo(hMon, ref mi))
            {
                var w = mi.rcWork;
                var waWidth = w.Right - w.Left;
                var waHeight = w.Bottom - w.Top;
                Left = w.Left + (waWidth - Width) / 2.0;
                Top = w.Top + (waHeight - Height) / 3.0;
            }
        }
    }
}
