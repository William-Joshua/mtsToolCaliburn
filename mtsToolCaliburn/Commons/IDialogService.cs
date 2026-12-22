using System;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 自定义弹窗 ViewModel 约定接口，用于通知弹窗服务关闭弹窗并返回确认/取消结果。
    /// </summary>
    public interface IDialogAware
    {
        event Action<bool> RequestClose;
    }

    /// <summary>
    /// 基于 MahApps.Metro 的统一弹窗服务抽象，供所有 ViewModel 通过 DI 注入调用。
    /// </summary>
    public interface IDialogService
    {
        Task ShowMessageAsync(string title, string message, string affirmativeButtonText = "确定");

        Task<bool> ShowConfirmAsync(
            string title,
            string message,
            string affirmativeButtonText = "确定",
            string negativeButtonText = "取消");

        /// <summary>
        /// 显示自定义弹窗（视图位于 Views/Dialogs/），返回弹窗是否点击确认关闭。
        /// </summary>
        Task<bool> ShowCustomDialogAsync(IDialogAware viewModel);
    }
}
