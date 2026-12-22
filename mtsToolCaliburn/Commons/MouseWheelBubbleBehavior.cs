using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 解决 WPF 嵌套 ScrollViewer（如 DataGrid 内部滚动容器）吞掉鼠标滚轮事件，
    /// 导致外层 MainScrollViewer 无法滚动的问题。
    /// </summary>
    public static class MouseWheelBubbleBehavior
    {
        public static readonly DependencyProperty EnableProperty =
            DependencyProperty.RegisterAttached(
                "Enable",
                typeof(bool),
                typeof(MouseWheelBubbleBehavior),
                new PropertyMetadata(false, OnEnableChanged));

        public static bool GetEnable(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableProperty);
        }

        public static void SetEnable(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableProperty, value);
        }

        private static void OnEnableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ScrollViewer scrollViewer = d as ScrollViewer;
            if (scrollViewer == null)
            {
                return;
            }

            if ((bool)e.NewValue)
            {
                scrollViewer.PreviewMouseWheel += OnPreviewMouseWheel;
            }
            else
            {
                scrollViewer.PreviewMouseWheel -= OnPreviewMouseWheel;
            }
        }

        private static void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            ScrollViewer outer = sender as ScrollViewer;
            if (outer == null || outer.ScrollableHeight <= 0)
            {
                return;
            }

            DependencyObject source = e.OriginalSource as DependencyObject;
            if (source == null)
            {
                return;
            }

            // 查找鼠标位置与外层 ScrollViewer 之间最近的内层 ScrollViewer
            ScrollViewer inner = FindInnerScrollViewer(source, outer);
            if (inner != null && CanScrollInDirection(inner, e.Delta))
            {
                // 内层容器当前方向仍可滚动，交由内层自己处理
                return;
            }

            // 若鼠标位于支持滚轮缩放的图表控件上，不抢占滚轮事件
            if (IsInsideZoomableChart(source, outer))
            {
                return;
            }

            double targetOffset = outer.VerticalOffset - e.Delta;
            if (targetOffset < 0)
            {
                targetOffset = 0;
            }
            else if (targetOffset > outer.ScrollableHeight)
            {
                targetOffset = outer.ScrollableHeight;
            }

            outer.ScrollToVerticalOffset(targetOffset);
            e.Handled = true;
        }

        private static ScrollViewer FindInnerScrollViewer(DependencyObject current, ScrollViewer outer)
        {
            while (current != null && !ReferenceEquals(current, outer))
            {
                ScrollViewer sv = current as ScrollViewer;
                if (sv != null)
                {
                    return sv;
                }

                current = GetParent(current);
            }

            return null;
        }

        private static bool CanScrollInDirection(ScrollViewer sv, int delta)
        {
            if (sv.ScrollableHeight <= 0)
            {
                return false;
            }

            // delta > 0 向上滚；delta < 0 向下滚
            if (delta > 0)
            {
                return sv.VerticalOffset > 0;
            }

            return sv.VerticalOffset < sv.ScrollableHeight;
        }

        private static bool IsInsideZoomableChart(DependencyObject current, ScrollViewer outer)
        {
            while (current != null && !ReferenceEquals(current, outer))
            {
                string typeName = current.GetType().FullName;
                if (typeName != null && (typeName.StartsWith("LiveChartsCore.SkiaSharpView.WPF.CartesianChart")
                    || typeName.StartsWith("LiveChartsCore.SkiaSharpView.WPF.GeoMap")
                    || typeName.StartsWith("GMap.NET.WindowsPresentation.GMapControl")))
                {
                    return true;
                }

                current = GetParent(current);
            }

            return false;
        }

        private static DependencyObject GetParent(DependencyObject obj)
        {
            if (obj is Visual || obj is System.Windows.Media.Media3D.Visual3D)
            {
                return VisualTreeHelper.GetParent(obj);
            }

            return LogicalTreeHelper.GetParent(obj);
        }
    }
}
