using MesonApp.Views;
using System.Windows;

namespace MesonApp.Utils
{
    public static class ToastUtil
    {
        // 记录当前显示的所有 Toast 窗口，用于计算偏移避免完全重叠
        private static readonly List<ToastWindow> ActiveToasts = new List<ToastWindow>();
        /// <summary>
        /// 显示一个 Toast 消息
        /// </summary>
        /// <param name="message">消息内容</param>
        /// <param name="durationMillSeconds">显示毫秒秒，默认1000</param>
        public static void Show(string message, double durationMillSeconds = 1000)
        {
            // 确保在 UI 线程上创建窗口
            if (Application.Current == null) return; // 安全保护

            Application.Current.Dispatcher.Invoke(() =>
            {
                var toast = new ToastWindow(message, durationMillSeconds)
                {
                    
                    //Left = SystemParameters.WorkArea.Right - 320,
                    //Top = SystemParameters.WorkArea.Bottom - 80
                };

                // 计算偏移：根据现有 Toast 数量向上叠加，避免重叠
                lock (ActiveToasts)
                {
                    int offset = ActiveToasts.Count * 70; // 每个 Toast 间隔 70 像素
                    toast.Top -= offset;

                    // 注册关闭事件，从活动列表中移除
                    toast.Closed += (s, e) =>
                    {
                        lock (ActiveToasts)
                        {
                            ActiveToasts.Remove(toast);
                        }
                    };

                    ActiveToasts.Add(toast);
                }

                toast.Show();
            });
        }
    }
}
