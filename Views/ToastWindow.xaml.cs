using System.Windows;
using System.Windows.Threading;

namespace MesonApp.Views
{
    /// <summary>
    /// ToastWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ToastWindow : Window
    {
        private readonly DispatcherTimer _timer;
        public ToastWindow(string message, double durationMillSeconds)
        {
            InitializeComponent();
            MessageText.Text = message;

            // 设置自动关闭定时器
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(durationMillSeconds)
            };
            _timer.Tick += (s, e) =>
            {
                _timer.Stop();
                this.Close();
            };
            _timer.Start();

            // 鼠标进入时取消自动关闭（可选增强）
            this.MouseEnter += (s, e) => _timer.Stop();
            this.MouseLeave += (s, e) => _timer.Start();
        }
    }
}
