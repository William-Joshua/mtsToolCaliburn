using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using System;
using System.Windows;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// Basic UI Elements -> Cards 卡片模板演示页：
    /// 展示 Dashboard 同款 KpiGradientCard（6 种渐变配色 + 代码示例）、主题统计卡、设备状态卡与边框强调卡。
    /// </summary>
    public class CardsPageViewModel : Screen
    {
        private readonly IToastService _toastService;

        public CardsPageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));
        }

        public string KpiCardUsageCode
        {
            get
            {
                return
@"<!-- 引入命名空间：xmlns:ctrl=""clr-namespace:mtsToolCaliburn.Commons.Controls"" -->
<ctrl:KpiGradientCard Variant=""Danger""
                      Title=""Weekly Sales""
                      Value=""$ 15,000""
                      Subtitle=""Increased by 60%""
                      IconKind=""ChartLine""/>

<!-- 支持 6 种预设：Danger / Info / Success / Primary / Warning / Dark -->
<!-- 也可通过 GradientStart / GradientEnd 自定义任意渐变色，并支持内嵌子内容 -->";
            }
        }

        public void CopyKpiCardCode()
        {
            try
            {
                Clipboard.SetText(KpiCardUsageCode);
                _toastService.Show("KpiGradientCard 调用代码已复制", null, ToastType.Success, ToastStyleVariant.CompactPill, 2000);
            }
            catch
            {
                _toastService.Warning("剪贴板繁忙，请手动 Ctrl+C 复制。", "复制提示");
            }
        }

        public void InspectDeviceCard()
        {
            _toastService.Info("已触发设备卡片操作：PLC-S7-1500 运行正常（CPU 负载 28%）。", "卡片交互演示");
        }
    }
}
