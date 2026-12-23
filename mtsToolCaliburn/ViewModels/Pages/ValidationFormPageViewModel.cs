using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Commons.Config;
using mtsToolCaliburn.Commons.Logging;
using mtsToolCaliburn.Commons.Validation;
using System;
using System.Threading.Tasks;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// Forms -> Validation Form（统一表单校验 + 全局 Loading + 本地配置 + 日志与异常兜底综合演示页）：
    /// 继承自 ValidatableScreenBase（INotifyDataErrorInfo），业务表单只需声明式注册校验规则，
    /// 错误即直接在输入框下方高亮提示，无需弹窗打断。
    /// </summary>
    public class ValidationFormPageViewModel : ValidatableScreenBase
    {
        private readonly IConfigService _configService;
        private readonly ILogService _logService;
        private readonly ILoadingService _loadingService;
        private readonly IToastService _toastService;

        private string _apiBaseUrl;
        public string ApiBaseUrl
        {
            get { return _apiBaseUrl; }
            set { SetAndValidate(ref _apiBaseUrl, value); }
        }

        private string _mqBrokerUrl;
        public string MqBrokerUrl
        {
            get { return _mqBrokerUrl; }
            set { SetAndValidate(ref _mqBrokerUrl, value); }
        }

        private string _servicePort = "8080";
        public string ServicePort
        {
            get { return _servicePort; }
            set { SetAndValidate(ref _servicePort, value); }
        }

        private string _alertThreshold = "85.5";
        public string AlertThreshold
        {
            get { return _alertThreshold; }
            set { SetAndValidate(ref _alertThreshold, value); }
        }

        private string _contactEmail = "ops@mts-tool.dev";
        public string ContactEmail
        {
            get { return _contactEmail; }
            set { SetAndValidate(ref _contactEmail, value); }
        }

        public string ConfigFilePath { get { return _configService.ConfigFilePath; } }
        public string CurrentLogFilePath { get { return _logService.CurrentLogFilePath; } }

        public ValidationFormPageViewModel(
            IConfigService configService,
            ILogService logService,
            ILoadingService loadingService,
            IToastService toastService)
        {
            _configService = configService ?? throw new ArgumentNullException(nameof(configService));
            _logService = logService ?? throw new ArgumentNullException(nameof(logService));
            _loadingService = loadingService ?? throw new ArgumentNullException(nameof(loadingService));
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));

            _apiBaseUrl = _configService.Current.ApiBaseUrl;
            _mqBrokerUrl = _configService.Current.MqBrokerUrl;

            // 声明式注册 INotifyDataErrorInfo 校验规则（必填 / 正则 / 数值范围）
            RequireNotEmpty(nameof(ApiBaseUrl), () => ApiBaseUrl, "API 基础地址不能为空");
            MatchRegex(nameof(ApiBaseUrl), () => ApiBaseUrl, @"^https?://.+", "API 地址必须以 http:// 或 https:// 开头");

            RequireNotEmpty(nameof(MqBrokerUrl), () => MqBrokerUrl, "MQ 地址不能为空");
            MatchRegex(nameof(MqBrokerUrl), () => MqBrokerUrl, @"^(tcp|ssl|ws|wss)://.+", "MQ 地址必须以 tcp://、ssl://、ws:// 或 wss:// 开头");

            RangeInt(nameof(ServicePort), () => ServicePort, 1024, 65535, "服务端口必须为 1024 ~ 65535 之间的整数");
            RangeDouble(nameof(AlertThreshold), () => AlertThreshold, 0.0, 120.0, "温度阈值必须在 0.0 ~ 120.0 之间");
            MatchRegex(nameof(ContactEmail), () => ContactEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", "请输入有效的运维联系邮箱");
        }

        public async Task SaveSettingsAsync()
        {
            if (!ValidateAll())
            {
                _toastService.Warning("表单存在未通过校验的字段，请查看输入框下方红色提示。", "校验未通过");
                return;
            }

            using (_loadingService.BeginScope("正在保存配置到 appsettings.json..."))
            {
                await Task.Delay(1200);
                _configService.UpdateAndSave(s =>
                {
                    s.ApiBaseUrl = ApiBaseUrl.Trim();
                    s.MqBrokerUrl = MqBrokerUrl.Trim();
                });
                _logService.Info("用户通过表单更新了 ApiBaseUrl 与 MqBrokerUrl。", "ValidationForm");
            }

            _toastService.Success("本地配置已保存至 appsettings.json 并写入日志。", "保存成功");
        }

        public void FillInvalidSample()
        {
            ApiBaseUrl = "ftp://invalid-url";
            MqBrokerUrl = "";
            ServicePort = "99999";
            AlertThreshold = "250";
            ContactEmail = "not-an-email";
            ValidateAll();
        }

        public void ResetValidSample()
        {
            ApiBaseUrl = _configService.Current.ApiBaseUrl;
            MqBrokerUrl = _configService.Current.MqBrokerUrl;
            ServicePort = "8080";
            AlertThreshold = "85.5";
            ContactEmail = "ops@mts-tool.dev";
            ClearErrors();
            _toastService.Show("已恢复合规配置", null, ToastType.Info, ToastStyleVariant.CompactPill, 1800);
        }

        public async Task TestGlobalLoadingAsync()
        {
            using (_loadingService.BeginScope("正在模拟调用远端 WebAPI（2 秒）..."))
            {
                await Task.Delay(2000);
            }
            _toastService.Success("异步接口模拟请求完成！", "Loading 结束");
        }

        public void WriteTestLog()
        {
            _logService.Info("手动触发测试日志写入：当前 ApiBaseUrl=" + ApiBaseUrl, "Diagnostics");
            _toastService.Show("已写入日志：" + System.IO.Path.GetFileName(CurrentLogFilePath), null, ToastType.Success, ToastStyleVariant.CompactPill, 2200);
        }

        public void TriggerTestUnhandledException()
        {
            throw new InvalidOperationException("这是一条模拟的 UI 线程未处理异常，用于验证全局异常兜底与防闪退机制。");
        }
    }
}
