using Caliburn.Micro;
using System;
using System.ComponentModel;
using System.Windows.Input;

namespace mtsToolCaliburn.Commons
{
    public enum ToastType
    {
        Info,
        Success,
        Warning,
        Error,
        Accent
    }

    public enum ToastStyleVariant
    {
        Standard,
        Filled,
        CompactPill,
        Actionable,
        Persistent
    }

    public enum ToastPosition
    {
        TopRight,
        TopCenter,
        BottomRight,
        BottomCenter
    }

    public class ToastMessage : PropertyChangedBase
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public ToastType Type { get; set; }
        public ToastStyleVariant Variant { get; set; }
        public string IconKind { get; set; }
        public string AccentHex { get; set; }
        public string FilledBgHex { get; set; }
        public int DurationMs { get; set; }
        public bool ShowCloseButton { get; set; }
        public string ActionText { get; set; }
        public System.Action ActionCallback { get; set; }
        public string Timestamp { get; set; }

        public ICommand DismissCommand { get; set; }
        public ICommand ActionCommand { get; set; }

        public bool HasTitle { get { return !string.IsNullOrWhiteSpace(Title); } }
        public bool HasAction { get { return !string.IsNullOrWhiteSpace(ActionText); } }
        public bool IsFilled { get { return Variant == ToastStyleVariant.Filled; } }
        public bool IsCompact { get { return Variant == ToastStyleVariant.CompactPill; } }
        public bool IsPersistent { get { return Variant == ToastStyleVariant.Persistent || DurationMs <= 0; } }
    }

    public interface IToastService : INotifyPropertyChanged
    {
        BindableCollection<ToastMessage> Toasts { get; }
        ToastPosition Position { get; set; }

        ToastMessage Show(
            string message,
            string title = null,
            ToastType type = ToastType.Info,
            ToastStyleVariant variant = ToastStyleVariant.Standard,
            int durationMs = 3200,
            string actionText = null,
            System.Action onAction = null);

        ToastMessage Success(string message, string title = "操作成功", int durationMs = 3000);
        ToastMessage Info(string message, string title = "系统提示", int durationMs = 3000);
        ToastMessage Warning(string message, string title = "警告提示", int durationMs = 4000);
        ToastMessage Error(string message, string title = "错误提示", int durationMs = 4500);

        void Dismiss(ToastMessage toast);
        void ClearAll();
    }
}
