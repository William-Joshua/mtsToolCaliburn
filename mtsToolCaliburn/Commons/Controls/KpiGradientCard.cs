using MahApps.Metro.IconPacks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace mtsToolCaliburn.Commons.Controls
{
    public enum KpiCardVariant
    {
        Danger,
        Info,
        Success,
        Primary,
        Warning,
        Dark
    }

    /// <summary>
    /// 可复用渐变装饰 KPI 卡片控件（带右侧 circle.svg 纹理、标题、主数值、描述文案、右上角图标及可选扩展内容插槽）。
    /// 样式模板定义于 Views/Templates/CardFontStyleDict.xaml。
    /// </summary>
    public class KpiGradientCard : ContentControl
    {
        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(nameof(Variant), typeof(KpiCardVariant), typeof(KpiGradientCard),
                new PropertyMetadata(KpiCardVariant.Danger, OnVariantChanged));

        public KpiCardVariant Variant
        {
            get { return (KpiCardVariant)GetValue(VariantProperty); }
            set { SetValue(VariantProperty, value); }
        }

        public static readonly DependencyProperty GradientStartProperty =
            DependencyProperty.Register(nameof(GradientStart), typeof(Color), typeof(KpiGradientCard),
                new PropertyMetadata((Color)ColorConverter.ConvertFromString("#ffbf96")));

        public Color GradientStart
        {
            get { return (Color)GetValue(GradientStartProperty); }
            set { SetValue(GradientStartProperty, value); }
        }

        public static readonly DependencyProperty GradientEndProperty =
            DependencyProperty.Register(nameof(GradientEnd), typeof(Color), typeof(KpiGradientCard),
                new PropertyMetadata((Color)ColorConverter.ConvertFromString("#fe7096")));

        public Color GradientEnd
        {
            get { return (Color)GetValue(GradientEndProperty); }
            set { SetValue(GradientEndProperty, value); }
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(KpiGradientCard),
                new PropertyMetadata("Card Title"));

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(string), typeof(KpiGradientCard),
                new PropertyMetadata("0"));

        public string Value
        {
            get { return (string)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public static readonly DependencyProperty SubtitleProperty =
            DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(KpiGradientCard),
                new PropertyMetadata(string.Empty));

        public string Subtitle
        {
            get { return (string)GetValue(SubtitleProperty); }
            set { SetValue(SubtitleProperty, value); }
        }

        public static readonly DependencyProperty IconKindProperty =
            DependencyProperty.Register(nameof(IconKind), typeof(PackIconMaterialKind), typeof(KpiGradientCard),
                new PropertyMetadata(PackIconMaterialKind.ChartLine));

        public PackIconMaterialKind IconKind
        {
            get { return (PackIconMaterialKind)GetValue(IconKindProperty); }
            set { SetValue(IconKindProperty, value); }
        }

        public static readonly DependencyProperty CornerRadiusProperty =
            DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(KpiGradientCard),
                new PropertyMetadata(new CornerRadius(8)));

        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        public static readonly DependencyProperty ShowCircleDecorationProperty =
            DependencyProperty.Register(nameof(ShowCircleDecoration), typeof(bool), typeof(KpiGradientCard),
                new PropertyMetadata(true));

        public bool ShowCircleDecoration
        {
            get { return (bool)GetValue(ShowCircleDecorationProperty); }
            set { SetValue(ShowCircleDecorationProperty, value); }
        }

        private static void OnVariantChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            KpiGradientCard card = d as KpiGradientCard;
            if (card == null) return;

            switch ((KpiCardVariant)e.NewValue)
            {
                case KpiCardVariant.Info:
                    card.GradientStart = (Color)ColorConverter.ConvertFromString("#90caf9");
                    card.GradientEnd = (Color)ColorConverter.ConvertFromString("#047edf");
                    break;
                case KpiCardVariant.Success:
                    card.GradientStart = (Color)ColorConverter.ConvertFromString("#84d9d2");
                    card.GradientEnd = (Color)ColorConverter.ConvertFromString("#07cdae");
                    break;
                case KpiCardVariant.Primary:
                    card.GradientStart = (Color)ColorConverter.ConvertFromString("#da8cff");
                    card.GradientEnd = (Color)ColorConverter.ConvertFromString("#9a55ff");
                    break;
                case KpiCardVariant.Warning:
                    card.GradientStart = (Color)ColorConverter.ConvertFromString("#f6d365");
                    card.GradientEnd = (Color)ColorConverter.ConvertFromString("#f59e0b");
                    break;
                case KpiCardVariant.Dark:
                    card.GradientStart = (Color)ColorConverter.ConvertFromString("#475569");
                    card.GradientEnd = (Color)ColorConverter.ConvertFromString("#1e293b");
                    break;
                default:
                    card.GradientStart = (Color)ColorConverter.ConvertFromString("#ffbf96");
                    card.GradientEnd = (Color)ColorConverter.ConvertFromString("#fe7096");
                    break;
            }
        }
    }
}
