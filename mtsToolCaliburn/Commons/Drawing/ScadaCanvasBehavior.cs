using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace mtsToolCaliburn.Commons.Drawing
{
    public interface IScadaDraggableItem
    {
        double X { get; set; }
        double Y { get; set; }
    }

    public interface IScadaCanvasHost
    {
        bool SnapToGrid { get; }
        void OnPaletteItemDropped(object paletteItem, double x, double y);
        void SelectWidget(object widget);
    }

    /// <summary>
    /// 通用 SCADA 组态画板与自由绘图 InkCanvas 附加行为（零代码隐藏）：
    /// 支持左侧元件库拖放、画布内元件自由拖拽与网格吸附、画笔属性绑定以及 PNG 导出。
    /// </summary>
    public static class ScadaCanvasBehavior
    {
        private const double GridSize = 16.0;

        #region 1. 左侧元件库拖拽源 (EnablePaletteDrag)
        public static readonly DependencyProperty EnablePaletteDragProperty =
            DependencyProperty.RegisterAttached(
                "EnablePaletteDrag",
                typeof(bool),
                typeof(ScadaCanvasBehavior),
                new PropertyMetadata(false, OnEnablePaletteDragChanged));

        public static bool GetEnablePaletteDrag(DependencyObject obj) => (bool)obj.GetValue(EnablePaletteDragProperty);
        public static void SetEnablePaletteDrag(DependencyObject obj, bool value) => obj.SetValue(EnablePaletteDragProperty, value);

        private static Point _dragStartPoint;

        private static void OnEnablePaletteDragChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            FrameworkElement fe = d as FrameworkElement;
            if (fe == null) return;

            fe.PreviewMouseLeftButtonDown -= OnPaletteMouseDown;
            fe.MouseMove -= OnPaletteMouseMove;

            if ((bool)e.NewValue)
            {
                fe.PreviewMouseLeftButtonDown += OnPaletteMouseDown;
                fe.MouseMove += OnPaletteMouseMove;
            }
        }

        private static void OnPaletteMouseDown(object sender, MouseButtonEventArgs e)
        {
            _dragStartPoint = e.GetPosition(null);
        }

        private static void OnPaletteMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton != MouseButtonState.Pressed) return;

            Point pos = e.GetPosition(null);
            if (Math.Abs(pos.X - _dragStartPoint.X) < SystemParameters.MinimumHorizontalDragDistance
                && Math.Abs(pos.Y - _dragStartPoint.Y) < SystemParameters.MinimumVerticalDragDistance)
            {
                return;
            }

            FrameworkElement fe = sender as FrameworkElement;
            if (fe != null && fe.DataContext != null)
            {
                DataObject data = new DataObject("ScadaPaletteItem", fe.DataContext);
                DragDrop.DoDragDrop(fe, data, DragDropEffects.Copy);
            }
        }
        #endregion

        #region 2. 画布接收拖放 (DropHost)
        public static readonly DependencyProperty DropHostProperty =
            DependencyProperty.RegisterAttached(
                "DropHost",
                typeof(IScadaCanvasHost),
                typeof(ScadaCanvasBehavior),
                new PropertyMetadata(null, OnDropHostChanged));

        public static IScadaCanvasHost GetDropHost(DependencyObject obj) => (IScadaCanvasHost)obj.GetValue(DropHostProperty);
        public static void SetDropHost(DependencyObject obj, IScadaCanvasHost value) => obj.SetValue(DropHostProperty, value);

        private static void OnDropHostChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            FrameworkElement fe = d as FrameworkElement;
            if (fe == null) return;

            fe.DragOver -= OnCanvasDragOver;
            fe.Drop -= OnCanvasDrop;

            if (e.NewValue is IScadaCanvasHost)
            {
                fe.AllowDrop = true;
                fe.DragOver += OnCanvasDragOver;
                fe.Drop += OnCanvasDrop;
            }
        }

        private static void OnCanvasDragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent("ScadaPaletteItem") ? DragDropEffects.Copy : DragDropEffects.None;
            e.Handled = true;
        }

        private static void OnCanvasDrop(object sender, DragEventArgs e)
        {
            FrameworkElement fe = sender as FrameworkElement;
            IScadaCanvasHost host = GetDropHost(fe);
            if (fe == null || host == null || !e.Data.GetDataPresent("ScadaPaletteItem")) return;

            object paletteItem = e.Data.GetData("ScadaPaletteItem");
            Point pt = e.GetPosition(fe);
            double x = Math.Max(8, pt.X - 60);
            double y = Math.Max(8, pt.Y - 36);
            if (host.SnapToGrid)
            {
                x = Math.Round(x / GridSize) * GridSize;
                y = Math.Round(y / GridSize) * GridSize;
            }

            host.OnPaletteItemDropped(paletteItem, x, y);
            e.Handled = true;
        }
        #endregion

        #region 3. 画布内元件拖拽 (ThumbDragHost)
        public static readonly DependencyProperty ThumbDragHostProperty =
            DependencyProperty.RegisterAttached(
                "ThumbDragHost",
                typeof(IScadaCanvasHost),
                typeof(ScadaCanvasBehavior),
                new PropertyMetadata(null, OnThumbDragHostChanged));

        public static IScadaCanvasHost GetThumbDragHost(DependencyObject obj) => (IScadaCanvasHost)obj.GetValue(ThumbDragHostProperty);
        public static void SetThumbDragHost(DependencyObject obj, IScadaCanvasHost value) => obj.SetValue(ThumbDragHostProperty, value);

        private static void OnThumbDragHostChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Thumb thumb = d as Thumb;
            if (thumb == null) return;

            thumb.DragStarted -= OnThumbDragStarted;
            thumb.DragDelta -= OnThumbDragDelta;
            thumb.DragCompleted -= OnThumbDragCompleted;

            if (e.NewValue is IScadaCanvasHost)
            {
                thumb.DragStarted += OnThumbDragStarted;
                thumb.DragDelta += OnThumbDragDelta;
                thumb.DragCompleted += OnThumbDragCompleted;
            }
        }

        private static void OnThumbDragStarted(object sender, DragStartedEventArgs e)
        {
            Thumb thumb = sender as Thumb;
            IScadaCanvasHost host = GetThumbDragHost(thumb);
            if (thumb != null && host != null)
            {
                host.SelectWidget(thumb.DataContext);
            }
        }

        private static void OnThumbDragDelta(object sender, DragDeltaEventArgs e)
        {
            Thumb thumb = sender as Thumb;
            IScadaDraggableItem item = thumb != null ? thumb.DataContext as IScadaDraggableItem : null;
            if (item == null) return;

            item.X = Math.Max(0, item.X + e.HorizontalChange);
            item.Y = Math.Max(0, item.Y + e.VerticalChange);
        }

        private static void OnThumbDragCompleted(object sender, DragCompletedEventArgs e)
        {
            Thumb thumb = sender as Thumb;
            IScadaCanvasHost host = GetThumbDragHost(thumb);
            IScadaDraggableItem item = thumb != null ? thumb.DataContext as IScadaDraggableItem : null;
            if (host != null && item != null && host.SnapToGrid)
            {
                item.X = Math.Round(item.X / GridSize) * GridSize;
                item.Y = Math.Round(item.Y / GridSize) * GridSize;
            }
        }
        #endregion

        #region 4. InkCanvas 绘图属性绑定与清空/导出
        public static readonly DependencyProperty StrokeColorHexProperty =
            DependencyProperty.RegisterAttached(
                "StrokeColorHex",
                typeof(string),
                typeof(ScadaCanvasBehavior),
                new PropertyMetadata("#00e5ff", OnInkSettingsChanged));

        public static string GetStrokeColorHex(DependencyObject obj) => (string)obj.GetValue(StrokeColorHexProperty);
        public static void SetStrokeColorHex(DependencyObject obj, string value) => obj.SetValue(StrokeColorHexProperty, value);

        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.RegisterAttached(
                "StrokeThickness",
                typeof(double),
                typeof(ScadaCanvasBehavior),
                new PropertyMetadata(3.0, OnInkSettingsChanged));

        public static double GetStrokeThickness(DependencyObject obj) => (double)obj.GetValue(StrokeThicknessProperty);
        public static void SetStrokeThickness(DependencyObject obj, double value) => obj.SetValue(StrokeThicknessProperty, value);

        public static readonly DependencyProperty IsHighlighterProperty =
            DependencyProperty.RegisterAttached(
                "IsHighlighter",
                typeof(bool),
                typeof(ScadaCanvasBehavior),
                new PropertyMetadata(false, OnInkSettingsChanged));

        public static bool GetIsHighlighter(DependencyObject obj) => (bool)obj.GetValue(IsHighlighterProperty);
        public static void SetIsHighlighter(DependencyObject obj, bool value) => obj.SetValue(IsHighlighterProperty, value);

        public static readonly DependencyProperty ClearInkTokenProperty =
            DependencyProperty.RegisterAttached(
                "ClearInkToken",
                typeof(int),
                typeof(ScadaCanvasBehavior),
                new PropertyMetadata(0, OnClearInkTokenChanged));

        public static int GetClearInkToken(DependencyObject obj) => (int)obj.GetValue(ClearInkTokenProperty);
        public static void SetClearInkToken(DependencyObject obj, int value) => obj.SetValue(ClearInkTokenProperty, value);

        private static void OnInkSettingsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            InkCanvas ink = d as InkCanvas;
            if (ink == null) return;

            string hex = GetStrokeColorHex(ink);
            double thickness = GetStrokeThickness(ink);
            bool isHighlighter = GetIsHighlighter(ink);

            Color color = Colors.Cyan;
            try
            {
                color = (Color)ColorConverter.ConvertFromString(hex);
            }
            catch { }

            DrawingAttributes attrs = new DrawingAttributes
            {
                Color = color,
                Width = isHighlighter ? thickness * 3.5 : thickness,
                Height = isHighlighter ? thickness * 3.5 : thickness,
                IsHighlighter = isHighlighter,
                FitToCurve = true
            };
            ink.DefaultDrawingAttributes = attrs;
        }

        private static void OnClearInkTokenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            InkCanvas ink = d as InkCanvas;
            if (ink != null && (int)e.NewValue > 0)
            {
                ink.Strokes.Clear();
            }
        }

        /// <summary>
        /// 将指定画布容器渲染为 PNG 文件（同时包含组态元件与手绘笔迹）。
        /// </summary>
        public static void ExportVisualToPng(FrameworkElement visual, string filePath)
        {
            if (visual == null || string.IsNullOrWhiteSpace(filePath)) return;

            int width = (int)Math.Ceiling(visual.ActualWidth);
            int height = (int)Math.Ceiling(visual.ActualHeight);
            if (width <= 0 || height <= 0) return;

            RenderTargetBitmap rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(visual);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));

            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                encoder.Save(fs);
            }
        }
        #endregion
    }
}
