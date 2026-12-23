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
                scrollViewer.ScrollChanged += OnScrollChanged;
            }
            else
            {
                scrollViewer.PreviewMouseWheel -= OnPreviewMouseWheel;
                scrollViewer.ScrollChanged -= OnScrollChanged;
            }
        }

        private static void OnScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (System.Math.Abs(e.VerticalChange) < 0.01 && System.Math.Abs(e.HorizontalChange) < 0.01)
            {
                return;
            }

            ScrollViewer outer = sender as ScrollViewer;
            if (outer != null)
            {
                CloseOpenComboBoxes(outer);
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

            // 鼠标位于 Popup 浮层（如 ComboBox 下拉菜单 / TreeView / 多列表格下拉）内时，不劫持滚轮滚动外层页面
            if (IsInsideDetachedPopup(source, outer))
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

            // 即将滚动页面时，自动关闭当前展开的下拉框，避免 Popup 悬浮停留在原屏幕坐标
            CloseOpenComboBoxes(outer);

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

        private static bool IsInsideDetachedPopup(DependencyObject current, ScrollViewer outer)
        {
            while (current != null)
            {
                if (ReferenceEquals(current, outer))
                {
                    return false;
                }
                if (current is System.Windows.Controls.Primitives.Popup)
                {
                    return true;
                }
                current = GetParent(current);
            }

            // 未能沿视觉树回到 outer，说明事件源位于独立 Popup 浮层内
            return true;
        }

        private static void CloseOpenComboBoxes(DependencyObject parent)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < count; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                ComboBox comboBox = child as ComboBox;
                if (comboBox != null && comboBox.IsDropDownOpen)
                {
                    comboBox.IsDropDownOpen = false;
                }
                CloseOpenComboBoxes(child);
            }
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
                    || typeName.StartsWith("GMap.NET.WindowsPresentation.GMapControl")
                    || typeName.StartsWith("Nodify.NodifyEditor")))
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
