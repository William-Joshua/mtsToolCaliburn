using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace mtsToolCaliburn.Commons.Charts
{
    /// <summary>
    /// 旭日图（Sunburst）层级数据节点。
    /// </summary>
    public class SunburstNode
    {
        public string Label { get; set; }
        public double Value { get; set; }
        public string ColorHex { get; set; }
        public ObservableCollection<SunburstNode> Children { get; set; } = new ObservableCollection<SunburstNode>();

        public SunburstNode()
        {
        }

        public SunburstNode(string label, double value, string colorHex, params SunburstNode[] children)
        {
            Label = label;
            Value = value;
            ColorHex = colorHex;
            if (children != null)
            {
                foreach (SunburstNode child in children)
                {
                    Children.Add(child);
                }
            }
        }

        public double TotalValue
        {
            get
            {
                if (Children != null && Children.Count > 0)
                {
                    return Children.Sum(c => c.TotalValue);
                }
                return Math.Max(0.1, Value);
            }
        }
    }

    /// <summary>
    /// 旭日图（Sunburst Chart）矢量控件：支持多层环形比例展开与自动着色。
    /// </summary>
    public class SunburstChartControl : FrameworkElement
    {
        public static readonly DependencyProperty CenterTitleProperty =
            DependencyProperty.Register(
                "CenterTitle",
                typeof(string),
                typeof(SunburstChartControl),
                new FrameworkPropertyMetadata("总览", FrameworkPropertyMetadataOptions.AffectsRender));

        public string CenterTitle
        {
            get { return (string)GetValue(CenterTitleProperty); }
            set { SetValue(CenterTitleProperty, value); }
        }

        public static readonly DependencyProperty NodesProperty =
            DependencyProperty.Register(
                "Nodes",
                typeof(IEnumerable<SunburstNode>),
                typeof(SunburstChartControl),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public IEnumerable<SunburstNode> Nodes
        {
            get { return (IEnumerable<SunburstNode>)GetValue(NodesProperty); }
            set { SetValue(NodesProperty, value); }
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            List<SunburstNode> nodes = Nodes != null ? Nodes.Where(n => n != null).ToList() : new List<SunburstNode>();
            double width = ActualWidth;
            double height = ActualHeight;
            if (nodes.Count == 0 || width < 80 || height < 80)
            {
                return;
            }

            Point center = new Point(width / 2.0, height / 2.0);
            double maxRadius = Math.Min(width, height) / 2.0 - 14;
            int maxDepth = GetMaxDepth(nodes, 1);
            double innerHole = maxRadius * 0.28;
            double ringThickness = (maxRadius - innerHole) / Math.Max(1, maxDepth);
            double total = nodes.Sum(n => n.TotalValue);
            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;

            Typeface boldType = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            Typeface regType = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            DrawRing(dc, nodes, total, center, innerHole, ringThickness, -90, 360, 0, boldType, regType, dpi);

            // 中心圆文字
            dc.DrawEllipse(Brushes.White, null, center, innerHole - 2, innerHole - 2);
            FormattedText centerText = new FormattedText(
                CenterTitle ?? string.Empty,
                CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight,
                boldType,
                13,
                new SolidColorBrush(Color.FromRgb(52, 58, 64)),
                dpi)
            {
                TextAlignment = TextAlignment.Center,
                MaxTextWidth = innerHole * 1.6
            };
            dc.DrawText(centerText, new Point(center.X - centerText.MaxTextWidth / 2.0, center.Y - centerText.Height / 2.0));
        }

        private static void DrawRing(
            DrawingContext dc,
            IList<SunburstNode> nodes,
            double totalValue,
            Point center,
            double innerR,
            double ringThickness,
            double startAngle,
            double sweepTotal,
            int depth,
            Typeface boldType,
            Typeface regType,
            double dpi)
        {
            if (nodes == null || nodes.Count == 0 || totalValue <= 0)
            {
                return;
            }

            Pen borderPen = new Pen(Brushes.White, 1.8);
            borderPen.Freeze();

            double currentAngle = startAngle;
            double outerR = innerR + ringThickness;

            foreach (SunburstNode node in nodes)
            {
                double val = node.TotalValue;
                double sweep = sweepTotal * (val / totalValue);
                if (sweep < 0.5)
                {
                    continue;
                }

                Color baseColor = ParseColor(node.ColorHex, "#b66dff");
                double alphaFactor = depth == 0 ? 1.0 : (depth == 1 ? 0.78 : 0.58);
                Color fillColor = Color.FromArgb((byte)(255 * alphaFactor), baseColor.R, baseColor.G, baseColor.B);
                SolidColorBrush fillBrush = new SolidColorBrush(fillColor);
                fillBrush.Freeze();

                StreamGeometry arc = BuildArcSegment(center, innerR, outerR, currentAngle, sweep);
                dc.DrawGeometry(fillBrush, borderPen, arc);

                // 当扇形足够宽时绘制居中标签
                if (sweep >= 24 && !string.IsNullOrWhiteSpace(node.Label))
                {
                    double midRad = (currentAngle + sweep / 2.0) * Math.PI / 180.0;
                    double labelR = (innerR + outerR) / 2.0;
                    Point labelPt = new Point(
                        center.X + Math.Cos(midRad) * labelR,
                        center.Y + Math.Sin(midRad) * labelR);

                    FormattedText text = new FormattedText(
                        node.Label,
                        CultureInfo.CurrentUICulture,
                        FlowDirection.LeftToRight,
                        depth == 0 ? boldType : regType,
                        depth == 0 ? 11.5 : 10.5,
                        Brushes.White,
                        dpi);

                    dc.DrawText(text, new Point(labelPt.X - text.Width / 2.0, labelPt.Y - text.Height / 2.0));
                }

                if (node.Children != null && node.Children.Count > 0)
                {
                    DrawRing(dc, node.Children, val, center, outerR, ringThickness, currentAngle, sweep, depth + 1, boldType, regType, dpi);
                }

                currentAngle += sweep;
            }
        }

        private static StreamGeometry BuildArcSegment(Point center, double innerR, double outerR, double startDeg, double sweepDeg)
        {
            double clampedSweep = Math.Min(359.99, sweepDeg);
            double startRad = startDeg * Math.PI / 180.0;
            double endRad = (startDeg + clampedSweep) * Math.PI / 180.0;
            bool isLarge = clampedSweep > 180.0;

            Point p1 = new Point(center.X + Math.Cos(startRad) * outerR, center.Y + Math.Sin(startRad) * outerR);
            Point p2 = new Point(center.X + Math.Cos(endRad) * outerR, center.Y + Math.Sin(endRad) * outerR);
            Point p3 = new Point(center.X + Math.Cos(endRad) * innerR, center.Y + Math.Sin(endRad) * innerR);
            Point p4 = new Point(center.X + Math.Cos(startRad) * innerR, center.Y + Math.Sin(startRad) * innerR);

            StreamGeometry geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                ctx.BeginFigure(p1, true, true);
                ctx.ArcTo(p2, new Size(outerR, outerR), 0, isLarge, SweepDirection.Clockwise, true, false);
                ctx.LineTo(p3, true, false);
                ctx.ArcTo(p4, new Size(innerR, innerR), 0, isLarge, SweepDirection.Counterclockwise, true, false);
            }
            geo.Freeze();
            return geo;
        }

        private static int GetMaxDepth(IList<SunburstNode> nodes, int level)
        {
            int max = level;
            foreach (SunburstNode n in nodes)
            {
                if (n.Children != null && n.Children.Count > 0)
                {
                    int sub = GetMaxDepth(n.Children, level + 1);
                    if (sub > max)
                    {
                        max = sub;
                    }
                }
            }
            return max;
        }

        private static Color ParseColor(string hex, string fallback)
        {
            try
            {
                return (Color)ColorConverter.ConvertFromString(!string.IsNullOrWhiteSpace(hex) ? hex : fallback);
            }
            catch
            {
                return (Color)ColorConverter.ConvertFromString(fallback);
            }
        }
    }
}
