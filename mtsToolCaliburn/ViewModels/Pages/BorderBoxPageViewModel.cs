using Caliburn.Micro;
using System.Windows.Media;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// DataV 风格科技感 BorderBox 组件演示页：支持一键切换主题色板预览全部 6 种特效边框。
    /// </summary>
    public class BorderBoxPageViewModel : Screen
    {
        private Color _primaryColor = (Color)ColorConverter.ConvertFromString("#00e5ff");
        public Color PrimaryColor
        {
            get { return _primaryColor; }
            set { _primaryColor = value; NotifyOfPropertyChange(() => PrimaryColor); }
        }

        private Color _secondaryColor = (Color)ColorConverter.ConvertFromString("#1bcfb4");
        public Color SecondaryColor
        {
            get { return _secondaryColor; }
            set { _secondaryColor = value; NotifyOfPropertyChange(() => SecondaryColor); }
        }

        private string _activeThemeName = "赛博青 (Cyan)";
        public string ActiveThemeName
        {
            get { return _activeThemeName; }
            set { _activeThemeName = value; NotifyOfPropertyChange(() => ActiveThemeName); }
        }

        public void ApplyCyanTheme()
        {
            PrimaryColor = (Color)ColorConverter.ConvertFromString("#00e5ff");
            SecondaryColor = (Color)ColorConverter.ConvertFromString("#1bcfb4");
            ActiveThemeName = "赛博青 (Cyan)";
        }

        public void ApplyPurpleTheme()
        {
            PrimaryColor = (Color)ColorConverter.ConvertFromString("#b66dff");
            SecondaryColor = (Color)ColorConverter.ConvertFromString("#fe7c96");
            ActiveThemeName = "紫罗兰 (Purple)";
        }

        public void ApplyAmberTheme()
        {
            PrimaryColor = (Color)ColorConverter.ConvertFromString("#ffb300");
            SecondaryColor = (Color)ColorConverter.ConvertFromString("#ff5722");
            ActiveThemeName = "警示橙 (Amber)";
        }

        public void ApplyEmeraldTheme()
        {
            PrimaryColor = (Color)ColorConverter.ConvertFromString("#1bcfb4");
            SecondaryColor = (Color)ColorConverter.ConvertFromString("#39ff14");
            ActiveThemeName = "荧光绿 (Emerald)";
        }
    }
}
