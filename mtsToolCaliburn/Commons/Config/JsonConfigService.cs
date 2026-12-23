using mtsToolCaliburn.Commons.Logging;
using mtsToolCaliburn.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;

namespace mtsToolCaliburn.Commons.Config
{
    /// <summary>
    /// 基于本地 JSON 文件（appsettings.json）的配置与用户偏好读写服务。
    /// </summary>
    public class JsonConfigService : IConfigService
    {
        private readonly object _syncRoot = new object();
        private readonly ILogService _logService;

        public string ConfigFilePath { get; private set; }
        public AppSettingsModel Current { get; private set; }

        public JsonConfigService(ILogService logService)
        {
            _logService = logService;
            ConfigFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            Current = Load();
        }

        public AppSettingsModel Load()
        {
            lock (_syncRoot)
            {
                try
                {
                    if (File.Exists(ConfigFilePath))
                    {
                        string json = File.ReadAllText(ConfigFilePath, Encoding.UTF8);
                        AppSettingsModel loaded = JsonConvert.DeserializeObject<AppSettingsModel>(json);
                        if (loaded != null)
                        {
                            Current = loaded;
                            return Current;
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (_logService != null)
                    {
                        _logService.Error("读取 appsettings.json 失败，将回退默认配置。", ex, "Config");
                    }
                }

                Current = new AppSettingsModel();
                SaveInternal();
                return Current;
            }
        }

        public void Save()
        {
            lock (_syncRoot)
            {
                SaveInternal();
            }
        }

        public void UpdateAndSave(Action<AppSettingsModel> updater)
        {
            if (updater == null) return;
            lock (_syncRoot)
            {
                if (Current == null)
                {
                    Current = new AppSettingsModel();
                }
                updater(Current);
                SaveInternal();
            }
        }

        private void SaveInternal()
        {
            try
            {
                string json = JsonConvert.SerializeObject(Current, Formatting.Indented);
                File.WriteAllText(ConfigFilePath, json, new UTF8Encoding(false));
            }
            catch (Exception ex)
            {
                if (_logService != null)
                {
                    _logService.Error("保存 appsettings.json 失败。", ex, "Config");
                }
            }
        }
    }
}
