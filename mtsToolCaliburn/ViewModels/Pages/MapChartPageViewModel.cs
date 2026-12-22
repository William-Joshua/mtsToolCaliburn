using Caliburn.Micro;
using LiveChartsCore.Geo;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Drawing.Geometries;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class MapPinMarker : PropertyChangedBase
    {
        public string Label { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double DisplayX { get { return X - 12; } }
        public double DisplayY { get { return Y - 26; } }
        public string CoordinatesText { get { return string.Format("({0:F0}, {1:F0})", X, Y); } }
        public string CreatedAt { get; set; }

        public MapPinMarker(string label, double x, double y)
        {
            Label = label;
            X = x;
            Y = y;
            CreatedAt = DateTime.Now.ToString("HH:mm:ss");
        }
    }

    public class MapRegionStat : PropertyChangedBase
    {
        public string Code { get; }
        public string CountryName { get; }

        private double _value;
        public double Value
        {
            get { return _value; }
            set
            {
                _value = value;
                NotifyOfPropertyChange(() => Value);
            }
        }

        public MapRegionStat(string code, string countryName, double value)
        {
            Code = code;
            CountryName = countryName;
            _value = value;
        }
    }

    /// <summary>
    /// 地图组件演示页：基于 LiveCharts2 原生 GeoMap + HeatLandSeries，
    /// 支持世界热力分布、投影切换（Default / Mercator）与数据实时刷新。
    /// </summary>
    public class MapChartPageViewModel : Screen
    {
        private readonly Random _random = new Random();
        private readonly HeatLand[] _lands;

        public HeatLandSeries[] Series { get; }
        public ObservableCollection<MapRegionStat> RegionStats { get; } = new ObservableCollection<MapRegionStat>();
        public ObservableCollection<MapPinMarker> Pins { get; } = new ObservableCollection<MapPinMarker>();
        public ICommand AddPinCommand { get; }

        private int _pinCounter = 1;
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
                NotifyOfPropertyChange(() => MapStatusText);
            }
        }

        public string PinModeButtonText
        {
            get { return IsPinMode ? "退出标记模式" : "钉住位置"; }
        }

        public string MapStatusText
        {
            get
            {
                return IsPinMode
                    ? "标记模式已开启：单击地图任意位置添加图钉标记"
                    : "支持鼠标滚轮放大缩小、左键拖拽平移；点击【钉住位置】可在地图打点标记";
            }
        }

        public void TogglePinMode()
        {
            IsPinMode = !IsPinMode;
        }

        public void AddPinAt(Point point)
        {
            string label = string.Format("Pin #{0}", _pinCounter++);
            Pins.Add(new MapPinMarker(label, point.X, point.Y));
        }

        public void RemovePin(MapPinMarker pin)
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

        private MapProjection _mapProjection = MapProjection.Default;
        public MapProjection MapProjection
        {
            get { return _mapProjection; }
            set
            {
                if (_mapProjection == value)
                {
                    return;
                }

                _mapProjection = value;
                NotifyOfPropertyChange(() => MapProjection);
                NotifyOfPropertyChange(() => ProjectionButtonText);
            }
        }

        public string ProjectionButtonText
        {
            get
            {
                return MapProjection == MapProjection.Default ? "切换至 Mercator 投影" : "切换至 Default 投影";
            }
        }

        private double _mapZoom = 1.0;
        public double MapZoom
        {
            get { return _mapZoom; }
            set
            {
                double clamped = Math.Max(0.6, Math.Min(5.0, Math.Round(value, 2)));
                if (Math.Abs(_mapZoom - clamped) < 0.001)
                {
                    return;
                }

                _mapZoom = clamped;
                NotifyOfPropertyChange(() => MapZoom);
                NotifyOfPropertyChange(() => MapZoomText);
            }
        }

        public string MapZoomText
        {
            get { return string.Format("{0:F0}%", MapZoom * 100.0); }
        }

        private double _mapOffsetX;
        public double MapOffsetX
        {
            get { return _mapOffsetX; }
            set
            {
                if (Math.Abs(_mapOffsetX - value) < 0.01)
                {
                    return;
                }

                _mapOffsetX = value;
                NotifyOfPropertyChange(() => MapOffsetX);
            }
        }

        private double _mapOffsetY;
        public double MapOffsetY
        {
            get { return _mapOffsetY; }
            set
            {
                if (Math.Abs(_mapOffsetY - value) < 0.01)
                {
                    return;
                }

                _mapOffsetY = value;
                NotifyOfPropertyChange(() => MapOffsetY);
            }
        }

        public void ZoomIn()
        {
            MapZoom += 0.25;
        }

        public void ZoomOut()
        {
            MapZoom -= 0.25;
        }

        public void ResetZoom()
        {
            MapZoom = 1.0;
            MapOffsetX = 0;
            MapOffsetY = 0;
        }

        public MapChartPageViewModel()
        {
            AddPinCommand = new PointRelayCommand(AddPinAt);

            var initial = new[]
            {
                new { Code = "chn", Name = "China", Value = 95d },
                new { Code = "usa", Name = "United States", Value = 88d },
                new { Code = "deu", Name = "Germany", Value = 74d },
                new { Code = "jpn", Name = "Japan", Value = 69d },
                new { Code = "gbr", Name = "United Kingdom", Value = 62d },
                new { Code = "fra", Name = "France", Value = 58d },
                new { Code = "can", Name = "Canada", Value = 54d },
                new { Code = "aus", Name = "Australia", Value = 48d },
                new { Code = "bra", Name = "Brazil", Value = 44d },
                new { Code = "ind", Name = "India", Value = 66d },
                new { Code = "rus", Name = "Russia", Value = 52d },
                new { Code = "kor", Name = "South Korea", Value = 60d },
                new { Code = "ita", Name = "Italy", Value = 46d },
                new { Code = "esp", Name = "Spain", Value = 41d }
            };

            _lands = initial.Select(i => new HeatLand { Name = i.Code, Value = i.Value }).ToArray();

            foreach (var item in initial.OrderByDescending(i => i.Value))
            {
                RegionStats.Add(new MapRegionStat(item.Code.ToUpperInvariant(), item.Name, item.Value));
            }

            Series = new[]
            {
                new HeatLandSeries
                {
                    Lands = _lands,
                    HeatMap = new[]
                    {
                        SKColor.Parse("#ede4f7").AsLvcColor(),
                        SKColor.Parse("#b66dff").AsLvcColor(),
                        SKColor.Parse("#198ae3").AsLvcColor(),
                        SKColor.Parse("#1bcfb4").AsLvcColor()
                    }
                }
            };
        }

        public void ToggleProjection()
        {
            MapProjection = MapProjection == MapProjection.Default
                ? MapProjection.Mercator
                : MapProjection.Default;
        }

        public void RandomizeValues()
        {
            foreach (HeatLand land in _lands)
            {
                double next = _random.Next(15, 100);
                land.Value = next;

                MapRegionStat stat = RegionStats.FirstOrDefault(r => string.Equals(r.Code, land.Name, StringComparison.OrdinalIgnoreCase));
                if (stat != null)
                {
                    stat.Value = next;
                }
            }

            // 按最新数值降序重排右侧榜单
            var ordered = RegionStats.OrderByDescending(r => r.Value).ToList();
            RegionStats.Clear();
            foreach (MapRegionStat stat in ordered)
            {
                RegionStats.Add(stat);
            }
        }

        private sealed class PointRelayCommand : ICommand
        {
            private readonly Action<Point> _execute;

            public PointRelayCommand(Action<Point> execute)
            {
                _execute = execute;
            }

            public event EventHandler CanExecuteChanged { add { } remove { } }

            public bool CanExecute(object parameter)
            {
                return parameter is Point;
            }

            public void Execute(object parameter)
            {
                if (parameter is Point pt && _execute != null)
                {
                    _execute(pt);
                }
            }
        }
    }
}
