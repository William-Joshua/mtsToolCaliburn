using System;

namespace mtsToolCaliburn.Commons.Logging
{
    public enum LogLevel
    {
        Debug = 0,
        Info = 1,
        Warn = 2,
        Error = 3,
        Fatal = 4
    }

    /// <summary>
    /// 统一日志抽象接口：默认由 RollingFileLogService 按天滚动写入本地日志，
    /// 后续可无缝替换为 NLog / Serilog 实现而无需改动业务代码。
    /// </summary>
    public interface ILogService
    {
        string LogDirectory { get; }
        string CurrentLogFilePath { get; }

        void Debug(string message, string category = null);
        void Info(string message, string category = null);
        void Warn(string message, string category = null);
        void Error(string message, Exception exception = null, string category = null);
        void Fatal(string message, Exception exception = null, string category = null);
    }
}
