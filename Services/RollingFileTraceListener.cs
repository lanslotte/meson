using System.Diagnostics;
using System.IO;

namespace MesonApp.Services
{
    public class RollingFileTraceListener : TextWriterTraceListener
    {
        private readonly string _baseFileName;
        private string _currentFileName;
        private DateTime _currentDate;

        public RollingFileTraceListener(string fileName) : base(GetCurrentFileName(fileName))
        {
            _baseFileName = fileName;
            _currentFileName = base.Writer?.GetType() == typeof(StreamWriter)
                ? ((FileStream)((StreamWriter)base.Writer).BaseStream).Name
                : fileName;
            _currentDate = DateTime.Today;
        }
         public override void TraceEvent(TraceEventCache? eventCache, string source, TraceEventType eventType, int id, string? message)
        {
            // 检查是否需要切换日志文件（跨天了）
            if (DateTime.Today > _currentDate)
            {
                CloseCurrentFile();
                string newFileName = GetCurrentFileName(_baseFileName);
                _currentFileName = newFileName;
                _currentDate = DateTime.Today;
                // 重新打开文件
                base.Writer?.Close();
                base.Writer = new StreamWriter(newFileName, true) { AutoFlush = true };
            }

            // 格式化日志内容，包含时间戳和事件类型
            string formattedMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | {eventType,-7} | {message}";
            if (eventCache != null && (this.TraceOutputOptions & TraceOptions.Callstack) != 0)
            {
                formattedMessage += Environment.NewLine + eventCache.Callstack;
            }

            base.WriteLine(formattedMessage);
        }

        private void CloseCurrentFile()
        {
            if (base.Writer != null)
            {
                base.Flush();
                base.Writer.Close();
                base.Writer = null;
            }
        }

        private static string GetCurrentFileName(string baseFileName)
        {
            string? directory = Path.GetDirectoryName(baseFileName);
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(baseFileName);
            string extension = Path.GetExtension(baseFileName);
            string datePart = DateTime.Now.ToString("yyyy-MM-dd");
            string fileName = $"{fileNameWithoutExt}_{datePart}{extension}";

            if (!string.IsNullOrEmpty(directory))
                return Path.Combine(directory, fileName);
            else
                return fileName;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CloseCurrentFile();
            }
            base.Dispose(disposing);
        }
    }
}
