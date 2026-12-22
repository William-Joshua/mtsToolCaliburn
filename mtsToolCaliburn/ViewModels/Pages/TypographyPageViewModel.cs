using Caliburn.Micro;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class FontFamilyShowcaseItem
    {
        public string Name { get; }
        public string Usage { get; }
        public FontWeight Weight { get; }
        public string Sample { get; }

        public FontFamilyShowcaseItem(string name, string usage, FontWeight weight, string sample)
        {
            Name = name;
            Usage = usage;
            Weight = weight;
            Sample = sample;
        }
    }

    public class TextColorShowcaseItem
    {
        public string Label { get; }
        public string Hex { get; }
        public string Description { get; }
        public SolidColorBrush Brush { get; }

        public TextColorShowcaseItem(string label, string hex, string description)
        {
            Label = label;
            Hex = hex;
            Description = description;
            Color color = (Color)ColorConverter.ConvertFromString(hex);
            Brush = new SolidColorBrush(color);
            Brush.Freeze();
        }
    }

    /// <summary>
    /// Typography 字体规范页面：展示项目使用的字体族、资源样式、标题层级、字重与语义文字色板。
    /// </summary>
    public class TypographyPageViewModel : Screen
    {
        public ObservableCollection<FontFamilyShowcaseItem> ProjectFonts { get; } = new ObservableCollection<FontFamilyShowcaseItem>();
        public ObservableCollection<TextColorShowcaseItem> TextColors { get; } = new ObservableCollection<TextColorShowcaseItem>();

        public TypographyPageViewModel()
        {
            ProjectFonts.Add(new FontFamilyShowcaseItem(
                "ubuntu-light",
                "副标题、辅助描述文字",
                FontWeights.Light,
                "Aa Bb Cc 0123 — The quick brown fox jumps over the lazy dog."));
            ProjectFonts.Add(new FontFamilyShowcaseItem(
                "ubuntu-regular",
                "正文、导航菜单、表格单元格 (body-text)",
                FontWeights.Normal,
                "Aa Bb Cc 0123 — 后台管理界面标准正文字体示例。"));
            ProjectFonts.Add(new FontFamilyShowcaseItem(
                "ubuntu-medium",
                "卡片标题 (card-title)、页面标题",
                FontWeights.Medium,
                "Aa Bb Cc 0123 — Section & Card Heading Example"));
            ProjectFonts.Add(new FontFamilyShowcaseItem(
                "ubuntu-bold",
                "徽章标签 (Badges)、强调按钮文字",
                FontWeights.Bold,
                "Aa Bb Cc 0123 — PRIMARY / SUCCESS / WARNING"));
            ProjectFonts.Add(new FontFamilyShowcaseItem(
                "Consolas",
                "XAML 代码片段、日志与等宽数据展示",
                FontWeights.Normal,
                "<iconPacks:PackIconMaterial Kind=\"Home\" Foreground=\"#b66dff\" />"));

            TextColors.Add(new TextColorShowcaseItem("Primary", "#b66dff", "品牌主色 / 聚焦高亮 / 链接"));
            TextColors.Add(new TextColorShowcaseItem("Info", "#198ae3", "信息提示 / 次级操作"));
            TextColors.Add(new TextColorShowcaseItem("Success", "#1bcfb4", "成功状态 / Completed / 未执行步骤"));
            TextColors.Add(new TextColorShowcaseItem("Danger", "#fe7c96", "危险操作 / 告警 / Pending"));
            TextColors.Add(new TextColorShowcaseItem("Warning", "#fed713", "警告状态 / 当前步骤高亮"));
            TextColors.Add(new TextColorShowcaseItem("Dark", "#343a40", "主标题与主要正文文字"));
            TextColors.Add(new TextColorShowcaseItem("Secondary", "#6c757d", "辅助说明与次要文字"));
            TextColors.Add(new TextColorShowcaseItem("Description", "#76838f", "card-description 描述文字"));
            TextColors.Add(new TextColorShowcaseItem("Muted / Watermark", "#9c9fa6", "输入框水印与禁用提示"));
        }
    }
}
