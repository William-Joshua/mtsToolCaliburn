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
    /// 鱼骨图大骨分类数据模型（对应斜向主骨与水平子因小骨）。
    /// </summary>
    public class FishboneCategory
    {
        public string Name { get; set; }
        public string ColorHex { get; set; }
        public ObservableCollection<string> Causes { get; set; } = new ObservableCollection<string>();

        public FishboneCategory()
        {
        }

        public FishboneCategory(string name, string colorHex, params string[] causes)
        {
            Name = name;
            ColorHex = colorHex;
            if (causes != null)
            {
                foreach (string c in causes)
                {
                    Causes.Add(c);
                }
            }
        }
    }

    /// <summary>
    /// 经典石川鱼骨图（Ishikawa / Cause-and-Effect Diagram）矢量图表控件。
    /// 用户只需绑定 EffectTitle（鱼头/问题结果）与 Categories（原因大骨与子因集合）即可自动自适应绘制。
    /// </summary>
    public class FishboneDiagramControl : FrameworkElement
    {
        public static readonly DependencyProperty EffectTitleProperty =
            DependencyProperty.Register(
                "EffectTitle",
                typeof(string),
                typeof(FishboneDiagramControl),
                new FrameworkPropertyMetadata("核心问题", FrameworkPropertyMetadataOptions.AffectsRender));

        public string EffectTitle
        {
            get { return (string)GetValue(EffectTitleProperty); }
            set { SetValue(EffectTitleProperty, value); }
        }

        public static readonly DependencyProperty CategoriesProperty =
            DependencyProperty.Register(
                "Categories",
                typeof(IEnumerable<FishboneCategory>),
                typeof(FishboneDiagramControl),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

        public IEnumerable<FishboneCategory> Categories
        {
            get { return (IEnumerable<FishboneCategory>)GetValue(CategoriesProperty); }
            set { SetValue(CategoriesProperty, value); }
        }

        protected override void OnRender(DrawingContext dc)
        {
            base.OnRender(dc);

            double width = ActualWidth;
            double height = ActualHeight;
            if (width < 200 || height < 180)
            {
                return;
            }

            List<FishboneCategory> categories = Categories != null
                ? Categories.Where(c => c != null).ToList()
                : new List<FishboneCategory>();

            double midY = height / 2.0;
            double spineStartX = 28;
            double headWidth = Math.Min(160, Math.Max(110, width * 0.16));
            double headHeight = 58;
            double headX = width - headWidth - 18;
            double spineEndX = headX - 10;

            double dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            Typeface boldTypeface = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            Typeface regularTypeface = new Typeface(new FontFamily("Microsoft YaHei UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            // 1. 绘制鱼脊主干线 + 箭头
            Brush spineBrush = CreateFrozenBrush("#5a4b6b");
            Pen spinePen = new Pen(spineBrush, 3.0);
            spinePen.Freeze();
            dc.DrawLine(spinePen, new Point(spineStartX, midY), new Point(spineEndX, midY));

            StreamGeometry arrow = new StreamGeometry();
            using (StreamGeometryContext ctx = arrow.Open())
            {
                ctx.BeginFigure(new Point(spineEndX + 2, midY), true, true);
                ctx.LineTo(new Point(spineEndX - 10, midY - 6), true, false);
                ctx.LineTo(new Point(spineEndX - 10, midY + 6), true, false);
            }
            arrow.Freeze();
            dc.DrawGeometry(spineBrush, null, arrow);

            // 2. 绘制鱼头（问题结果）
            Rect headRect = new Rect(headX, midY - headHeight / 2.0, headWidth, headHeight);
            LinearGradientBrush headBrush = new LinearGradientBrush(
                (Color)ColorConverter.ConvertFromString("#b66dff"),
                (Color)ColorConverter.ConvertFromString("#8e44ad"),
                new Point(0, 0),
                new Point(1, 1));
            headBrush.Freeze();
            dc.DrawRoundedRectangle(headBrush, null, headRect, 10, 10);

            FormattedText headText = new FormattedText(
                EffectTitle ?? string.Empty,
                CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight,
                boldTypeface,
                14,
                Brushes.White,
                dpi)
            {
                MaxTextWidth = headWidth - 16,
                TextAlignment = TextAlignment.Center
            };
            dc.DrawText(headText, new Point(headX + 8, midY - headText.Height / 2.0));

            if (categories.Count == 0)
            {
                return;
            }

            // 3. 将大骨交替分布于鱼脊上下两侧
            List<FishboneCategory> topCategories = new List<FishboneCategory>();
            List<FishboneCategory> bottomCategories = new List<FishboneCategory>();
            for (int i = 0; i < categories.Count; i++)
            {
                if (i % 2 == 0)
                {
                    topCategories.Add(categories[i]);
                }
                else
                {
                    bottomCategories.Add(categories[i]);
                }
            }

            double ribAreaStart = spineStartX + 100;
            double ribAreaEnd = spineEndX - 24;
            double ribVerticalLength = Math.Max(70, (height / 2.0) - 54);
            double ribSlantX = 48;

            DrawSideRibs(dc, topCategories, true, ribAreaStart, ribAreaEnd, midY, ribVerticalLength, ribSlantX, boldTypeface, regularTypeface, dpi);
            DrawSideRibs(dc, bottomCategories, false, ribAreaStart, ribAreaEnd, midY, ribVerticalLength, ribSlantX, boldTypeface, regularTypeface, dpi);
        }

        private static void DrawSideRibs(
            DrawingContext dc,
            List<FishboneCategory> sideCategories,
            bool isTop,
            double startX,
            double endX,
            double midY,
            double verticalLen,
            double slantX,
            Typeface boldTypeface,
            Typeface regularTypeface,
            double dpi)
        {
            if (sideCategories.Count == 0)
            {
                return;
            }

            int count = sideCategories.Count;
            double step = count == 1 ? 0 : (endX - startX) / (count - 1);

            for (int i = 0; i < count; i++)
            {
                FishboneCategory category = sideCategories[i];
                double anchorX = count == 1 ? (startX + endX) / 2.0 : startX + i * step;
                double tipX = anchorX - slantX;
                double tipY = isTop ? midY - verticalLen : midY + verticalLen;

                Brush ribBrush = CreateFrozenBrush(!string.IsNullOrWhiteSpace(category.ColorHex) ? category.ColorHex : "#b66dff");
                Pen ribPen = new Pen(ribBrush, 2.2);
                ribPen.Freeze();
                Pen twigPen = new Pen(ribBrush, 1.3);
                twigPen.Freeze();

                // 斜向大骨
                dc.DrawLine(ribPen, new Point(tipX, tipY), new Point(anchorX, midY));

                // 大骨分类胶囊标签
                FormattedText catText = new FormattedText(
                    category.Name ?? string.Empty,
                    CultureInfo.CurrentUICulture,
                    FlowDirection.LeftToRight,
                    boldTypeface,
                    12,
                    Brushes.White,
                    dpi);

                double pillW = catText.Width + 20;
                double pillH = 26;
                double pillX = tipX - pillW / 2.0;
                double pillY = isTop ? tipY - pillH - 4 : tipY + 4;
                dc.DrawRoundedRectangle(ribBrush, null, new Rect(pillX, pillY, pillW, pillH), 13, 13);
                dc.DrawText(catText, new Point(pillX + 10, pillY + (pillH - catText.Height) / 2.0));

                // 水平子因小骨
                if (category.Causes != null && category.Causes.Count > 0)
                {
                    int causeCount = category.Causes.Count;
                    for (int j = 0; j < causeCount; j++)
                    {
                        double t = (double)(j + 1) / (causeCount + 1);
                        double bx = tipX + (anchorX - tipX) * t;
                        double by = tipY + (midY - tipY) * t;
                        double twigEndX = bx - 22;

                        dc.DrawLine(twigPen, new Point(twigEndX, by), new Point(bx, by));
                        dc.DrawEllipse(ribBrush, null, new Point(bx, by), 2.5, 2.5);

                        FormattedText causeText = new FormattedText(
                            category.Causes[j] ?? string.Empty,
                            CultureInfo.CurrentUICulture,
                            FlowDirection.LeftToRight,
                            regularTypeface,
                            11.5,
                            CreateFrozenBrush("#343a40"),
                            dpi);

                        dc.DrawText(causeText, new Point(twigEndX - causeText.Width - 6, by - causeText.Height / 2.0));
                    }
                }
            }
        }

        private static SolidColorBrush CreateFrozenBrush(string hex)
        {
            Color color = (Color)ColorConverter.ConvertFromString(hex);
            SolidColorBrush brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
