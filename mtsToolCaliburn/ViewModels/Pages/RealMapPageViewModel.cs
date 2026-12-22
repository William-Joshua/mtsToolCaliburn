using Caliburn.Micro;
using GMap.NET;
using mtsToolCaliburn.Commons.Charts;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class MapSourceOption
    {
        public string Key { get; }
        public string DisplayName { get; }

        public MapSourceOption(string key, string displayName)
        {
            Key = key;
            DisplayName = displayName;
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    public class MapCityPreset
    {
        public string Name { get; }
        public PointLatLng Location { get; }
        public double Zoom { get; }

        public MapCityPreset(string name, double lat, double lng, double zoom)
        {
            Name = name;
            Location = new PointLatLng(lat, lng);
            Zoom = zoom;
        }
    }

    /// <summary>
    /// 真实 OpenStreetMap 地图演示页（基于 GMap.NET.WinPresentation）：
    /// 支持在线瓦片加载与本地缓存、城市快速跳转、无级缩放以及真实经纬度打点标记。
    /// </summary>
    public class RealMapPageViewModel : Screen
    {
        private int _pinCounter = 1;

        public ObservableCollection<MapSourceOption> MapSources { get; } = new ObservableCollection<MapSourceOption>
        {
            new MapSourceOption("AmapVector", "高德矢量 (免Key)"),
            new MapSourceOption("AmapSatellite", "高德卫星 (免Key)")
        };

        private MapSourceOption _selectedMapSource;
        public MapSourceOption SelectedMapSource
        {
            get { return _selectedMapSource; }
            set
            {
                if (_selectedMapSource == value || value == null)
                {
                    return;
                }

                _selectedMapSource = value;
                NotifyOfPropertyChange(() => SelectedMapSource);
                NotifyOfPropertyChange(() => SelectedMapSourceKey);
                NotifyOfPropertyChange(() => StatusText);
            }
        }

        public string SelectedMapSourceKey
        {
            get { return _selectedMapSource != null ? _selectedMapSource.Key : "AmapVector"; }
        }

        private bool _isCacheOnly;
        public bool IsCacheOnly
        {
            get { return _isCacheOnly; }
            set
            {
                if (_isCacheOnly == value)
                {
                    return;
                }

                _isCacheOnly = value;
                NotifyOfPropertyChange(() => IsCacheOnly);
                NotifyOfPropertyChange(() => CacheModeText);
                NotifyOfPropertyChange(() => StatusText);
            }
        }

        public string CacheModeText
        {
            get { return IsCacheOnly ? "纯离线" : "在线+缓存"; }
        }

        public void ToggleCacheMode()
        {
            IsCacheOnly = !IsCacheOnly;
        }

        public ObservableCollection<MapCityPreset> Cities { get; } = new ObservableCollection<MapCityPreset>();
        public ObservableCollection<RealMapMarker> Pins { get; } = new ObservableCollection<RealMapMarker>();
        public ICommand AddPinCommand { get; }

        private PointLatLng _centerPoint = new PointLatLng(31.2304, 121.4737);
        public PointLatLng CenterPoint
        {
            get { return _centerPoint; }
            set
            {
                _centerPoint = value;
                NotifyOfPropertyChange(() => CenterPoint);
            }
        }

        private double _zoomLevel = 11;
        public double ZoomLevel
        {
            get { return _zoomLevel; }
            set
            {
                double clamped = Math.Max(2, Math.Min(18, value));
                if (Math.Abs(_zoomLevel - clamped) < 0.01)
                {
                    return;
                }

                _zoomLevel = clamped;
                NotifyOfPropertyChange(() => ZoomLevel);
                NotifyOfPropertyChange(() => ZoomText);
            }
        }

        public string ZoomText
        {
            get { return string.Format("Z{0:F0}", ZoomLevel); }
        }

        private bool _isPinMode;
        public bool IsPinMode
        {
            get { return _isPinMode; }
            set
            {
                if (_isPinMode == value)
                {
                    return;
                }

                _isPinMode = value;
                NotifyOfPropertyChange(() => IsPinMode);
                NotifyOfPropertyChange(() => PinModeButtonText);
                NotifyOfPropertyChange(() => StatusText);
            }
        }

        public string PinModeButtonText
        {
            get { return IsPinMode ? "退出标记模式" : "钉住位置"; }
        }

        public string StatusText
        {
            get
            {
                if (IsPinMode)
                {
                    return "标记模式已开启：单击地图任意位置添加真实经纬度图钉";
                }

                string src = _selectedMapSource != null ? _selectedMapSource.DisplayName : "高德矢量";
                return string.Format("当前源：{0}（{1} · 缓存目录 MapCache/）", src, CacheModeText);
            }
        }

        public RealMapPageViewModel()
        {
            _selectedMapSource = MapSources[0];
            AddPinCommand = new LatLngRelayCommand(AddPinAt);

            Cities.Add(new MapCityPreset("上海", 31.2304, 121.4737, 11));
            Cities.Add(new MapCityPreset("北京", 39.9042, 116.4074, 11));
            Cities.Add(new MapCityPreset("东京", 35.6762, 139.6503, 11));
            Cities.Add(new MapCityPreset("伦敦", 51.5074, -0.1278, 11));
            Cities.Add(new MapCityPreset("纽约", 40.7128, -74.0060, 11));

            // 默认示例标记点（上海人民广场）
            Pins.Add(new RealMapMarker("上海中心", 31.2335, 121.5056));
        }

        public void JumpToCity(MapCityPreset city)
        {
            if (city == null)
            {
                return;
            }

            CenterPoint = city.Location;
            ZoomLevel = city.Zoom;
        }

        public void FocusPin(RealMapMarker pin)
        {
            if (pin == null)
            {
                return;
            }

            CenterPoint = new PointLatLng(pin.Latitude, pin.Longitude);
            if (ZoomLevel < 13)
            {
                ZoomLevel = 13;
            }
        }

        public void TogglePinMode()
        {
            IsPinMode = !IsPinMode;
        }

        public void AddPinAt(PointLatLng latLng)
        {
            string label = string.Format("Pin #{0}", _pinCounter++);
            Pins.Add(new RealMapMarker(label, latLng.Lat, latLng.Lng));
        }

        public void RemovePin(RealMapMarker pin)
        {
            if (pin != null)
            {
                Pins.Remove(pin);
            }
        }

        public void ClearPins()
        {
            Pins.Clear();
            _pinCounter = 1;
        }

        public void ZoomIn()
        {
            ZoomLevel += 1;
        }

        public void ZoomOut()
        {
            ZoomLevel -= 1;
        }

        private sealed class LatLngRelayCommand : ICommand
        {
            private readonly Action<PointLatLng> _execute;

            public LatLngRelayCommand(Action<PointLatLng> execute)
            {
                _execute = execute;
            }

            public event EventHandler CanExecuteChanged { add { } remove { } }

            public bool CanExecute(object parameter)
            {
                return parameter is PointLatLng;
            }

            public void Execute(object parameter)
            {
                if (parameter is PointLatLng pos && _execute != null)
                {
                    _execute(pos);
                }
            }
        }
    }
}
