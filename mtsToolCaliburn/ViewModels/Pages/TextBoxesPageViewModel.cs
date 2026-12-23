using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using System;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// Basic UI Elements -> TextBoxes 文本输入框组件演示页。
    /// 覆盖：基础输入、水印输入、一键清空、多行文本、数字输入、实时验证、图标/前后缀、带复选框联动、只读与不可用样式。
    /// </summary>
    public class TextBoxesPageViewModel : Screen, IDataErrorInfo
    {
        private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PhoneRegex = new Regex(@"^1[3-9]\d{9}$", RegexOptions.Compiled);

        #region 1. 基础文本 & 水印 & 多行
        private string _basicText = "MTS Industrial Workbench";
        public string BasicText
        {
            get { return _basicText; }
            set { _basicText = value; NotifyOfPropertyChange(() => BasicText); }
        }

        private string _watermarkText = string.Empty;
        public string WatermarkText
        {
            get { return _watermarkText; }
            set { _watermarkText = value; NotifyOfPropertyChange(() => WatermarkText); }
        }

        private string _clearableText = "点击右侧 × 可一键清空";
        public string ClearableText
        {
            get { return _clearableText; }
            set { _clearableText = value; NotifyOfPropertyChange(() => ClearableText); }
        }

        private string _multilineText = "支持自动换行与垂直滚动的多行文本输入框。\r\n适用于工单备注、设备检修记录或 JSON 参数录入。";
        public string MultilineText
        {
            get { return _multilineText; }
            set { _multilineText = value; NotifyOfPropertyChange(() => MultilineText); }
        }
        #endregion

        #region 2. 数字输入框
        private string _integerValue = "1024";
        public string IntegerValue
        {
            get { return _integerValue; }
            set { _integerValue = value; NotifyOfPropertyChange(() => IntegerValue); }
        }

        private string _decimalValue = "24.85";
        public string DecimalValue
        {
            get { return _decimalValue; }
            set { _decimalValue = value; NotifyOfPropertyChange(() => DecimalValue); }
        }

        private string _signedOffsetValue = "-12.5";
        public string SignedOffsetValue
        {
            get { return _signedOffsetValue; }
            set { _signedOffsetValue = value; NotifyOfPropertyChange(() => SignedOffsetValue); }
        }

        private double? _stepperValue = 60;
        public double? StepperValue
        {
            get { return _stepperValue; }
            set { _stepperValue = value; NotifyOfPropertyChange(() => StepperValue); }
        }
        #endregion

        #region 3. 带验证功能的输入框
        private string _requiredUserName = "admin_mts";
        public string RequiredUserName
        {
            get { return _requiredUserName; }
            set
            {
                _requiredUserName = value;
                NotifyOfPropertyChange(() => RequiredUserName);
                NotifyOfPropertyChange(() => UserNameState);
                NotifyOfPropertyChange(() => UserNameHelper);
            }
        }

        public InputValidationState UserNameState
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_requiredUserName) || _requiredUserName.Trim().Length < 3 || _requiredUserName.Trim().Length > 16)
                {
                    return InputValidationState.Error;
                }
                return InputValidationState.Success;
            }
        }

        public string UserNameHelper
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_requiredUserName))
                {
                    return "用户名不能为空";
                }
                if (_requiredUserName.Trim().Length < 3 || _requiredUserName.Trim().Length > 16)
                {
                    return "用户名长度需在 3 ~ 16 个字符之间";
                }
                return "格式校验通过";
            }
        }

        private string _emailAddress = "ops@mts-tool.dev";
        public string EmailAddress
        {
            get { return _emailAddress; }
            set
            {
                _emailAddress = value;
                NotifyOfPropertyChange(() => EmailAddress);
                NotifyOfPropertyChange(() => EmailState);
                NotifyOfPropertyChange(() => EmailHelper);
            }
        }

        public InputValidationState EmailState
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_emailAddress) || !EmailRegex.IsMatch(_emailAddress.Trim()))
                {
                    return InputValidationState.Error;
                }
                return InputValidationState.Success;
            }
        }

        public string EmailHelper
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_emailAddress))
                {
                    return "请输入联系邮箱";
                }
                return EmailRegex.IsMatch(_emailAddress.Trim()) ? "邮箱格式有效" : "邮箱格式不正确，例如 user@domain.com";
            }
        }

        private string _phoneNumber = "1380013800";
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                _phoneNumber = value;
                NotifyOfPropertyChange(() => PhoneNumber);
                NotifyOfPropertyChange(() => PhoneState);
                NotifyOfPropertyChange(() => PhoneHelper);
            }
        }

        public InputValidationState PhoneState
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_phoneNumber))
                {
                    return InputValidationState.None;
                }
                return PhoneRegex.IsMatch(_phoneNumber.Trim()) ? InputValidationState.Success : InputValidationState.Error;
            }
        }

        public string PhoneHelper
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_phoneNumber))
                {
                    return "选填：请输入 11 位中国大陆手机号";
                }
                return PhoneRegex.IsMatch(_phoneNumber.Trim()) ? "手机号格式正确" : "手机号需为 11 位有效号码（当前已输 " + _phoneNumber.Trim().Length + " 位）";
            }
        }

        private string _servicePort = "80";
        public string ServicePort
        {
            get { return _servicePort; }
            set
            {
                _servicePort = value;
                NotifyOfPropertyChange(() => ServicePort);
                NotifyOfPropertyChange(() => PortState);
                NotifyOfPropertyChange(() => PortHelper);
            }
        }

        public InputValidationState PortState
        {
            get
            {
                int port;
                if (!int.TryParse(_servicePort, out port) || port < 1 || port > 65535)
                {
                    return InputValidationState.Error;
                }
                if (port < 1024)
                {
                    return InputValidationState.Warning;
                }
                return InputValidationState.Success;
            }
        }

        public string PortHelper
        {
            get
            {
                int port;
                if (!int.TryParse(_servicePort, out port) || port < 1 || port > 65535)
                {
                    return "端口号必须为 1 ~ 65535 之间的整数";
                }
                if (port < 1024)
                {
                    return "提示：1 ~ 1023 为系统保留端口，建议改用 1024 以上端口";
                }
                return "端口可用（" + port + "）";
            }
        }

        private string _validationSummary = "实时校验已启用：修改任意输入框即可即时看到 Success / Warning / Error 反馈";
        public string ValidationSummary
        {
            get { return _validationSummary; }
            set { _validationSummary = value; NotifyOfPropertyChange(() => ValidationSummary); }
        }

        public void ValidateAll()
        {
            bool ok = UserNameState == InputValidationState.Success
                      && EmailState == InputValidationState.Success
                      && (PhoneState == InputValidationState.Success || PhoneState == InputValidationState.None)
                      && PortState != InputValidationState.Error;

            ValidationSummary = ok
                ? "校验通过！所有必填项和格式规则均符合要求。"
                : "校验未通过：请修正标红字段（例如补全 11 位手机号或检查用户名/邮箱/端口）。";
        }

        public void ResetValidationDemo()
        {
            RequiredUserName = "admin_mts";
            EmailAddress = "ops@mts-tool.dev";
            PhoneNumber = "13800138000";
            ServicePort = "8080";
            ValidationSummary = "已重置为全部通过的示例数据。";
        }

        public string Error { get { return null; } }

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(RequiredUserName))
                {
                    return UserNameState == InputValidationState.Error ? UserNameHelper : null;
                }
                if (columnName == nameof(EmailAddress))
                {
                    return EmailState == InputValidationState.Error ? EmailHelper : null;
                }
                return null;
            }
        }
        #endregion

        #region 4. 带 ICON 图标与前后缀
        private string _iconUserText = "ZhangSan";
        public string IconUserText
        {
            get { return _iconUserText; }
            set { _iconUserText = value; NotifyOfPropertyChange(() => IconUserText); }
        }

        private string _iconSearchText = string.Empty;
        public string IconSearchText
        {
            get { return _iconSearchText; }
            set { _iconSearchText = value; NotifyOfPropertyChange(() => IconSearchText); }
        }

        private string _iconTokenText = "MTS-KEY-2026-9941";
        public string IconTokenText
        {
            get { return _iconTokenText; }
            set { _iconTokenText = value; NotifyOfPropertyChange(() => IconTokenText); }
        }

        private string _addonDomainText = "telemetry";
        public string AddonDomainText
        {
            get { return _addonDomainText; }
            set { _addonDomainText = value; NotifyOfPropertyChange(() => AddonDomainText); }
        }

        private string _addonBudgetText = "12800.00";
        public string AddonBudgetText
        {
            get { return _addonBudgetText; }
            set { _addonBudgetText = value; NotifyOfPropertyChange(() => AddonBudgetText); }
        }
        #endregion

        #region 5. 带复选框的文本输入框
        private bool _enableCustomEndpoint = true;
        public bool EnableCustomEndpoint
        {
            get { return _enableCustomEndpoint; }
            set
            {
                _enableCustomEndpoint = value;
                NotifyOfPropertyChange(() => EnableCustomEndpoint);
                NotifyOfPropertyChange(() => CheckBoxSummary);
            }
        }

        private string _customEndpoint = "https://api.mts-internal.local/v2";
        public string CustomEndpoint
        {
            get { return _customEndpoint; }
            set
            {
                _customEndpoint = value;
                NotifyOfPropertyChange(() => CustomEndpoint);
                NotifyOfPropertyChange(() => CheckBoxSummary);
            }
        }

        private bool _enableProxy = false;
        public bool EnableProxy
        {
            get { return _enableProxy; }
            set
            {
                _enableProxy = value;
                NotifyOfPropertyChange(() => EnableProxy);
                NotifyOfPropertyChange(() => CheckBoxSummary);
            }
        }

        private string _proxyAddress = "127.0.0.1:7890";
        public string ProxyAddress
        {
            get { return _proxyAddress; }
            set
            {
                _proxyAddress = value;
                NotifyOfPropertyChange(() => ProxyAddress);
                NotifyOfPropertyChange(() => CheckBoxSummary);
            }
        }

        private bool _enableAlertThreshold = true;
        public bool EnableAlertThreshold
        {
            get { return _enableAlertThreshold; }
            set
            {
                _enableAlertThreshold = value;
                NotifyOfPropertyChange(() => EnableAlertThreshold);
                NotifyOfPropertyChange(() => CheckBoxSummary);
            }
        }

        private string _alertThreshold = "85";
        public string AlertThreshold
        {
            get { return _alertThreshold; }
            set
            {
                _alertThreshold = value;
                NotifyOfPropertyChange(() => AlertThreshold);
                NotifyOfPropertyChange(() => CheckBoxSummary);
            }
        }

        public string CheckBoxSummary
        {
            get
            {
                return string.Format(
                    "自定义接口：{0}  |  代理：{1}  |  告警阈值：{2}",
                    EnableCustomEndpoint ? CustomEndpoint : "未启用",
                    EnableProxy ? ProxyAddress : "未启用",
                    EnableAlertThreshold ? AlertThreshold + "%" : "未启用");
            }
        }
        #endregion

        #region 6. 只读与不可用样式
        private string _readOnlyCode = "DEV-PLC-2026-00894 (可选中复制，禁止修改)";
        public string ReadOnlyCode
        {
            get { return _readOnlyCode; }
            set { _readOnlyCode = value; NotifyOfPropertyChange(() => ReadOnlyCode); }
        }

        private string _disabledValue = "系统自动分配，当前权限不可编辑";
        public string DisabledValue
        {
            get { return _disabledValue; }
            set { _disabledValue = value; NotifyOfPropertyChange(() => DisabledValue); }
        }

        private string _dynamicDemoText = "切换下方复选框，体验只读 / 禁用态即时变化";
        public string DynamicDemoText
        {
            get { return _dynamicDemoText; }
            set { _dynamicDemoText = value; NotifyOfPropertyChange(() => DynamicDemoText); }
        }

        private bool _isDynamicReadOnly = false;
        public bool IsDynamicReadOnly
        {
            get { return _isDynamicReadOnly; }
            set { _isDynamicReadOnly = value; NotifyOfPropertyChange(() => IsDynamicReadOnly); }
        }

        private bool _isDynamicEnabled = true;
        public bool IsDynamicEnabled
        {
            get { return _isDynamicEnabled; }
            set { _isDynamicEnabled = value; NotifyOfPropertyChange(() => IsDynamicEnabled); }
        }
        #endregion
    }
}
