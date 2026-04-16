using H.NotifyIcon;
using MesonApp.Global;
using MesonApp.Utils;
using MesonApp.Views;
using System.IO.Pipes;
using System.Windows;

namespace MesonApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {

        private const string UniqueMutexName = "Usesoon_Meson_UniqueMutex";
        private Mutex? _mutex;
        private MainWindow? _mainWindow;
        private TaskbarIcon? _trayIcon;

        public MainWindow? GetMainWindow()
        {
            return _mainWindow;
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            bool isNewInstance;
            _mutex = new Mutex(true, UniqueMutexName, out isNewInstance);

            if (!isNewInstance)
            {
                ActivateExistingInstance();
                Environment.Exit(0);
                return;
            }

            // 2. 正常启动
            base.OnStartup(e);
            LogUtil.Initialize(); // 初始化日志
            using (var db = new DatabaseContext())
            {
                db.Database.EnsureCreated();
            }

            // 设置全局异常处理
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            DispatcherUnhandledException += OnDispatcherUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;

            // 3. 创建主窗口，并确保句柄创建（即使隐藏）
            _mainWindow = new MainWindow();
            _mainWindow.Show();
            _trayIcon = (TaskbarIcon)_mainWindow.FindName("taskbarIcon");

            // 4. 启动管道服务器（在后台线程）
            StartPipeServer();
        }

        private void StartPipeServer()
        {
            Task.Run(() =>
            {
                while (true)
                {
                    using (var server = new NamedPipeServerStream("MesonPipe", PipeDirection.In))
                    {
                        server.WaitForConnection();
                        // 通知 UI 线程显示窗口
                        Current.Dispatcher.Invoke(() => ShowMainWindow());
                    }
                }
            });
        }



        private void ShowMainWindow()
        {
            if (_mainWindow == null) return;
            if (!_mainWindow.IsVisible)_mainWindow.Show();
            if (_mainWindow.WindowState == WindowState.Minimized)_mainWindow.WindowState = WindowState.Normal;
            _mainWindow.Activate();
            _mainWindow.Topmost = true;
        }


        /// <summary>
        /// 激活已存在的实例（显示其主窗口）
        /// </summary>
        private static void ActivateExistingInstance()
        {
            try
            {
                using (var client = new NamedPipeClientStream(".", "MesonPipe", PipeDirection.Out))
                {
                    client.Connect(1000);
                    client.WriteByte(0);
                }
            }
            catch { }
        }

        override protected void OnExit(ExitEventArgs e)
        {
            try
            {
                if (_mainWindow != null)
                {
                    var id = _mainWindow.model ? .SelectedTask ? .Id ?? string.Empty;
                    MesonApp.Properties.Settings.Default.LastTaskId = id;
                    MesonApp.Properties.Settings.Default.Save();
                }
                LogUtil.Shutdown();  // 关闭日志
                if (_trayIcon != null) _trayIcon?.Dispose();
                _mutex?.ReleaseMutex();
                _mutex?.Close();
            }
            catch
            {

            }
            base.OnExit(e);
        }

        private void OnDispatcherUnhandledException(object sender,System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogUtil.Fatal(e.Exception, "UI线程未处理异常");
            //MessageBox.Show($"程序发生未处理异常：{e.Exception.Message}\n\n错误已记录到日志。","错误", MessageBoxButton.OK, MessageBoxImage.Error);
            //e.Handled = true; // 阻止程序崩溃
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            if (ex != null)
            {
                LogUtil.Fatal(ex, $"AppDomain未处理异常 (终止: {e.IsTerminating})");
            }
            else
            {
                LogUtil.Fatal(new Exception("未知异常对象"), $"AppDomain未处理异常 (终止: {e.IsTerminating})");
            }
        }

        private void OnUnobservedTaskException(object? sender,UnobservedTaskExceptionEventArgs e)
        {
            LogUtil.Error(e.Exception, "Task未观察异常");
            e.SetObserved(); // 标记为已处理，防止程序崩溃
        }
    }

}
