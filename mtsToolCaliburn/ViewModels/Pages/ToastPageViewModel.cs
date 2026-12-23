using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using System;
using System.Windows;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// Basic UI Elements -> Toast 通知提示组件演示页：
    /// 演示全局 IToastService 的 5 种语义类型、5 种样式变体、4 种弹出位置、自定义调试与 DI 调用代码。
    /// </summary>
    public class ToastPageViewModel : Screen
    {
        private readonly IToastService _toastService;

        public ToastPageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));
            TypeOptions = new BindableCollection<ToastType>
            {
                ToastType.Success,
                ToastType.Info,
                ToastType.Warning,
                ToastType.Error,
                ToastType.Accent
            };
            VariantOptions = new BindableCollection<ToastStyleVariant>
            {
                ToastStyleVariant.Standard,
                ToastStyleVariant.Filled,
                ToastStyleVariant.CompactPill,
                ToastStyleVariant.Actionable,
                ToastStyleVariant.Persistent
            };
        }

        public BindableCollection<ToastType> TypeOptions { get; private set; }
        public BindableCollection<ToastStyleVariant> VariantOptions { get; private set; }

        public string CurrentPositionLabel
        {
            get
            {
                switch (_toastService.Position)
                {
                    case ToastPosition.TopCenter: return "顶部居中 (TopCenter)";
                    case ToastPosition.BottomRight: return "右下角 (BottomRight)";
                    case ToastPosition.BottomCenter: return "底部居中 (BottomCenter)";
                    default: return "右上角 (TopRight)";
                }
            }
        }

        private string _lastActionLog = "点击下方任意按钮体验不同样式的全局 Toast 通知，点击交互式 Toast 按钮可在此查看回调日志。";
        public string LastActionLog
        {
            get { return _lastActionLog; }
            set { _lastActionLog = value; NotifyOfPropertyChange(() => LastActionLog); }
        }

        #region 位置切换与清空
        public void SetPositionTopRight() { UpdatePosition(ToastPosition.TopRight); }
        public void SetPositionTopCenter() { UpdatePosition(ToastPosition.TopCenter); }
        public void SetPositionBottomRight() { UpdatePosition(ToastPosition.BottomRight); }
        public void SetPositionBottomCenter() { UpdatePosition(ToastPosition.BottomCenter); }

        private void UpdatePosition(ToastPosition pos)
        {
            _toastService.Position = pos;
            NotifyOfPropertyChange(() => CurrentPositionLabel);
            _toastService.Show("弹出位置已切换为：" + CurrentPositionLabel, null, ToastType.Accent, ToastStyleVariant.CompactPill, 2200);
        }

        public void ClearAllToasts()
        {
            _toastService.ClearAll();
            LastActionLog = "[" + DateTime.Now.ToString("HH:mm:ss") + "] 已清空当前所有 Toast 通知。";
        }
        #endregion

        #region 1. 标准卡片样式（5 种语义类型）
        public void ShowStandardSuccess()
        {
            _toastService.Success("配置已成功下发至 12 台边缘 PLC 节点。", "下发成功");
        }

        public void ShowStandardInfo()
        {
            _toastService.Info("后台数据同步任务已完成，共增量更新 348 条记录。", "同步通知");
        }

        public void ShowStandardWarning()
        {
            _toastService.Warning("2 号冷却塔温度已达到 82.4℃，接近预警阈值。", "温度预警");
        }

        public void ShowStandardError()
        {
            _toastService.Error("无法连接到 MQTT Broker (10.10.2.18:1883)，正在自动重试。", "连接失败");
        }

        public void ShowStandardAccent()
        {
            _toastService.Show("系统将在今晚 23:00 进行例行固件升级维护。", "维护公告", ToastType.Accent, ToastStyleVariant.Standard, 3800);
        }
        #endregion

        #region 2. 实心高亮样式（Filled）
        public void ShowFilledSuccess()
        {
            _toastService.Show("新版本 v2.4.0 已发布并完成自动化回归测试。", "发布完成", ToastType.Success, ToastStyleVariant.Filled, 3400);
        }

        public void ShowFilledInfo()
        {
            _toastService.Show("已切换至实时高速采样模式（100Hz）。", "采样模式", ToastType.Info, ToastStyleVariant.Filled, 3400);
        }

        public void ShowFilledWarning()
        {
            _toastService.Show("检测到 3 台设备证书将在 7 天内过期，请尽快续期。", "安全提醒", ToastType.Warning, ToastStyleVariant.Filled, 4200);
        }

        public void ShowFilledError()
        {
            _toastService.Show("紧急停机信号已触发！请立即核查 A1 焊装线安全光幕。", "急停告警", ToastType.Error, ToastStyleVariant.Filled, 4800);
        }
        #endregion

        #region 3. 轻提示胶囊 / 交互式按钮 / 常驻告警 / 队列堆叠
        public void ShowCompactPillSuccess()
        {
            _toastService.Show("已保存到本地草稿", null, ToastType.Success, ToastStyleVariant.CompactPill, 2200);
        }

        public void ShowCompactPillInfo()
        {
            _toastService.Show("已复制到剪贴板", null, ToastType.Info, ToastStyleVariant.CompactPill, 2200);
        }

        public void ShowActionableUndo()
        {
            _toastService.Show(
                "工单 #WO-2026-089 已归档移出待办列表。",
                "归档完成",
                ToastType.Info,
                ToastStyleVariant.Actionable,
                6000,
                "撤销",
                () =>
                {
                    LastActionLog = "[" + DateTime.Now.ToString("HH:mm:ss") + "] 用户点击了 Toast「撤销」按钮，工单 #WO-2026-089 已恢复。";
                    _toastService.Show("已撤销归档操作", null, ToastType.Success, ToastStyleVariant.CompactPill, 2400);
                });
        }

        public void ShowActionableRetry()
        {
            _toastService.Show(
                "报表导出超时（30s），可点击右侧立即重试。",
                "导出失败",
                ToastType.Error,
                ToastStyleVariant.Actionable,
                7000,
                "重试",
                () =>
                {
                    LastActionLog = "[" + DateTime.Now.ToString("HH:mm:ss") + "] 用户点击了 Toast「重试」按钮，正在重新导出报表。";
                    _toastService.Success("报表重新导出成功！", "重试完成");
                });
        }

        public void ShowPersistentAlert()
        {
            _toastService.Show(
                "此告警为常驻模式（DurationMs = 0），不会自动消失，需人工确认并点击右上角 × 关闭。",
                "高危常驻告警",
                ToastType.Warning,
                ToastStyleVariant.Persistent,
                0);
        }

        public void ShowBurstStack()
        {
            _toastService.Info("步骤 1/3：正在校验本地配置文件...", "批量任务", 3000);
            _toastService.Warning("步骤 2/3：发现 1 项非关键参数已使用默认值。", "批量任务", 3800);
            _toastService.Success("步骤 3/3：全部节点初始化完成！", "批量任务", 4600);
        }
        #endregion

        #region 4. 自定义 Toast 调试器
        private string _customTitle = "自定义通知标题";
        public string CustomTitle
        {
            get { return _customTitle; }
            set { _customTitle = value; NotifyOfPropertyChange(() => CustomTitle); }
        }

        private string _customMessage = "在这里输入任意内容，选择样式与类型后点击发送即可实时预览。";
        public string CustomMessage
        {
            get { return _customMessage; }
            set { _customMessage = value; NotifyOfPropertyChange(() => CustomMessage); }
        }

        private ToastType _customType = ToastType.Success;
        public ToastType CustomType
        {
            get { return _customType; }
            set { _customType = value; NotifyOfPropertyChange(() => CustomType); }
        }

        private ToastStyleVariant _customVariant = ToastStyleVariant.Standard;
        public ToastStyleVariant CustomVariant
        {
            get { return _customVariant; }
            set { _customVariant = value; NotifyOfPropertyChange(() => CustomVariant); }
        }

        private string _customDurationMs = "3500";
        public string CustomDurationMs
        {
            get { return _customDurationMs; }
            set { _customDurationMs = value; NotifyOfPropertyChange(() => CustomDurationMs); }
        }

        public void SendCustomToast()
        {
            int duration;
            if (!int.TryParse(_customDurationMs, out duration) || duration < 0)
            {
                duration = 3500;
            }

            string actionText = CustomVariant == ToastStyleVariant.Actionable ? "查看" : null;
            System.Action callback = CustomVariant == ToastStyleVariant.Actionable
                ? (System.Action)(() => LastActionLog = "[" + DateTime.Now.ToString("HH:mm:ss") + "] 触发了自定义 Toast 的「查看」回调。")
                : null;

            _toastService.Show(
                CustomMessage,
                CustomVariant == ToastStyleVariant.CompactPill ? null : CustomTitle,
                CustomType,
                CustomVariant,
                duration,
                actionText,
                callback);
        }
        #endregion

        #region 5. 示例代码与一键复制
        public string UsageCode
        {
            get
            {
                return
@"// 1. 在任意 ViewModel 构造函数中注入 IToastService（已全局注册为单例）
private readonly IToastService _toastService;

public MyPageViewModel(IToastService toastService)
{
    _toastService = toastService;
}

// 2. 快捷调用（Standard 卡片）
_toastService.Success(""保存成功！"");
_toastService.Warning(""温度接近阈值"", ""设备预警"");
_toastService.Error(""连接超时"", ""网络错误"");

// 3. 实心高亮 / 轻提示胶囊 / 交互式按钮 / 常驻告警
_toastService.Show(""发布完成"", ""版本更新"", ToastType.Success, ToastStyleVariant.Filled);
_toastService.Show(""已复制到剪贴板"", null, ToastType.Info, ToastStyleVariant.CompactPill, 2000);
_toastService.Show(""工单已归档"", ""提示"", ToastType.Info, ToastStyleVariant.Actionable, 6000, ""撤销"", () => Undo());
_toastService.Show(""需人工确认关闭"", ""常驻告警"", ToastType.Warning, ToastStyleVariant.Persistent, 0);";
            }
        }

        public void CopyUsageCode()
        {
            try
            {
                Clipboard.SetText(UsageCode);
                _toastService.Show("示例代码已复制到剪贴板", null, ToastType.Success, ToastStyleVariant.CompactPill, 2000);
            }
            catch
            {
                _toastService.Warning("剪贴板繁忙，请手动 Ctrl+C 复制。", "复制提示");
            }
        }
        #endregion
    }
}
