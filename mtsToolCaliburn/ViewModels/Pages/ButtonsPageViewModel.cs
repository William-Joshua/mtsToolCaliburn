using Caliburn.Micro;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class ButtonsPageViewModel : Screen
    {
        private bool _isPrimarySwitchOn = true;
        public bool IsPrimarySwitchOn
        {
            get { return _isPrimarySwitchOn; }
            set { _isPrimarySwitchOn = value; NotifyOfPropertyChange(() => IsPrimarySwitchOn); NotifyOfPropertyChange(() => ToggleStateSummary); }
        }

        private bool _isSuccessSwitchOn = true;
        public bool IsSuccessSwitchOn
        {
            get { return _isSuccessSwitchOn; }
            set { _isSuccessSwitchOn = value; NotifyOfPropertyChange(() => IsSuccessSwitchOn); NotifyOfPropertyChange(() => ToggleStateSummary); }
        }

        private bool _isWarningSwitchOn = false;
        public bool IsWarningSwitchOn
        {
            get { return _isWarningSwitchOn; }
            set { _isWarningSwitchOn = value; NotifyOfPropertyChange(() => IsWarningSwitchOn); NotifyOfPropertyChange(() => ToggleStateSummary); }
        }

        private bool _isDangerSwitchOn = false;
        public bool IsDangerSwitchOn
        {
            get { return _isDangerSwitchOn; }
            set { _isDangerSwitchOn = value; NotifyOfPropertyChange(() => IsDangerSwitchOn); NotifyOfPropertyChange(() => ToggleStateSummary); }
        }

        private bool _isPlcPowerOn = true;
        public bool IsPlcPowerOn
        {
            get { return _isPlcPowerOn; }
            set { _isPlcPowerOn = value; NotifyOfPropertyChange(() => IsPlcPowerOn); NotifyOfPropertyChange(() => ToggleStateSummary); }
        }

        private bool _isAlarmBuzzerOn = false;
        public bool IsAlarmBuzzerOn
        {
            get { return _isAlarmBuzzerOn; }
            set { _isAlarmBuzzerOn = value; NotifyOfPropertyChange(() => IsAlarmBuzzerOn); NotifyOfPropertyChange(() => ToggleStateSummary); }
        }

        private bool _isMahAppsSwitchOn = true;
        public bool IsMahAppsSwitchOn
        {
            get { return _isMahAppsSwitchOn; }
            set { _isMahAppsSwitchOn = value; NotifyOfPropertyChange(() => IsMahAppsSwitchOn); NotifyOfPropertyChange(() => ToggleStateSummary); }
        }

        private bool _isAutoMode = true;
        public bool IsAutoMode
        {
            get { return _isAutoMode; }
            set { _isAutoMode = value; NotifyOfPropertyChange(() => IsAutoMode); NotifyOfPropertyChange(() => ActiveRunMode); }
        }

        private bool _isManualMode;
        public bool IsManualMode
        {
            get { return _isManualMode; }
            set { _isManualMode = value; NotifyOfPropertyChange(() => IsManualMode); NotifyOfPropertyChange(() => ActiveRunMode); }
        }

        private bool _isMaintainMode;
        public bool IsMaintainMode
        {
            get { return _isMaintainMode; }
            set { _isMaintainMode = value; NotifyOfPropertyChange(() => IsMaintainMode); NotifyOfPropertyChange(() => ActiveRunMode); }
        }

        public string ActiveRunMode
        {
            get
            {
                if (IsManualMode) return "手动模式 (Manual)";
                if (IsMaintainMode) return "检修模式 (Maintenance)";
                return "自动模式 (Auto)";
            }
        }

        public string ToggleStateSummary
        {
            get
            {
                return string.Format(
                    "实时状态：主开关={0} | 自动同步={1} | 节能预警={2} | 急停联锁={3} | PLC供电={4}",
                    IsPrimarySwitchOn ? "ON" : "OFF",
                    IsSuccessSwitchOn ? "ON" : "OFF",
                    IsWarningSwitchOn ? "ON" : "OFF",
                    IsDangerSwitchOn ? "ON" : "OFF",
                    IsPlcPowerOn ? "ON" : "OFF");
            }
        }
    }
}
