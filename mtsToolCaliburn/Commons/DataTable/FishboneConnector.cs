using System.Windows;
using System.Windows.Media;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 鱼骨分叉矢量连线控件：根据行层级与兄弟关系绘制像素级清晰的 │、├──、└── 与向下主干线。
    /// </summary>
    public class FishboneConnector : FrameworkElement
    {
        public static readonly DependencyProperty RowProperty =
            DependencyProperty.Register(
                "Row",
                typeof(FishboneFlatRow),
                typeof(FishboneConnector),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public FishboneFlatRow Row
        {
            get { return (FishboneFlatRow)GetValue(RowProperty); }
            set { SetValue(RowProperty, value); }
        }

        public static readonly DependencyProperty IndentWidthProperty =
            DependencyProperty.Register(
                "IndentWidth",
                typeof(double),
                typeof(FishboneConnector),
                new FrameworkPropertyMetadata(26.0, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender));

        public double IndentWidth
        {
            get { return (double)GetValue(IndentWidthProperty); }
            set { SetValue(IndentWidthProperty, value); }
        }

        public static readonly DependencyProperty LineBrushProperty =
            DependencyProperty.Register(
                "LineBrush",
                typeof(Brush),
                typeof(FishboneConnector),
                new FrameworkPropertyMetadata(CreateDefaultBrush(), FrameworkPropertyMetadataOptions.AffectsRender));

        public Brush LineBrush
        {
            get { return (Brush)GetValue(LineBrushProperty); }
            set { SetValue(LineBrushProperty, value); }
        }

        private static Brush CreateDefaultBrush()
        {
            SolidColorBrush brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#cbb4e8"));
            brush.Freeze();
            return brush;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            FishboneFlatRow row = Row;
            if (row == null || row.Level <= 0)
            {
                return new Size(0, 0);
            }

            double width = row.Level * IndentWidth;
            double height = double.IsInfinity(availableSize.Height) ? 44 : availableSize.Height;
            return new Size(width, height);
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            FishboneFlatRow row = Row;
            if (row == null || row.Level <= 0)
            {
                return;
            }

            double w = IndentWidth;
            double h = ActualHeight > 0 ? ActualHeight : 44;
            double midY = Snap(h / 2.0);
            Pen pen = new Pen(LineBrush, 1.5);
            pen.Freeze();

            // 1. 绘制祖先层级竖直主干线 │
            bool[] mask = row.AncestorHasNextSibling;
            for (int i = 0; i < mask.Length && i < row.Level - 1; i++)
            {
                if (mask[i])
                {
                    double x = Snap(i * w + w / 2.0);
                    dc.DrawLine(pen, new Point(x, 0), new Point(x, h));
                }
            }

            // 2. 绘制当前层级的鱼骨分叉 ├── 或 └──
            double branchX = Snap((row.Level - 1) * w + w / 2.0);
            double endX = row.Level * w;

            // 上半段竖线（从行顶连接到水平分叉点）
            dc.DrawLine(pen, new Point(branchX, 0), new Point(branchX, row.IsLastChild ? midY : h));

            // 水平支线（从分叉点向右连接到当前节点箭头/圆点）
            dc.DrawLine(pen, new Point(branchX, midY), new Point(endX, midY));
        }

        private static double Snap(double value)
        {
            return System.Math.Floor(value) + 0.5;
        }
    }
}
