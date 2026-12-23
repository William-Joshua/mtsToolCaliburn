using System;
using System.ComponentModel;
using System.Windows;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 全局 Busy Indicator / Loading 遮罩服务接口：
    /// 支持引用计数并发保护（多个异步接口并行调用时，全部结束后才关闭遮罩）。
    /// </summary>
    public interface ILoadingService : INotifyPropertyChanged
    {
        bool IsBusy { get; }
        Visibility OverlayVisibility { get; }
        string Message { get; }

        void Show(string message = "正在处理，请稍候...");
        void Hide();
        IDisposable BeginScope(string message = "正在处理，请稍候...");
    }
}
