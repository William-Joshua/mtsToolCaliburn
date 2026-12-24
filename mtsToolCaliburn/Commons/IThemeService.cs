using System;

namespace mtsToolCaliburn.Commons
{
    public enum AppThemeKind
    {
        Purple,
        MetroBlue,
        Industrial
    }

    /// <summary>
    /// 全局主题热切换服务抽象（支持 Purple 浅色紫、MetroBlue 原生蓝白、Industrial 工业风三主题实时切换）。
    /// </summary>
    public interface IThemeService
    {
        event EventHandler<AppThemeKind> ThemeChanged;

        AppThemeKind CurrentTheme { get; }

        void ApplyTheme(AppThemeKind theme);

        void ToggleTheme();
    }
}
