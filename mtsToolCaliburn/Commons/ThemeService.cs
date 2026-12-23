using ControlzEx.Theming;
using mtsToolCaliburn.Commons.Config;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 基于 ControlzEx ThemeManager + 自定义语义资源字典的运行时主题热切换实现，
    /// 切换主题时自动将偏好持久化至 appsettings.json。
    /// </summary>
    public class ThemeService : IThemeService
    {
        private const string PurpleDictUri = "pack://application:,,,/Views/Themes/PurpleThemeDict.xaml";
        private const string IndustrialDictUri = "pack://application:,,,/Views/Themes/IndustrialThemeDict.xaml";

        private readonly IConfigService _configService;

        public event EventHandler<AppThemeKind> ThemeChanged;

        public AppThemeKind CurrentTheme { get; private set; } = AppThemeKind.Purple;

        public ThemeService(IConfigService configService)
        {
            _configService = configService;
        }

        public void ApplyTheme(AppThemeKind theme)
        {
            if (Application.Current == null)
            {
                CurrentTheme = theme;
                return;
            }

            // 1. 切换 MahApps.Metro 内置主题（Light.Purple <-> Dark.Amber）
            string mahAppsTheme = theme == AppThemeKind.Industrial ? "Dark.Amber" : "Light.Purple";
            ThemeManager.Current.ChangeTheme(Application.Current, mahAppsTheme);

            // 2. 热替换项目自定义语义颜色字典
            string targetUri = theme == AppThemeKind.Industrial ? IndustrialDictUri : PurpleDictUri;
            Collection<ResourceDictionary> merged = Application.Current.Resources.MergedDictionaries;

            ResourceDictionary existing = merged.FirstOrDefault(d =>
                d.Source != null && d.Source.OriginalString.IndexOf("Views/Themes/", StringComparison.OrdinalIgnoreCase) >= 0);

            ResourceDictionary nextDict = new ResourceDictionary
            {
                Source = new Uri(targetUri, UriKind.Absolute)
            };

            if (existing != null)
            {
                int index = merged.IndexOf(existing);
                merged[index] = nextDict;
            }
            else
            {
                merged.Add(nextDict);
            }

            CurrentTheme = theme;

            if (_configService != null)
            {
                _configService.UpdateAndSave(s => s.DefaultTheme = theme.ToString());
            }

            EventHandler<AppThemeKind> handler = ThemeChanged;
            if (handler != null)
            {
                handler(this, theme);
            }
        }

        public void ToggleTheme()
        {
            ApplyTheme(CurrentTheme == AppThemeKind.Purple ? AppThemeKind.Industrial : AppThemeKind.Purple);
        }
    }
}
