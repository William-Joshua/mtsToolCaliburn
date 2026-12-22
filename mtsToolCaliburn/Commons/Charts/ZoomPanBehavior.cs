using System;
using System.Windows;
using System.Windows.Input;

namespace mtsToolCaliburn.Commons.Charts
{
    /// <summary>
    /// 通用缩放平移（Scope Zoom &amp; Pan）附加行为：
    /// 支持鼠标滚轮放大/缩小与左键拖拽平移，并双向同步至 ViewModel 的 Scale / OffsetX / OffsetY。
    /// </summary>
    public static class ZoomPanBehavior
    {
        private static Point _dragStart;
        private static double _startOffsetX;
        private static double _startOffsetY;
        private static bool _isDragging;

        public static readonly DependencyProperty EnableProperty =
            DependencyProperty.RegisterAttached(
                "Enable",
                typeof(bool),
                typeof(ZoomPanBehavior),
                new PropertyMetadata(false, OnEnableChanged));

        public static bool GetEnable(DependencyObject obj) { return (bool)obj.GetValue(EnableProperty); }
        public static void SetEnable(DependencyObject obj, bool value) { obj.SetValue(EnableProperty, value); }

        public static readonly DependencyProperty ScaleProperty =
            DependencyProperty.RegisterAttached(
                "Scale",
                typeof(double),
                typeof(ZoomPanBehavior),
                new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static double GetScale(DependencyObject obj) { return (double)obj.GetValue(ScaleProperty); }
        public static void SetScale(DependencyObject obj, double value) { obj.SetValue(ScaleProperty, value); }

        public static readonly DependencyProperty OffsetXProperty =
            DependencyProperty.RegisterAttached(
                "OffsetX",
                typeof(double),
                typeof(ZoomPanBehavior),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static double GetOffsetX(DependencyObject obj) { return (double)obj.GetValue(OffsetXProperty); }
        public static void SetOffsetX(DependencyObject obj, double value) { obj.SetValue(OffsetXProperty, value); }

        public static readonly DependencyProperty OffsetYProperty =
            DependencyProperty.RegisterAttached(
                "OffsetY",
                typeof(double),
                typeof(ZoomPanBehavior),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static double GetOffsetY(DependencyObject obj) { return (double)obj.GetValue(OffsetYProperty); }
        public static void SetOffsetY(DependencyObject obj, double value) { obj.SetValue(OffsetYProperty, value); }

        public static readonly DependencyProperty IsPinModeProperty =
            DependencyProperty.RegisterAttached(
                "IsPinMode",
                typeof(bool),
                typeof(ZoomPanBehavior),
                new PropertyMetadata(false));

        public static bool GetIsPinMode(DependencyObject obj) { return (bool)obj.GetValue(IsPinModeProperty); }
        public static void SetIsPinMode(DependencyObject obj, bool value) { obj.SetValue(IsPinModeProperty, value); }

        public static readonly DependencyProperty PinCommandProperty =
            DependencyProperty.RegisterAttached(
                "PinCommand",
                typeof(ICommand),
                typeof(ZoomPanBehavior),
                new PropertyMetadata(null));

        public static ICommand GetPinCommand(DependencyObject obj) { return (ICommand)obj.GetValue(PinCommandProperty); }
        public static void SetPinCommand(DependencyObject obj, ICommand value) { obj.SetValue(PinCommandProperty, value); }

        private static void OnEnableChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            FrameworkElement element = d as FrameworkElement;
            if (element == null)
            {
                return;
            }

            if ((bool)e.NewValue)
            {
                element.PreviewMouseWheel += OnPreviewMouseWheel;
                element.MouseLeftButtonDown += OnMouseLeftButtonDown;
                element.MouseMove += OnMouseMove;
                element.MouseLeftButtonUp += OnMouseLeftButtonUp;
            }
            else
            {
                element.PreviewMouseWheel -= OnPreviewMouseWheel;
                element.MouseLeftButtonDown -= OnMouseLeftButtonDown;
                element.MouseMove -= OnMouseMove;
                element.MouseLeftButtonUp -= OnMouseLeftButtonUp;
            }
        }

        private static void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            FrameworkElement element = sender as FrameworkElement;
            if (element == null)
            {
                return;
            }

            double current = GetScale(element);
            double factor = e.Delta > 0 ? 1.15 : 1.0 / 1.15;
            double next = Math.Max(0.6, Math.Min(5.0, current * factor));
            SetScale(element, Math.Round(next, 2));
            e.Handled = true;
        }

        private static void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            FrameworkElement element = sender as FrameworkElement;
            if (element == null)
            {
                return;
            }

            // 标记模式下：单击直接反算未缩放坐标并触发打点命令
            if (GetIsPinMode(element))
            {
                ICommand pinCommand = GetPinCommand(element);
                if (pinCommand != null)
                {
                    Point clickPos = e.GetPosition(element);
                    double scale = GetScale(element);
                    double offsetX = GetOffsetX(element);
                    double offsetY = GetOffsetY(element);
                    double cx = element.ActualWidth / 2.0;
                    double cy = element.ActualHeight / 2.0;

                    double mapX = ((clickPos.X - offsetX) - cx) / scale + cx;
                    double mapY = ((clickPos.Y - offsetY) - cy) / scale + cy;

                    Point mapPoint = new Point(mapX, mapY);
                    if (pinCommand.CanExecute(mapPoint))
                    {
                        pinCommand.Execute(mapPoint);
                    }
                    e.Handled = true;
                }
                return;
            }

            _isDragging = true;
            _dragStart = e.GetPosition(element);
            _startOffsetX = GetOffsetX(element);
            _startOffsetY = GetOffsetY(element);
            element.CaptureMouse();
            element.Cursor = Cursors.SizeAll;
        }

        private static void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging)
            {
                return;
            }

            FrameworkElement element = sender as FrameworkElement;
            if (element == null)
            {
                return;
            }

            Point current = e.GetPosition(element);
            SetOffsetX(element, _startOffsetX + (current.X - _dragStart.X));
            SetOffsetY(element, _startOffsetY + (current.Y - _dragStart.Y));
        }

        private static void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDragging)
            {
                return;
            }

            _isDragging = false;
            FrameworkElement element = sender as FrameworkElement;
            if (element != null)
            {
                element.ReleaseMouseCapture();
                element.Cursor = Cursors.Hand;
            }
        }
    }
}
