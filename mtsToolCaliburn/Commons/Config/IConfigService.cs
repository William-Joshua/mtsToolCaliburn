using mtsToolCaliburn.Models;

namespace mtsToolCaliburn.Commons.Config
{
    /// <summary>
    /// 本地配置与用户偏好服务接口：统一读写 appsettings.json，避免硬编码环境参数。
    /// </summary>
    public interface IConfigService
    {
        string ConfigFilePath { get; }
        AppSettingsModel Current { get; }

        AppSettingsModel Load();
        void Save();
        void UpdateAndSave(System.Action<AppSettingsModel> updater);
    }
}
