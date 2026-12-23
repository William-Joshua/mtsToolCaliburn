using Newtonsoft.Json;

namespace mtsToolCaliburn.Models
{
    /// <summary>
    /// 本地应用配置与用户偏好模型（对应 appsettings.json）。
    /// </summary>
    public class AppSettingsModel
    {
        [JsonProperty("apiBaseUrl")]
        public string ApiBaseUrl { get; set; } = "https://api.mts-internal.local/v1";

        [JsonProperty("mqBrokerUrl")]
        public string MqBrokerUrl { get; set; } = "tcp://127.0.0.1:1883";

        [JsonProperty("defaultTheme")]
        public string DefaultTheme { get; set; } = "Purple";

        [JsonProperty("lastLoginUserName")]
        public string LastLoginUserName { get; set; } = "David Greymaax";

        [JsonProperty("windowWidth")]
        public double WindowWidth { get; set; } = 1366;

        [JsonProperty("windowHeight")]
        public double WindowHeight { get; set; } = 820;

        [JsonProperty("windowLeft")]
        public double? WindowLeft { get; set; }

        [JsonProperty("windowTop")]
        public double? WindowTop { get; set; }

        [JsonProperty("isWindowMaximized")]
        public bool IsWindowMaximized { get; set; }

        [JsonProperty("logRetentionDays")]
        public int LogRetentionDays { get; set; } = 14;
    }
}
