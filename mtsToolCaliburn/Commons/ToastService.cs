using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 全局 Toast 通知服务（单例）：负责管理全局通知队列、自动消退定时器、位置切换与交互回调。
    /// </summary>
    public class ToastService : PropertyChangedBase, IToastService
    {
        private const int MaxVisibleToasts = 6;
        private readonly Dictionary<Guid, DispatcherTimer> _timers = new Dictionary<Guid, DispatcherTimer>();

        public BindableCollection<ToastMessage> Toasts { get; private set; }

        private ToastPosition _position = ToastPosition.TopRight;
        public ToastPosition Position
        {
            get { return _position; }
            set
            {
                if (_position == value)
                {
                    return;
                }
                _position = value;
                NotifyOfPropertyChange(() => Position);
            }
        }

        public ToastService()
        {
            Toasts = new BindableCollection<ToastMessage>();
        }

        public ToastMessage Success(string message, string title = "操作成功", int durationMs = 3000)
        {
            return Show(message, title, ToastType.Success, ToastStyleVariant.Standard, durationMs);
        }

        public ToastMessage Info(string message, string title = "系统提示", int durationMs = 3000)
        {
            return Show(message, title, ToastType.Info, ToastStyleVariant.Standard, durationMs);
        }

        public ToastMessage Warning(string message, string title = "警告提示", int durationMs = 4000)
        {
            return Show(message, title, ToastType.Warning, ToastStyleVariant.Standard, durationMs);
        }

        public ToastMessage Error(string message, string title = "错误提示", int durationMs = 4500)
        {
            return Show(message, title, ToastType.Error, ToastStyleVariant.Standard, durationMs);
        }

        public ToastMessage Show(
            string message,
            string title = null,
            ToastType type = ToastType.Info,
            ToastStyleVariant variant = ToastStyleVariant.Standard,
            int durationMs = 3200,
            string actionText = null,
            System.Action onAction = null)
        {
            ToastMessage toast = new ToastMessage
            {
                Id = Guid.NewGuid(),
                Title = title,
                Message = message ?? string.Empty,
                Type = type,
                Variant = variant,
                IconKind = ResolveIconKind(type),
                AccentHex = ResolveAccentHex(type),
                FilledBgHex = ResolveFilledBgHex(type),
                DurationMs = variant == ToastStyleVariant.Persistent ? 0 : durationMs,
                ShowCloseButton = variant != ToastStyleVariant.CompactPill,
                ActionText = actionText,
                ActionCallback = onAction,
                Timestamp = DateTime.Now.ToString("HH:mm:ss")
            };

            toast.DismissCommand = new SimpleActionCommand(() => Dismiss(toast));
            toast.ActionCommand = new SimpleActionCommand(() =>
            {
                System.Action callback = toast.ActionCallback;
                Dismiss(toast);
                if (callback != null)
                {
                    callback();
                }
            });

            RunOnUiThread(() =>
            {
                while (Toasts.Count >= MaxVisibleToasts)
                {
                    DismissInternal(Toasts[0]);
                }

                Toasts.Add(toast);

                if (toast.DurationMs > 0)
                {
                    DispatcherTimer timer = new DispatcherTimer
                    {
                        Interval = TimeSpan.FromMilliseconds(toast.DurationMs)
                    };
                    timer.Tick += (s, e) => DismissInternal(toast);
                    _timers[toast.Id] = timer;
                    timer.Start();
                }
            });

            return toast;
        }

        public void Dismiss(ToastMessage toast)
        {
            if (toast == null)
            {
                return;
            }
            RunOnUiThread(() => DismissInternal(toast));
        }

        public void ClearAll()
        {
            RunOnUiThread(() =>
            {
                foreach (DispatcherTimer timer in _timers.Values)
                {
                    timer.Stop();
                }
                _timers.Clear();
                Toasts.Clear();
            });
        }

        private void DismissInternal(ToastMessage toast)
        {
            DispatcherTimer timer;
            if (_timers.TryGetValue(toast.Id, out timer))
            {
                timer.Stop();
                _timers.Remove(toast.Id);
            }
            Toasts.Remove(toast);
        }

        private static void RunOnUiThread(System.Action action)
        {
            Dispatcher dispatcher = Application.Current != null ? Application.Current.Dispatcher : null;
            if (dispatcher == null || dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                dispatcher.BeginInvoke(action);
            }
        }

        private static string ResolveIconKind(ToastType type)
        {
            switch (type)
            {
                case ToastType.Success: return "CheckCircleOutline";
                case ToastType.Warning: return "AlertOutline";
                case ToastType.Error: return "CloseCircleOutline";
                case ToastType.Accent: return "BellRingOutline";
                default: return "InformationOutline";
            }
        }

        private static string ResolveAccentHex(ToastType type)
        {
            switch (type)
            {
                case ToastType.Success: return "#1bcfb4";
                case ToastType.Warning: return "#f59e0b";
                case ToastType.Error: return "#fe7c96";
                case ToastType.Accent: return "#b66dff";
                default: return "#38bdf8";
            }
        }

        private static string ResolveFilledBgHex(ToastType type)
        {
            switch (type)
            {
                case ToastType.Success: return "#10a893";
                case ToastType.Warning: return "#d97706";
                case ToastType.Error: return "#e11d48";
                case ToastType.Accent: return "#7c3aed";
                default: return "#0284c7";
            }
        }

        private sealed class SimpleActionCommand : ICommand
        {
            private readonly System.Action _execute;
            public SimpleActionCommand(System.Action execute) { _execute = execute; }
            public event EventHandler CanExecuteChanged { add { } remove { } }
            public bool CanExecute(object parameter) { return true; }
            public void Execute(object parameter) { if (_execute != null) _execute(); }
        }
    }
}
