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
    /// 圆堆积 / 捆绑图（Circle Packing）节点模型。
    /// </summary>
    public class CirclePackNode
    {
        public string Label { get; set; }
        public double Value { get; set; }
        public string ColorHex { get; set; }
        public ObservableCollection<CirclePackNode> Children { get; set; } = new ObservableCollection<CirclePackNode>();

        public CirclePackNode()
        {
        }

        public CirclePackNode(string label, double value, string colorHex, params CirclePackNode[] children)
        {
            Label = label;
            Value = value;
            ColorHex = colorHex;
            if (children != null)
            {
                foreach (CirclePackNode child in children)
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
    /// CirclePacking 圆堆积/捆绑图控件：自动将分层数据排布为嵌套圆形聚类结构。
    /// </summary>
    public class CirclePackingChartControl : FrameworkElement
    {
        public static readonly DependencyProperty RootNodeProperty =
            DependencyProperty.Register(
                "RootNode",
                typeof(CirclePackNode),
                typeof(CirclePackingChartControl),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public CirclePackNode RootNode
        {
            get { return (CirclePackNode)GetValue(RootNodeProperty); }
            set { SetValue(RootNodeProperty, value); }
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            CirclePackNode root = RootNode;
            double width = ActualWidth;
            double height = ActualHeight;
            if (root == null || width < 80 || height < 80)
            {
                return;
            }

            double outerR = Math.Min(width, height) / 2.0 - 12;
            Point center = new Point(width / 2.0, height / 2.0);
            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;

            Typeface boldType = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            Typeface regType = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            DrawNode(dc, root, center, outerR, 0, boldType, regType, dpi);
        }

        private static void DrawNode(
            DrawingContext dc,
            CirclePackNode node,
            Point center,
            double radius,
            int depth,
            Typeface boldType,
            Typeface regType,
            double dpi)
        {
            if (radius < 6)
            {
                return;
            }

            Color baseColor = ParseColor(node.ColorHex, "#b66dff");
            bool hasChildren = node.Children != null && node.Children.Count > 0;

            byte fillAlpha = hasChildren ? (byte)(depth == 0 ? 28 : 48) : (byte)215;
            SolidColorBrush fillBrush = new SolidColorBrush(Color.FromArgb(fillAlpha, baseColor.R, baseColor.G, baseColor.B));
            fillBrush.Freeze();

            SolidColorBrush strokeBrush = new SolidColorBrush(Color.FromArgb(hasChildren ? (byte)160 : (byte)255, baseColor.R, baseColor.G, baseColor.B));
            strokeBrush.Freeze();
            Pen pen = new Pen(strokeBrush, depth == 0 ? 1.5 : 1.2);
            pen.Freeze();

            dc.DrawEllipse(fillBrush, pen, center, radius, radius);

            if (!hasChildren)
            {
                if (radius >= 18)
                {
                    double fontSize = Math.Max(9.5, Math.Min(13, radius * 0.32));
                    FormattedText label = new FormattedText(
                        node.Label ?? string.Empty,
                        CultureInfo.CurrentUICulture,
                        FlowDirection.LeftToRight,
                        boldType,
                        fontSize,
                        Brushes.White,
                        dpi)
                    {
                        TextAlignment = TextAlignment.Center,
                        MaxTextWidth = radius * 1.7
                    };
                    dc.DrawText(label, new Point(center.X - label.MaxTextWidth / 2.0, center.Y - label.Height / 2.0));
                }
                return;
            }

            // 在父圆内部按面积权重环形排布子圆
            List<CirclePackNode> sorted = node.Children.OrderByDescending(c => c.TotalValue).ToList();
            double total = sorted.Sum(c => c.TotalValue);
            if (total <= 0)
            {
                return;
            }

            if (depth > 0 && radius >= 28 && !string.IsNullOrWhiteSpace(node.Label))
            {
                FormattedText header = new FormattedText(
                    node.Label,
                    CultureInfo.CurrentUICulture,
                    FlowDirection.LeftToRight,
                    regType,
                    11,
                    new SolidColorBrush(Color.FromRgb(73, 80, 87)),
                    dpi);
                dc.DrawText(header, new Point(center.X - header.Width / 2.0, center.Y - radius + 6));
            }

            int count = sorted.Count;
            double usableRadius = radius * (depth == 0 ? 0.88 : 0.84);
            if (count == 1)
            {
                DrawNode(dc, sorted[0], center, usableRadius * 0.78, depth + 1, boldType, regType, dpi);
                return;
            }

            double angle = -Math.PI / 2.0;
            double maxChildR = usableRadius * (count == 2 ? 0.48 : 0.44);

            for (int i = 0; i < count; i++)
            {
                CirclePackNode child = sorted[i];
                double weightRatio = Math.Sqrt(child.TotalValue / total);
                double childR = Math.Max(10, Math.Min(maxChildR, usableRadius * weightRatio * 0.74));
                double ringDist = usableRadius - childR - 4;

                double slice = (Math.PI * 2.0) * (child.TotalValue / total);
                double midAngle = angle + slice / 2.0;
                Point childCenter = new Point(
                    center.X + Math.Cos(midAngle) * ringDist,
                    center.Y + Math.Sin(midAngle) * ringDist);

                DrawNode(dc, child, childCenter, childR, depth + 1, boldType, regType, dpi);
                angle += slice;
            }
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
