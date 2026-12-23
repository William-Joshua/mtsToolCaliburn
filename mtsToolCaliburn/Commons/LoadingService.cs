using Caliburn.Micro;
using System;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 全局 Loading 遮罩服务实现（单例 + 引用计数 + UI 线程安全）。
    /// </summary>
    public class LoadingService : PropertyChangedBase, ILoadingService
    {
        private int _refCount;

        private bool _isBusy;
        public bool IsBusy
        {
            get { return _isBusy; }
            private set
            {
                if (_isBusy == value) return;
                _isBusy = value;
                NotifyOfPropertyChange(() => IsBusy);
                NotifyOfPropertyChange(() => OverlayVisibility);
            }
        }

        public Visibility OverlayVisibility
        {
            get { return IsBusy ? Visibility.Visible : Visibility.Collapsed; }
        }

        private string _message = "正在处理，请稍候...";
        public string Message
        {
            get { return _message; }
            private set
            {
                if (string.Equals(_message, value, StringComparison.Ordinal)) return;
                _message = value;
                NotifyOfPropertyChange(() => Message);
            }
        }

        public void Show(string message = "正在处理，请稍候...")
        {
            int count = Interlocked.Increment(ref _refCount);
            RunOnUiThread(() =>
            {
                if (!string.IsNullOrWhiteSpace(message))
                {
                    Message = message;
                }
                IsBusy = count > 0;
            });
        }

        public void Hide()
        {
            int count = Interlocked.Decrement(ref _refCount);
            if (count < 0)
            {
                Interlocked.Exchange(ref _refCount, 0);
                count = 0;
            }

            RunOnUiThread(() =>
            {
                IsBusy = count > 0;
            });
        }

        public IDisposable BeginScope(string message = "正在处理，请稍候...")
        {
            Show(message);
            return new LoadingScope(this);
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

        private sealed class LoadingScope : IDisposable
        {
            private LoadingService _owner;
            public LoadingScope(LoadingService owner) { _owner = owner; }
            public void Dispose()
            {
                LoadingService owner = Interlocked.Exchange(ref _owner, null);
                if (owner != null)
                {
                    owner.Hide();
                }
            }
        }
    }
}
