using Caliburn.Micro;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 基于 MahApps.Metro DialogManager 的弹窗服务实现。
    /// </summary>
    public class MahAppsDialogService : IDialogService
    {
        public async Task ShowMessageAsync(string title, string message, string affirmativeButtonText = "确定")
        {
            MetroWindow window = GetMainMetroWindow();
            if (window == null)
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MetroDialogSettings settings = new MetroDialogSettings
            {
                AffirmativeButtonText = affirmativeButtonText,
                AnimateShow = true,
                AnimateHide = true
            };

            await window.ShowMessageAsync(title, message, MessageDialogStyle.Affirmative, settings);
        }

        public async Task<bool> ShowConfirmAsync(
            string title,
            string message,
            string affirmativeButtonText = "确定",
            string negativeButtonText = "取消")
        {
            MetroWindow window = GetMainMetroWindow();
            if (window == null)
            {
                return MessageBox.Show(message, title, MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK;
            }

            MetroDialogSettings settings = new MetroDialogSettings
            {
                AffirmativeButtonText = affirmativeButtonText,
                NegativeButtonText = negativeButtonText,
                AnimateShow = true,
                AnimateHide = true
            };

            MessageDialogResult result = await window.ShowMessageAsync(
                title,
                message,
                MessageDialogStyle.AffirmativeAndNegative,
                settings);

            return result == MessageDialogResult.Affirmative;
        }

        public async Task<bool> ShowCustomDialogAsync(IDialogAware viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel));
            }

            MetroWindow window = GetMainMetroWindow();
            if (window == null)
            {
                return false;
            }

            UIElement locatedView = ViewLocator.LocateForModel(viewModel, null, null);
            BaseMetroDialog dialog = locatedView as BaseMetroDialog;
            if (dialog == null)
            {
                dialog = new CustomDialog
                {
                    Content = locatedView
                };
            }

            ViewModelBinder.Bind(viewModel, locatedView, null);

            TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
            Action<bool> closeHandler = null;
            closeHandler = async result =>
            {
                viewModel.RequestClose -= closeHandler;
                await window.HideMetroDialogAsync(dialog);
                tcs.TrySetResult(result);
            };

            viewModel.RequestClose += closeHandler;

            MetroDialogSettings settings = new MetroDialogSettings
            {
                AnimateShow = true,
                AnimateHide = true
            };

            await window.ShowMetroDialogAsync(dialog, settings);
            return await tcs.Task;
        }

        private static MetroWindow GetMainMetroWindow()
        {
            return Application.Current != null
                ? Application.Current.MainWindow as MetroWindow
                : null;
        }
    }
}
