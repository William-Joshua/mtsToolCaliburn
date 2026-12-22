using Caliburn.Micro;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using MahApps.Metro.IconPacks;
using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace mtsToolCaliburn.Commons.Charts
{
    /// <summary>
    /// 真实地图经纬度标记点模型。
    /// </summary>
    public class RealMapMarker : PropertyChangedBase
    {
        public string Label { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string CreatedAt { get; set; }

        public string CoordinatesText
        {
            get { return string.Format("{0:F4}, {1:F4}", Latitude, Longitude); }
        }

        public RealMapMarker(string label, double latitude, double longitude)
        {
            Label = label;
            Latitude = latitude;
            Longitude = longitude;
            CreatedAt = DateTime.Now.ToString("HH:mm:ss");
        }
    }

    /// <summary>
    /// GMapControl 的纯 MVVM 附加行为：配置 OpenStreetMap 瓦片源（含 UserAgent 与本地缓存）、
    /// 双向同步缩放与中心点，并支持真实经纬度点击打点标记（无 code-behind）。
    /// </summary>
    public static class GMapControlBehavior
    {
        public static readonly DependencyProperty InitializeOsmProperty =
            DependencyProperty.RegisterAttached(
                "InitializeOsm",
                typeof(bool),
                typeof(GMapControlBehavior),
                new PropertyMetadata(false, OnInitializeOsmChanged));

        public static bool GetInitializeOsm(DependencyObject obj) { return (bool)obj.GetValue(InitializeOsmProperty); }
        public static void SetInitializeOsm(DependencyObject obj, bool value) { obj.SetValue(InitializeOsmProperty, value); }

        public static readonly DependencyProperty ZoomLevelProperty =
            DependencyProperty.RegisterAttached(
                "ZoomLevel",
                typeof(double),
                typeof(GMapControlBehavior),
                new FrameworkPropertyMetadata(11.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnZoomLevelChanged));

        public static double GetZoomLevel(DependencyObject obj) { return (double)obj.GetValue(ZoomLevelProperty); }
        public static void SetZoomLevel(DependencyObject obj, double value) { obj.SetValue(ZoomLevelProperty, value); }

        public static readonly DependencyProperty CenterPointProperty =
            DependencyProperty.RegisterAttached(
                "CenterPoint",
                typeof(PointLatLng),
                typeof(GMapControlBehavior),
                new FrameworkPropertyMetadata(new PointLatLng(31.2304, 121.4737), OnCenterPointChanged));

        public static PointLatLng GetCenterPoint(DependencyObject obj) { return (PointLatLng)obj.GetValue(CenterPointProperty); }
        public static void SetCenterPoint(DependencyObject obj, PointLatLng value) { obj.SetValue(CenterPointProperty, value); }

        public static readonly DependencyProperty IsPinModeProperty =
            DependencyProperty.RegisterAttached(
                "IsPinMode",
                typeof(bool),
                typeof(GMapControlBehavior),
                new PropertyMetadata(false, OnIsPinModeChanged));

        public static bool GetIsPinMode(DependencyObject obj) { return (bool)obj.GetValue(IsPinModeProperty); }
        public static void SetIsPinMode(DependencyObject obj, bool value) { obj.SetValue(IsPinModeProperty, value); }

        public static readonly DependencyProperty PinCommandProperty =
            DependencyProperty.RegisterAttached(
                "PinCommand",
                typeof(ICommand),
                typeof(GMapControlBehavior),
                new PropertyMetadata(null));

        public static ICommand GetPinCommand(DependencyObject obj) { return (ICommand)obj.GetValue(PinCommandProperty); }
        public static void SetPinCommand(DependencyObject obj, ICommand value) { obj.SetValue(PinCommandProperty, value); }

        public static readonly DependencyProperty MarkersProperty =
            DependencyProperty.RegisterAttached(
                "Markers",
                typeof(ObservableCollection<RealMapMarker>),
                typeof(GMapControlBehavior),
                new PropertyMetadata(null, OnMarkersChanged));

        public static ObservableCollection<RealMapMarker> GetMarkers(DependencyObject obj) { return (ObservableCollection<RealMapMarker>)obj.GetValue(MarkersProperty); }
        public static void SetMarkers(DependencyObject obj, ObservableCollection<RealMapMarker> value) { obj.SetValue(MarkersProperty, value); }

        public static readonly DependencyProperty MapSourceProperty =
            DependencyProperty.RegisterAttached(
                "MapSource",
                typeof(string),
                typeof(GMapControlBehavior),
                new PropertyMetadata("AmapVector", OnMapSourceChanged));

        public static string GetMapSource(DependencyObject obj) { return (string)obj.GetValue(MapSourceProperty); }
        public static void SetMapSource(DependencyObject obj, string value) { obj.SetValue(MapSourceProperty, value); }

        public static readonly DependencyProperty CacheOnlyProperty =
            DependencyProperty.RegisterAttached(
                "CacheOnly",
                typeof(bool),
                typeof(GMapControlBehavior),
                new PropertyMetadata(false, OnCacheOnlyChanged));

        public static bool GetCacheOnly(DependencyObject obj) { return (bool)obj.GetValue(CacheOnlyProperty); }
        public static void SetCacheOnly(DependencyObject obj, bool value) { obj.SetValue(CacheOnlyProperty, value); }

        private static void OnInitializeOsmChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GMapControl map = d as GMapControl;
            if (map == null || !(bool)e.NewValue)
            {
                return;
            }

            GMapProvider.UserAgent = "mtsToolCaliburn/1.0 (WPF Demo)";

            string cacheDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MapCache");
            if (!System.IO.Directory.Exists(cacheDir))
            {
                System.IO.Directory.CreateDirectory(cacheDir);
            }
            map.CacheLocation = cacheDir;
            GMaps.Instance.Mode = GetCacheOnly(map) ? AccessMode.CacheOnly : AccessMode.ServerAndCache;

            map.MapProvider = ResolveProvider(GetMapSource(map));
            map.MinZoom = 3;
            map.MaxZoom = 18;
            map.Zoom = GetZoomLevel(map);
            map.Position = GetCenterPoint(map);
            map.MouseWheelZoomType = MouseWheelZoomType.MousePositionWithoutCenter;
            map.ShowCenter = false;
            map.CanDragMap = true;
            map.DragButton = MouseButton.Left;

            map.OnMapZoomChanged += () => SetZoomLevel(map, map.Zoom);
            map.PreviewMouseLeftButtonDown += OnMapPreviewMouseLeftButtonDown;
        }

        private static void OnMapSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GMapControl map = d as GMapControl;
            if (map == null)
            {
                return;
            }

            map.MapProvider = ResolveProvider(e.NewValue as string);
        }

        private static void OnCacheOnlyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GMaps.Instance.Mode = (bool)e.NewValue ? AccessMode.CacheOnly : AccessMode.ServerAndCache;
        }

        private static GMapProvider ResolveProvider(string sourceKey)
        {
            switch (sourceKey)
            {
                case "AmapSatellite":
                    return AmapSatelliteProvider.Instance;
                default:
                    return AmapVectorProvider.Instance;
            }
        }

        private static void OnZoomLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GMapControl map = d as GMapControl;
            if (map != null && e.NewValue is double zoom && Math.Abs(map.Zoom - zoom) > 0.01)
            {
                map.Zoom = zoom;
            }
        }

        private static void OnCenterPointChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GMapControl map = d as GMapControl;
            if (map != null && e.NewValue is PointLatLng pos)
            {
                map.Position = pos;
            }
        }

        private static void OnIsPinModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GMapControl map = d as GMapControl;
            if (map == null)
            {
                return;
            }

            bool pinMode = (bool)e.NewValue;
            map.CanDragMap = !pinMode;
            map.Cursor = pinMode ? Cursors.Cross : Cursors.Hand;
        }

        private static void OnMapPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            GMapControl map = sender as GMapControl;
            if (map == null || !GetIsPinMode(map))
            {
                return;
            }

            ICommand command = GetPinCommand(map);
            if (command != null)
            {
                Point localPos = e.GetPosition(map);
                PointLatLng latLng = map.FromLocalToLatLng((int)localPos.X, (int)localPos.Y);
                if (command.CanExecute(latLng))
                {
                    command.Execute(latLng);
                }
                e.Handled = true;
            }
        }

        private static void OnMarkersChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            GMapControl map = d as GMapControl;
            if (map == null)
            {
                return;
            }

            ObservableCollection<RealMapMarker> oldList = e.OldValue as ObservableCollection<RealMapMarker>;
            if (oldList != null)
            {
                oldList.CollectionChanged -= (s, args) => SyncMarkers(map, oldList);
            }

            ObservableCollection<RealMapMarker> newList = e.NewValue as ObservableCollection<RealMapMarker>;
            if (newList != null)
            {
                newList.CollectionChanged += (s, args) => SyncMarkers(map, newList);
                SyncMarkers(map, newList);
            }
        }

        private static void SyncMarkers(GMapControl map, ObservableCollection<RealMapMarker> markers)
        {
            map.Markers.Clear();
            if (markers == null)
            {
                return;
            }

            foreach (RealMapMarker item in markers)
            {
                StackPanel panel = new StackPanel
                {
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                Border labelBorder = new Border
                {
                    Background = Brushes.White,
                    BorderBrush = CreateFrozenBrush("#e83e8c"),
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(3),
                    Padding = new Thickness(4, 1, 4, 1),
                    Margin = new Thickness(0, 0, 0, 1),
                    Child = new TextBlock
                    {
                        Text = item.Label,
                        FontSize = 10,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = CreateFrozenBrush("#e83e8c")
                    }
                };

                PackIconMaterial icon = new PackIconMaterial
                {
                    Kind = PackIconMaterialKind.MapMarker,
                    Width = 24,
                    Height = 24,
                    Foreground = CreateFrozenBrush("#e83e8c"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Effect = new DropShadowEffect { BlurRadius = 6, ShadowDepth = 1, Opacity = 0.35 }
                };

                panel.Children.Add(labelBorder);
                panel.Children.Add(icon);

                GMapMarker gMarker = new GMapMarker(new PointLatLng(item.Latitude, item.Longitude))
                {
                    Shape = panel,
                    Offset = new Point(-18, -40)
                };

                map.Markers.Add(gMarker);
            }
        }

        private static SolidColorBrush CreateFrozenBrush(string hex)
        {
            SolidColorBrush brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            brush.Freeze();
            return brush;
        }
    }
}
