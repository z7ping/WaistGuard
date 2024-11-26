using System;
using System.Windows;
using System.Windows.Threading;

namespace WaistGuard
{
    public partial class PreRestWindow : Window
    {
        private DispatcherTimer? timer;
        private int remainingSeconds = 30;
        public bool IsDelayed { get; private set; }

        public PreRestWindow()
        {
            InitializeComponent();
            
            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            timer.Tick += Timer_Tick;
            timer.Start();
            UpdateCountdown();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            remainingSeconds--;
            UpdateCountdown();
            
            if (remainingSeconds <= 0)
            {
                timer?.Stop();
                this.Close();
            }
        }

        private void UpdateCountdown()
        {
            CountdownText.Text = $"即将开始休息：{remainingSeconds}秒";
        }

        private void DelayButton_Click(object sender, RoutedEventArgs e)
        {
            IsDelayed = true;
            timer?.Stop();
            this.Close();
        }
    }
} 