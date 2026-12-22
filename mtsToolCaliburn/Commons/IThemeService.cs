using System;

namespace mtsToolCaliburn.Commons
{
    public enum AppThemeKind
    {
        Purple,
        Industrial
    }

    /// <summary>
    /// 全局主题热切换服务抽象（支持 Purple 浅色紫与 Industrial 偏工业风实时切换）。
    /// </summary>
    public interface IThemeService
    {
        event EventHandler<AppThemeKind> ThemeChanged;

        AppThemeKind CurrentTheme { get; }

        void ApplyTheme(AppThemeKind theme);

        void ToggleTheme();
    }
}
