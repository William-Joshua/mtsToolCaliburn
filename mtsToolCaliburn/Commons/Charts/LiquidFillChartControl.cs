using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace mtsToolCaliburn.Commons.Charts
{
    /// <summary>
    /// 水波图（Liquid Fill Gauge）控件：支持百分比绑定、自定义波浪色与平滑动态波纹。
    /// </summary>
    public class LiquidFillChartControl : FrameworkElement
    {
        private readonly DispatcherTimer _waveTimer;
        private double _phase;

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                "Value",
                typeof(double),
                typeof(LiquidFillChartControl),
                new FrameworkPropertyMetadata(68.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public static readonly DependencyProperty LabelProperty =
            DependencyProperty.Register(
                "Label",
                typeof(string),
                typeof(LiquidFillChartControl),
                new FrameworkPropertyMetadata("达成率", FrameworkPropertyMetadataOptions.AffectsRender));

        public string Label
        {
            get { return (string)GetValue(LabelProperty); }
            set { SetValue(LabelProperty, value); }
        }

        public static readonly DependencyProperty WaveColorProperty =
            DependencyProperty.Register(
                "WaveColor",
                typeof(Color),
                typeof(LiquidFillChartControl),
                new FrameworkPropertyMetadata((Color)ColorConverter.ConvertFromString("#1bcfb4"), FrameworkPropertyMetadataOptions.AffectsRender));

        public Color WaveColor
        {
            get { return (Color)GetValue(WaveColorProperty); }
            set { SetValue(WaveColorProperty, value); }
        }

        public LiquidFillChartControl()
        {
            _waveTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(45)
            };
            _waveTimer.Tick += OnWaveTick;

            Loaded += (s, e) => _waveTimer.Start();
            Unloaded += (s, e) => _waveTimer.Stop();
        }

        private void OnWaveTick(object sender, EventArgs e)
        {
            _phase += 0.14;
            if (_phase > Math.PI * 200)
            {
                _phase = 0;
            }
            InvalidateVisual();
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 60 || height < 60)
            {
                return;
            }

            double diameter = Math.Min(width, height) - 24;
            double radius = diameter / 2.0;
            double cx = width / 2.0;
            double cy = height / 2.0;
            double clamped = Math.Max(0, Math.Min(100, Value));
            double ratio = clamped / 100.0;

            Color waveColor = WaveColor;
            SolidColorBrush outerRingBrush = new SolidColorBrush(Color.FromArgb(200, waveColor.R, waveColor.G, waveColor.B));
            outerRingBrush.Freeze();
            Pen outerPen = new Pen(outerRingBrush, 4);
            outerPen.Freeze();

            // 外环与底色
            dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(24, waveColor.R, waveColor.G, waveColor.B)), outerPen, new Point(cx, cy), radius, radius);

            // 内圆裁剪
            EllipseGeometry innerClip = new EllipseGeometry(new Point(cx, cy), radius - 6, radius - 6);
            innerClip.Freeze();

            double innerTop = cy - (radius - 6);
            double innerBottom = cy + (radius - 6);
            double innerLeft = cx - (radius - 6);
            double innerRight = cx + (radius - 6);
            double innerHeight = innerBottom - innerTop;
            double baseWaveY = innerBottom - innerHeight * ratio;

            dc.PushClip(innerClip);

            // 背景浅波浪
            DrawWave(dc, innerLeft, innerRight, innerBottom, baseWaveY, _phase + 1.8, 7.5, Color.FromArgb(115, waveColor.R, waveColor.G, waveColor.B));
            // 前景主波浪
            DrawWave(dc, innerLeft, innerRight, innerBottom, baseWaveY + 2, _phase, 9.0, Color.FromArgb(215, waveColor.R, waveColor.G, waveColor.B));

            dc.Pop();

            // 居中文字（根据水位切换白/深色保证可读性）
            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            Brush textBrush = ratio > 0.52 ? Brushes.White : new SolidColorBrush(Color.FromRgb(52, 58, 64));
            Typeface boldType = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);
            Typeface regType = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            FormattedText percentText = new FormattedText(
                string.Format("{0:F0}%", clamped),
                CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight,
                boldType,
                Math.Max(22, diameter * 0.2),
                textBrush,
                dpi);

            FormattedText labelText = new FormattedText(
                Label ?? string.Empty,
                CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight,
                regType,
                12.5,
                ratio > 0.35 ? textBrush : new SolidColorBrush(Color.FromRgb(108, 117, 125)),
                dpi);

            double totalH = percentText.Height + labelText.Height + 2;
            dc.DrawText(percentText, new Point(cx - percentText.Width / 2.0, cy - totalH / 2.0));
            dc.DrawText(labelText, new Point(cx - labelText.Width / 2.0, cy - totalH / 2.0 + percentText.Height + 2));
        }

        private static void DrawWave(
            DrawingContext dc,
            double left,
            double right,
            double bottom,
            double baseY,
            double phase,
            double amplitude,
            Color color)
        {
            double span = right - left;
            StreamGeometry geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                ctx.BeginFigure(new Point(left, bottom), true, true);
                ctx.LineTo(new Point(left, baseY), true, false);

                const int segments = 48;
                for (int i = 0; i <= segments; i++)
                {
                    double t = (double)i / segments;
                    double x = left + t * span;
                    double y = baseY + Math.Sin(t * Math.PI * 2.2 + phase) * amplitude;
                    ctx.LineTo(new Point(x, y), true, false);
                }

                ctx.LineTo(new Point(right, bottom), true, false);
            }
            geo.Freeze();

            SolidColorBrush brush = new SolidColorBrush(color);
            brush.Freeze();
            dc.DrawGeometry(brush, null, geo);
        }
    }
}
