using System;
using System.IO;
using System.Text;

namespace mtsToolCaliburn.Commons.Logging
{
    /// <summary>
    /// 线程安全的本地按天滚动文件日志实现（logs/mts-yyyy-MM-dd.log），
    /// 自动清理过期日志，零外部强依赖，且与 NLog / Serilog 接口风格一致。
    /// </summary>
    public class RollingFileLogService : ILogService
    {
        private readonly object _syncRoot = new object();
        private readonly int _retentionDays;

        public string LogDirectory { get; private set; }

        public string CurrentLogFilePath
        {
            get
            {
                string fileName = "mts-" + DateTime.Now.ToString("yyyy-MM-dd") + ".log";
                return Path.Combine(LogDirectory, fileName);
            }
        }

        public RollingFileLogService()
            : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs"), 14)
        {
        }

        internal RollingFileLogService(string logDirectory, int retentionDays)
        {
            LogDirectory = logDirectory;
            _retentionDays = retentionDays > 0 ? retentionDays : 14;
            EnsureDirectoryAndCleanup();
        }

        public void Debug(string message, string category = null) { Write(LogLevel.Debug, message, null, category); }
        public void Info(string message, string category = null) { Write(LogLevel.Info, message, null, category); }
        public void Warn(string message, string category = null) { Write(LogLevel.Warn, message, null, category); }
        public void Error(string message, Exception exception = null, string category = null) { Write(LogLevel.Error, message, exception, category); }
        public void Fatal(string message, Exception exception = null, string category = null) { Write(LogLevel.Fatal, message, exception, category); }

        private void Write(LogLevel level, string message, Exception exception, string category)
        {
            try
            {
                StringBuilder sb = new StringBuilder(256);
                sb.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"));
                sb.Append(" [").Append(level.ToString().ToUpperInvariant().PadRight(5)).Append("] ");
                if (!string.IsNullOrWhiteSpace(category))
                {
                    sb.Append("[").Append(category).Append("] ");
                }
                sb.Append(message ?? string.Empty);

                if (exception != null)
                {
                    sb.AppendLine();
                    sb.Append(exception.ToString());
                }

                sb.AppendLine();

                lock (_syncRoot)
                {
                    if (!Directory.Exists(LogDirectory))
                    {
                        Directory.CreateDirectory(LogDirectory);
                    }
                    File.AppendAllText(CurrentLogFilePath, sb.ToString(), new UTF8Encoding(false));
                }
            }
            catch
            {
                // 日志写入本身绝不向业务层抛出二次异常
            }
        }

        private void EnsureDirectoryAndCleanup()
        {
            try
            {
                if (!Directory.Exists(LogDirectory))
                {
                    Directory.CreateDirectory(LogDirectory);
                    return;
                }

                DateTime cutoff = DateTime.Now.Date.AddDays(-_retentionDays);
                foreach (string file in Directory.GetFiles(LogDirectory, "mts-*.log"))
                {
                    FileInfo fi = new FileInfo(file);
                    if (fi.LastWriteTime < cutoff)
                    {
                        fi.Delete();
                    }
                }
            }
            catch
            {
                // 清理失败忽略，不影响启动
            }
        }
    }
}
