using System;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Input;
using System.Runtime.InteropServices;

namespace WaistGuard
{
    public partial class RestWindow : Window
    {
        private DispatcherTimer? timer;
        private TimeSpan remainingTime;
        public event EventHandler? RestCompleted;

        public static string[] DefaultTips { get; set; } = new[]
        {
            "长时间的疲劳容易导致错误和失误，所以请务必注意休息，让身体和精神都得到放松，避免不必要的压力和紧张。",
            "亲爱的，你的努力我看在眼里，但请别让工作影响了你的身体和心情。记得休息一下，让疲惫的身心得到放松。",
            "没有什么比健康的身体和愉快的心情更重要了。所以，请放下手头的工作，让自己休息一下，享受片刻的宁静。",
            "别让疲惫埋没了你的笑容，休息是为了更好地奋斗！"
        };

        private int currentTipIndex = 0;
        private DispatcherTimer? tipsTimer;

        public RestWindow(int restMinutes)
        {
            InitializeComponent();
            
            remainingTime = TimeSpan.FromMinutes(restMinutes);
            UpdateCountdownDisplay();

            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            timer.Tick += Timer_Tick;
            timer.Start();

            tipsTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            tipsTimer.Tick += TipsTimer_Tick;
            tipsTimer.Start();

            TipsText.Text = DefaultTips[0];
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            remainingTime = remainingTime.Subtract(TimeSpan.FromSeconds(1));
            
            if (remainingTime.TotalSeconds <= 0)
            {
                timer?.Stop();
                RestCompleted?.Invoke(this, EventArgs.Empty);
                this.Close();
                return;
            }

            UpdateCountdownDisplay();
        }

        private void UpdateCountdownDisplay()
        {
            CountdownLabel.Content = $"{remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}";
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            e.Handled = true;  // 阻止所有键盘输入
            
            // 禁用常用的系统快捷键
            if (e.Key == Key.System && e.SystemKey == Key.F4)  // 禁用 Alt+F4
            {
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)  // 禁用 ESC
            {
                e.Handled = true;
            }
            else if (e.Key == Key.Tab)  // 禁用 Tab
            {
                e.Handled = true;
            }
            else if (e.Key == Key.System && e.SystemKey == Key.Tab)  // 禁用 Alt+Tab
            {
                e.Handled = true;
            }
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            
            // 禁用窗口的关闭按钮
            var hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            var style = NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_STYLE);
            style &= ~NativeMethods.WS_SYSMENU;
            NativeMethods.SetWindowLong(hwnd, NativeMethods.GWL_STYLE, style);
        }

        private void TipsTimer_Tick(object? sender, EventArgs e)
        {
            currentTipIndex = (currentTipIndex + 1) % DefaultTips.Length;
            TipsText.Text = DefaultTips[currentTipIndex];
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            timer?.Stop();
            RestCompleted?.Invoke(this, EventArgs.Empty);
            this.Close();
        }
    }
}

// 添加 Win32 API 调用
internal static class NativeMethods
{
    public const int GWL_STYLE = -16;
    public const int WS_SYSMENU = 0x80000;

    [DllImport("user32.dll", SetLastError = true)]
    public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
} 