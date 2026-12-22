using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace mtsToolCaliburn.Commons.Controls
{
    public enum DataVBorderVariant
    {
        CornerGlow,     // 四角发光 L 型折角框（对标 DataV BorderBox7）
        Chamfered,      // 切角机甲多边形框（对标 DataV BorderBox12）
        TitleFrame,     // 顶部梯形标题栏科技框（对标 DataV BorderBox11）
        SweepLight,     // 动态流光扫描边框（对标 DataV BorderBox8）
        BracketPulse,   // 对称双层括号 + 四角脉冲点（对标 DataV BorderBox1/13）
        CircuitHeader   // 顶部双翼装饰线 + 左对齐标题（电子档案风格）
    }

    /// <summary>
    /// 可复用 DataV 风格科技感边框容器控件（ContentControl）。
    /// 支持 6 种大屏边框特效与动态流光动画，可直接包裹任意业务模块。
    /// </summary>
    public class DataVBorderBox : ContentControl
    {
        private readonly DispatcherTimer _animTimer;
        private double _progress;

        public static readonly DependencyProperty VariantProperty =
            DependencyProperty.Register(
                "Variant",
                typeof(DataVBorderVariant),
                typeof(DataVBorderBox),
                new FrameworkPropertyMetadata(DataVBorderVariant.CornerGlow, FrameworkPropertyMetadataOptions.AffectsRender));

        public DataVBorderVariant Variant
        {
            get { return (DataVBorderVariant)GetValue(VariantProperty); }
            set { SetValue(VariantProperty, value); }
        }

        public static readonly DependencyProperty PrimaryColorProperty =
            DependencyProperty.Register(
                "PrimaryColor",
                typeof(Color),
                typeof(DataVBorderBox),
                new FrameworkPropertyMetadata((Color)ColorConverter.ConvertFromString("#00e5ff"), FrameworkPropertyMetadataOptions.AffectsRender));

        public Color PrimaryColor
        {
            get { return (Color)GetValue(PrimaryColorProperty); }
            set { SetValue(PrimaryColorProperty, value); }
        }

        public static readonly DependencyProperty SecondaryColorProperty =
            DependencyProperty.Register(
                "SecondaryColor",
                typeof(Color),
                typeof(DataVBorderBox),
                new FrameworkPropertyMetadata((Color)ColorConverter.ConvertFromString("#1bcfb4"), FrameworkPropertyMetadataOptions.AffectsRender));

        public Color SecondaryColor
        {
            get { return (Color)GetValue(SecondaryColorProperty); }
            set { SetValue(SecondaryColorProperty, value); }
        }

        public static readonly DependencyProperty BoxBackgroundProperty =
            DependencyProperty.Register(
                "BoxBackground",
                typeof(Brush),
                typeof(DataVBorderBox),
                new FrameworkPropertyMetadata(CreateDefaultBg(), FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush BoxBackground
        {
            get { return (Brush)GetValue(BoxBackgroundProperty); }
            set { SetValue(BoxBackgroundProperty, value); }
        }

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                "Title",
                typeof(string),
                typeof(DataVBorderBox),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender));

        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        public static readonly DependencyProperty CornerSizeProperty =
            DependencyProperty.Register(
                "CornerSize",
                typeof(double),
                typeof(DataVBorderBox),
                new FrameworkPropertyMetadata(14.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public double CornerSize
        {
            get { return (double)GetValue(CornerSizeProperty); }
            set { SetValue(CornerSizeProperty, value); }
        }

        private static Brush CreateDefaultBg()
        {
            return Brushes.Transparent;
        }

        public DataVBorderBox()
        {
            Background = Brushes.Transparent;
            Padding = new Thickness(16);
            HorizontalContentAlignment = HorizontalAlignment.Stretch;
            VerticalContentAlignment = VerticalAlignment.Stretch;
            ClipToBounds = true;

            // WPF 默认 ContentControl 模板不应用 Padding，这里显式绑定 ContentPresenter.Margin = Padding
            ControlTemplate template = new ControlTemplate(typeof(DataVBorderBox));
            FrameworkElementFactory presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            presenter.SetValue(FrameworkElement.MarginProperty, new TemplateBindingExtension(PaddingProperty));
            presenter.SetValue(FrameworkElement.HorizontalAlignmentProperty, new TemplateBindingExtension(HorizontalContentAlignmentProperty));
            presenter.SetValue(FrameworkElement.VerticalAlignmentProperty, new TemplateBindingExtension(VerticalContentAlignmentProperty));
            template.VisualTree = presenter;
            Template = template;

            _animTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(45)
            };
            _animTimer.Tick += OnAnimTick;

            Loaded += (s, e) => UpdateTimerState();
            Unloaded += (s, e) => _animTimer.Stop();
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == VariantProperty)
            {
                UpdateTimerState();
            }
        }

        private void UpdateTimerState()
        {
            bool needsAnim = IsLoaded && (Variant == DataVBorderVariant.SweepLight || Variant == DataVBorderVariant.BracketPulse);
            if (needsAnim && !_animTimer.IsEnabled)
            {
                _animTimer.Start();
            }
            else if (!needsAnim && _animTimer.IsEnabled)
            {
                _animTimer.Stop();
            }
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            _progress += 0.015;
            if (_progress > 1.0)
            {
                _progress -= 1.0;
            }
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            double w = ActualWidth;
            double h = ActualHeight;
            if (w < 40 || h < 30)
            {
                return;
            }

            Color c1 = PrimaryColor;
            Color c2 = SecondaryColor;
            double cs = Math.Min(CornerSize, Math.Min(w, h) * 0.25);

            switch (Variant)
            {
                case DataVBorderVariant.Chamfered:
                    DrawChamfered(dc, w, h, cs, c1, c2);
                    break;
                case DataVBorderVariant.TitleFrame:
                    DrawTitleFrame(dc, w, h, cs, c1, c2);
                    break;
                case DataVBorderVariant.SweepLight:
                    DrawSweepLight(dc, w, h, cs, c1, c2);
                    break;
                case DataVBorderVariant.BracketPulse:
                    DrawBracketPulse(dc, w, h, cs, c1, c2);
                    break;
                case DataVBorderVariant.CircuitHeader:
                    DrawCircuitHeader(dc, w, h, cs, c1, c2);
                    break;
                default:
                    DrawCornerGlow(dc, w, h, cs, c1, c2);
                    break;
            }
        }

        private void DrawCornerGlow(DrawingContext dc, double w, double h, double cs, Color c1, Color c2)
        {
            Pen subtlePen = MakePen(Color.FromArgb(95, c1.R, c1.G, c1.B), 1.0);
            Pen glowPen = MakePen(Color.FromArgb(240, c1.R, c1.G, c1.B), 2.5);
            Pen softHalo = MakePen(Color.FromArgb(70, c1.R, c1.G, c1.B), 5.0);

            dc.DrawRectangle(BoxBackground, subtlePen, new Rect(1, 1, w - 2, h - 2));

            // 四个发光 L 型折角
            DrawCornerL(dc, glowPen, softHalo, 1, 1, cs, 1, 1);
            DrawCornerL(dc, glowPen, softHalo, w - 1, 1, cs, -1, 1);
            DrawCornerL(dc, glowPen, softHalo, 1, h - 1, cs, 1, -1);
            DrawCornerL(dc, glowPen, softHalo, w - 1, h - 1, cs, -1, -1);
        }

        private void DrawChamfered(DrawingContext dc, double w, double h, double cs, Color c1, Color c2)
        {
            StreamGeometry poly = new StreamGeometry();
            using (StreamGeometryContext ctx = poly.Open())
            {
                ctx.BeginFigure(new Point(cs, 1.5), true, true);
                ctx.LineTo(new Point(w - cs, 1.5), true, false);
                ctx.LineTo(new Point(w - 1.5, cs), true, false);
                ctx.LineTo(new Point(w - 1.5, h - cs), true, false);
                ctx.LineTo(new Point(w - cs, h - 1.5), true, false);
                ctx.LineTo(new Point(cs, h - 1.5), true, false);
                ctx.LineTo(new Point(1.5, h - cs), true, false);
                ctx.LineTo(new Point(1.5, cs), true, false);
            }
            poly.Freeze();

            LinearGradientBrush borderBrush = new LinearGradientBrush(c1, c2, new Point(0, 0), new Point(1, 1));
            borderBrush.Freeze();
            Pen pen = new Pen(borderBrush, 1.6);
            pen.Freeze();

            dc.DrawGeometry(BoxBackground, pen, poly);

            // 左上与右下强调斜边
            Pen accentPen = MakePen(c1, 3.0);
            dc.DrawLine(accentPen, new Point(1.5, cs), new Point(cs, 1.5));
            dc.DrawLine(accentPen, new Point(w - cs, h - 1.5), new Point(w - 1.5, h - cs));
        }

        private void DrawTitleFrame(DrawingContext dc, double w, double h, double cs, Color c1, Color c2)
        {
            double topY = 28;
            double tabTopY = 2;

            FormattedText titleFt = null;
            double titleW = Math.Min(220, Math.Max(120, w * 0.4));
            if (!string.IsNullOrWhiteSpace(Title))
            {
                double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
                Typeface tf = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
                titleFt = new FormattedText(Title, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, tf, 13, MakeBrush(c1), dpi)
                {
                    Trimming = TextTrimming.CharacterEllipsis
                };
                double maxTitleW = Math.Max(100, w - cs * 2 - 44);
                titleW = Math.Min(maxTitleW, Math.Max(140, titleFt.Width + 48));
                titleFt.MaxTextWidth = Math.Max(60, titleW - 24);
            }

            double titleLeft = (w - titleW) / 2.0;
            double titleRight = titleLeft + titleW;

            StreamGeometry frame = new StreamGeometry();
            using (StreamGeometryContext ctx = frame.Open())
            {
                ctx.BeginFigure(new Point(cs, topY), true, true);
                ctx.LineTo(new Point(titleLeft - 14, topY), true, false);
                ctx.LineTo(new Point(titleLeft, tabTopY), true, false);
                ctx.LineTo(new Point(titleRight, tabTopY), true, false);
                ctx.LineTo(new Point(titleRight + 14, topY), true, false);
                ctx.LineTo(new Point(w - cs, topY), true, false);
                ctx.LineTo(new Point(w - 1.5, topY + cs), true, false);
                ctx.LineTo(new Point(w - 1.5, h - cs), true, false);
                ctx.LineTo(new Point(w - cs, h - 1.5), true, false);
                ctx.LineTo(new Point(cs, h - 1.5), true, false);
                ctx.LineTo(new Point(1.5, h - cs), true, false);
                ctx.LineTo(new Point(1.5, topY + cs), true, false);
            }
            frame.Freeze();

            dc.DrawGeometry(BoxBackground, MakePen(Color.FromArgb(180, c1.R, c1.G, c1.B), 1.6), frame);

            // 梯形标题底条与文字（高度 26px，宽度随文字自适应）
            StreamGeometry tab = new StreamGeometry();
            using (StreamGeometryContext ctx = tab.Open())
            {
                ctx.BeginFigure(new Point(titleLeft - 10, topY), true, true);
                ctx.LineTo(new Point(titleLeft + 2, tabTopY + 1), true, false);
                ctx.LineTo(new Point(titleRight - 2, tabTopY + 1), true, false);
                ctx.LineTo(new Point(titleRight + 10, topY), true, false);
            }
            tab.Freeze();
            dc.DrawGeometry(MakeBrush(Color.FromArgb(65, c1.R, c1.G, c1.B)), MakePen(c1, 1.5), tab);

            if (titleFt != null)
            {
                double cy = (tabTopY + topY) / 2.0;
                dc.DrawText(titleFt, new Point((w - titleFt.Width) / 2.0, cy - titleFt.Height / 2.0));
            }
        }

        private void DrawSweepLight(DrawingContext dc, double w, double h, double cs, Color c1, Color c2)
        {
            Rect rect = new Rect(2, 2, w - 4, h - 4);
            dc.DrawRectangle(BoxBackground, MakePen(Color.FromArgb(75, c1.R, c1.G, c1.B), 1.2), rect);

            // 计算沿矩形周长移动的流光线段
            double perimeter = 2 * ((w - 4) + (h - 4));
            double headDist = _progress * perimeter;
            double tailLen = Math.Min(120, perimeter * 0.18);

            Point prev = PointOnRect(rect, headDist - tailLen);
            const int steps = 16;
            for (int i = 1; i <= steps; i++)
            {
                double t = (double)i / steps;
                Point curr = PointOnRect(rect, headDist - tailLen + tailLen * t);
                byte alpha = (byte)(t * 245);
                Pen segPen = MakePen(Color.FromArgb(alpha, c2.R, c2.G, c2.B), 1.5 + t * 2.0);
                dc.DrawLine(segPen, prev, curr);
                prev = curr;
            }

            Point head = PointOnRect(rect, headDist);
            dc.DrawEllipse(MakeBrush(Color.FromArgb(120, c2.R, c2.G, c2.B)), null, head, 6, 6);
            dc.DrawEllipse(Brushes.White, null, head, 2.5, 2.5);
        }

        private void DrawBracketPulse(DrawingContext dc, double w, double h, double cs, Color c1, Color c2)
        {
            Rect outer = new Rect(2, 2, w - 4, h - 4);
            dc.DrawRectangle(BoxBackground, MakePen(Color.FromArgb(80, c1.R, c1.G, c1.B), 1.0), outer);

            double pulse = 0.55 + 0.45 * Math.Sin(_progress * Math.PI * 2.0);
            Color dotColor = Color.FromArgb((byte)(150 + pulse * 105), c2.R, c2.G, c2.B);
            Pen bracketPen = MakePen(c1, 2.6);

            // 左右双层括号
            double bLen = Math.Min(22, h * 0.25);
            dc.DrawLine(bracketPen, new Point(2, 2), new Point(2, bLen));
            dc.DrawLine(bracketPen, new Point(2, h - 2), new Point(2, h - bLen));
            dc.DrawLine(bracketPen, new Point(w - 2, 2), new Point(w - 2, bLen));
            dc.DrawLine(bracketPen, new Point(w - 2, h - 2), new Point(w - 2, h - bLen));

            // 顶部/底部装饰短横条
            double barW = Math.Min(48, w * 0.16);
            dc.DrawLine(MakePen(c2, 2.2), new Point(2, 2), new Point(barW, 2));
            dc.DrawLine(MakePen(c2, 2.2), new Point(w - barW, h - 2), new Point(w - 2, h - 2));

            // 四角呼吸脉冲亮点
            Brush dotBrush = MakeBrush(dotColor);
            dc.DrawEllipse(dotBrush, null, new Point(8, 8), 3, 3);
            dc.DrawEllipse(dotBrush, null, new Point(w - 8, 8), 3, 3);
            dc.DrawEllipse(dotBrush, null, new Point(8, h - 8), 3, 3);
            dc.DrawEllipse(dotBrush, null, new Point(w - 8, h - 8), 3, 3);
        }

        private void DrawCircuitHeader(DrawingContext dc, double w, double h, double cs, Color c1, Color c2)
        {
            dc.DrawRectangle(BoxBackground, MakePen(Color.FromArgb(90, c1.R, c1.G, c1.B), 1.0), new Rect(1, 1, w - 2, h - 2));

            double headerHeight = 30;

            // 顶部发光渐变翼线
            LinearGradientBrush wingBrush = new LinearGradientBrush(
                c1,
                Color.FromArgb(0, c1.R, c1.G, c1.B),
                new Point(0, 0.5),
                new Point(1, 0.5));
            wingBrush.Freeze();
            Pen wingPen = new Pen(wingBrush, 2.5);
            wingPen.Freeze();

            dc.DrawLine(wingPen, new Point(1, 1.5), new Point(w * 0.78, 1.5));
            dc.DrawRectangle(MakeBrush(c1), null, new Rect(1, 1, 5, headerHeight - 2));
            dc.DrawRectangle(MakeBrush(c2), null, new Rect(9, 6, 3, headerHeight - 12));

            if (!string.IsNullOrWhiteSpace(Title))
            {
                double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
                Typeface tf = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
                FormattedText ft = new FormattedText(Title, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, tf, 13, MakeBrush(c1), dpi)
                {
                    MaxTextWidth = Math.Max(40, w - 34),
                    Trimming = TextTrimming.CharacterEllipsis
                };
                dc.DrawText(ft, new Point(20, (headerHeight - ft.Height) / 2.0 + 1));

                // 标题区底部分隔线，保证内容不会与标题文字重叠
                Pen dividerPen = MakePen(Color.FromArgb(55, c1.R, c1.G, c1.B), 1.0);
                dc.DrawLine(dividerPen, new Point(1, headerHeight), new Point(w - 1, headerHeight));
            }
        }

        private static void DrawCornerL(DrawingContext dc, Pen pen, Pen halo, double x, double y, double len, int dx, int dy)
        {
            Point origin = new Point(x, y);
            Point hx = new Point(x + dx * len, y);
            Point hy = new Point(x, y + dy * len);
            dc.DrawLine(halo, origin, hx);
            dc.DrawLine(halo, origin, hy);
            dc.DrawLine(pen, origin, hx);
            dc.DrawLine(pen, origin, hy);
        }

        private static Point PointOnRect(Rect rect, double dist)
        {
            double w = rect.Width;
            double h = rect.Height;
            double p = 2 * (w + h);
            double d = dist % p;
            if (d < 0) d += p;

            if (d <= w) return new Point(rect.Left + d, rect.Top);
            d -= w;
            if (d <= h) return new Point(rect.Right, rect.Top + d);
            d -= h;
            if (d <= w) return new Point(rect.Right - d, rect.Bottom);
            d -= w;
            return new Point(rect.Left, rect.Bottom - d);
        }

        private void DrawCenteredText(DrawingContext dc, string text, double cx, double cy, double size, Color color)
        {
            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            Typeface tf = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            FormattedText ft = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, tf, size, MakeBrush(color), dpi);
            dc.DrawText(ft, new Point(cx - ft.Width / 2.0, cy - ft.Height / 2.0));
        }

        private static Pen MakePen(Color color, double thickness)
        {
            Pen pen = new Pen(MakeBrush(color), thickness);
            pen.Freeze();
            return pen;
        }

        private static SolidColorBrush MakeBrush(Color color)
        {
            SolidColorBrush brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
