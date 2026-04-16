using MesonApp.Services;
using System.Diagnostics;
using System.IO;

namespace MesonApp.Utils
{
    public static class LogUtil
    {
        private static readonly TraceSource _traceSource = new TraceSource("ApplicationLog");


        /// <summary>
        /// 初始化日志系统（可选，可在程序启动时调用）
        /// </summary>
        public static void Initialize()
        {
            // 确保日志目录存在
            string logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            if (!Directory.Exists(logDir))
                Directory.CreateDirectory(logDir);

            string logFile = Path.Combine(logDir, "meson.log");
            var fileListener = new RollingFileTraceListener(logFile);

            _traceSource.Switch.Level = SourceLevels.All;

            // 添加到 TraceSource 的监听器集合
            _traceSource.Listeners.Clear();
            _traceSource.Listeners.Add(fileListener);
            _traceSource.Listeners.Add(new ConsoleTraceListener());

            _traceSource.Listeners.Cast<TraceListener>().ToList().ForEach(l => l.TraceOutputOptions = TraceOptions.DateTime);

            // 设置全局自动刷新（会影响所有监听器）
            Trace.AutoFlush = true;
           

            // 输出启动信息
            Info("==================== 应用程序启动 ====================");
        }

        /// <summary>
        /// 记录调试信息
        /// </summary>
        public static void Debug(string message)
        {
            _traceSource.TraceEvent(TraceEventType.Verbose, 0, message);
        }

        /// <summary>
        /// 记录普通信息
        /// </summary>
        public static void Info(string message)
        {
            _traceSource.TraceEvent(TraceEventType.Information, 0, message);
        }

        /// <summary>
        /// 记录警告信息
        /// </summary>
        public static void Warn(string message)
        {
            _traceSource.TraceEvent(TraceEventType.Warning, 0, message);
        }

        /// <summary>
        /// 记录错误信息（不带异常）
        /// </summary>
        public static void Error(string message)
        {
            _traceSource.TraceEvent(TraceEventType.Error, 0, message);
        }

        /// <summary>
        /// 记录错误信息（带异常）
        /// </summary>
        public static void Error(Exception ex, string? message = null)
        {
            string fullMessage = message == null ? ex.ToString() : $"{message}{Environment.NewLine}{ex}";
            _traceSource.TraceEvent(TraceEventType.Error, 0, fullMessage);
        }

        /// <summary>
        /// 记录致命错误
        /// </summary>
        public static void Fatal(Exception ex, string? message = null)
        {
            string fullMessage = message == null ? ex.ToString() : $"{message}{Environment.NewLine}{ex}";
            _traceSource.TraceEvent(TraceEventType.Critical, 0, fullMessage);
        }

        /// <summary>
        /// 关闭日志（程序退出时调用）
        /// </summary>
        public static void Shutdown()
        {
            Info("==================== 应用程序退出 ====================");
            _traceSource.Flush();
            _traceSource.Close();
        }
    }
}
