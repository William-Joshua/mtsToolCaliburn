using Caliburn.Micro;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Media;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class BuildingZoneItem : PropertyChangedBase
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int GridRow { get; set; }
        public int GridColumn { get; set; }
        public int RowSpan { get; set; } = 1;
        public int ColSpan { get; set; } = 1;

        private double _temperature;
        public double Temperature
        {
            get { return _temperature; }
            set
            {
                _temperature = Math.Round(value, 1);
                NotifyOfPropertyChange(() => Temperature);
                NotifyOfPropertyChange(() => TemperatureText);
                NotifyOfPropertyChange(() => ZoneBackgroundBrush);
                NotifyOfPropertyChange(() => ZoneBorderBrush);
                NotifyOfPropertyChange(() => ThermalStatus);
            }
        }

        private double _humidity;
        public double Humidity
        {
            get { return _humidity; }
            set
            {
                _humidity = Math.Round(value, 0);
                NotifyOfPropertyChange(() => Humidity);
                NotifyOfPropertyChange(() => HumidityText);
            }
        }

        private double _energyKwh;
        public double EnergyKwh
        {
            get { return _energyKwh; }
            set
            {
                _energyKwh = Math.Round(value, 1);
                NotifyOfPropertyChange(() => EnergyKwh);
                NotifyOfPropertyChange(() => EnergyText);
            }
        }

        public int Co2Ppm { get; set; }
        public int Occupancy { get; set; }
        public string HvacStatus { get; set; }

        private bool _isSelected;
        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                if (_isSelected == value)
                {
                    return;
                }

                _isSelected = value;
                NotifyOfPropertyChange(() => IsSelected);
            }
        }

        public string TemperatureText { get { return string.Format("{0:F1} °C", Temperature); } }
        public string HumidityText { get { return string.Format("{0:F0}%", Humidity); } }
        public string EnergyText { get { return string.Format("{0:F1} kWh", EnergyKwh); } }

        public string ThermalStatus
        {
            get
            {
                if (Temperature < 22.0) return "偏凉";
                if (Temperature <= 24.5) return "舒适";
                if (Temperature <= 26.5) return "偏暖";
                return "高温告警";
            }
        }

        public SolidColorBrush ZoneBackgroundBrush
        {
            get
            {
                string hex;
                if (Temperature < 22.0) hex = "#d6ecff";      // 偏凉 - 浅蓝
                else if (Temperature <= 24.5) hex = "#d4f7ef"; // 舒适 - 绿建青绿
                else if (Temperature <= 26.5) hex = "#fff2cc"; // 偏暖 - 暖黄
                else hex = "#ffd8e0";                          // 告警 - 浅红
                return CreateBrush(hex);
            }
        }

        public SolidColorBrush ZoneBorderBrush
        {
            get
            {
                string hex;
                if (Temperature < 22.0) hex = "#4da3ff";
                else if (Temperature <= 24.5) hex = "#1bcfb4";
                else if (Temperature <= 26.5) hex = "#f4b400";
                else hex = "#fe5c7c";
                return CreateBrush(hex);
            }
        }

        private static SolidColorBrush CreateBrush(string hex)
        {
            SolidColorBrush brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            brush.Freeze();
            return brush;
        }
    }

    public class BuildingFloorItem : PropertyChangedBase
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Rating { get; set; }
        public ObservableCollection<BuildingZoneItem> Zones { get; } = new ObservableCollection<BuildingZoneItem>();

        private bool _isSelected;
        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                if (_isSelected == value)
                {
                    return;
                }

                _isSelected = value;
                NotifyOfPropertyChange(() => IsSelected);
            }
        }

        public double AvgTemperature
        {
            get { return Zones.Count > 0 ? Math.Round(Zones.Average(z => z.Temperature), 1) : 0; }
        }

        public double AvgHumidity
        {
            get { return Zones.Count > 0 ? Math.Round(Zones.Average(z => z.Humidity), 0) : 0; }
        }

        public double TotalEnergyKwh
        {
            get { return Zones.Count > 0 ? Math.Round(Zones.Sum(z => z.EnergyKwh), 1) : 0; }
        }

        public string AvgTempBadge
        {
            get { return string.Format("{0:F1}°C", AvgTemperature); }
        }

        public void NotifyMetricsChanged()
        {
            NotifyOfPropertyChange(() => AvgTemperature);
            NotifyOfPropertyChange(() => AvgHumidity);
            NotifyOfPropertyChange(() => TotalEnergyKwh);
            NotifyOfPropertyChange(() => AvgTempBadge);
        }
    }

    /// <summary>
    /// 绿建楼层温度与能耗布局演示页（GreenLayoutForm）：
    /// 支持点击不同楼层切换平面图，查看各区域温度热力色块、湿度、CO2 与能耗分布。
    /// </summary>
    public class GreenLayoutFormPageViewModel : Screen
    {
        private readonly Random _random = new Random();

        public ObservableCollection<BuildingFloorItem> Floors { get; } = new ObservableCollection<BuildingFloorItem>();

        private BuildingFloorItem _selectedFloor;
        public BuildingFloorItem SelectedFloor
        {
            get { return _selectedFloor; }
            private set
            {
                if (_selectedFloor != null)
                {
                    _selectedFloor.IsSelected = false;
                }

                _selectedFloor = value;

                if (_selectedFloor != null)
                {
                    _selectedFloor.IsSelected = true;
                }

                NotifyOfPropertyChange(() => SelectedFloor);
                NotifyOfPropertyChange(() => FloorTitleText);
                SelectedZone = _selectedFloor != null ? _selectedFloor.Zones.FirstOrDefault() : null;
                RebuildEnergyChart();
            }
        }

        public string FloorTitleText
        {
            get
            {
                return _selectedFloor != null
                    ? string.Format("{0} · {1} 区域温度与能耗平面图", _selectedFloor.Code, _selectedFloor.Name)
                    : "请选择楼层";
            }
        }

        private BuildingZoneItem _selectedZone;
        public BuildingZoneItem SelectedZone
        {
            get { return _selectedZone; }
            private set
            {
                if (_selectedZone != null)
                {
                    _selectedZone.IsSelected = false;
                }

                _selectedZone = value;

                if (_selectedZone != null)
                {
                    _selectedZone.IsSelected = true;
                }

                NotifyOfPropertyChange(() => SelectedZone);
            }
        }

        private ISeries[] _energySeries = new ISeries[0];
        public ISeries[] EnergySeries
        {
            get { return _energySeries; }
            private set { _energySeries = value; NotifyOfPropertyChange(() => EnergySeries); }
        }

        private Axis[] _energyYAxes = new Axis[0];
        public Axis[] EnergyYAxes
        {
            get { return _energyYAxes; }
            private set { _energyYAxes = value; NotifyOfPropertyChange(() => EnergyYAxes); }
        }

        public GreenLayoutFormPageViewModel()
        {
            BuildSampleBuilding();
            SelectedFloor = Floors.FirstOrDefault(f => f.Code == "F2") ?? Floors.FirstOrDefault();
        }

        public void SelectFloor(BuildingFloorItem floor)
        {
            if (floor == null || floor == _selectedFloor)
            {
                return;
            }

            SelectedFloor = floor;
        }

        public void SelectZone(BuildingZoneItem zone)
        {
            if (zone == null)
            {
                return;
            }

            SelectedZone = zone;
        }

        public void RefreshTelemetry()
        {
            if (_selectedFloor == null)
            {
                return;
            }

            foreach (BuildingZoneItem z in _selectedFloor.Zones)
            {
                z.Temperature = 20.5 + _random.NextDouble() * 8.0;
                z.Humidity = 40 + _random.Next(0, 28);
                z.EnergyKwh = Math.Max(8, z.EnergyKwh + (_random.NextDouble() - 0.5) * 18);
            }

            _selectedFloor.NotifyMetricsChanged();
            RebuildEnergyChart();
        }

        private void RebuildEnergyChart()
        {
            if (_selectedFloor == null || _selectedFloor.Zones.Count == 0)
            {
                EnergySeries = new ISeries[0];
                EnergyYAxes = new Axis[0];
                return;
            }

            double[] values = _selectedFloor.Zones.Select(z => z.EnergyKwh).ToArray();
            string[] labels = _selectedFloor.Zones.Select(z => z.Name).ToArray();

            EnergySeries = new ISeries[]
            {
                new RowSeries<double>
                {
                    Name = "能耗 (kWh)",
                    Values = values,
                    Fill = new SolidColorPaint(SKColor.Parse("#1bcfb4")),
                    MaxBarWidth = 16
                }
            };

            EnergyYAxes = new Axis[]
            {
                new Axis
                {
                    Labels = labels,
                    TextSize = 11,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#495057"))
                }
            };
        }

        private void BuildSampleBuilding()
        {
            Floors.Add(CreateFloor("F4", "研发实验室", "A", new[]
            {
                Zone("Z-401", "光学实验室", 0, 0, 1, 2, 21.4, 46, 86.2, 420, 8, "精密制冷"),
                Zone("Z-402", "恒温测试间", 0, 2, 1, 1, 22.8, 50, 94.5, 450, 5, "恒温运行"),
                Zone("Z-403", "新风/配电房", 1, 0, 1, 1, 26.9, 38, 128.4, 390, 1, "高负载告警"),
                Zone("Z-404", "开放研发区", 1, 1, 1, 2, 23.6, 52, 62.0, 540, 26, "节能模式")
            }));

            Floors.Add(CreateFloor("F3", "会议与协作层", "A+", new[]
            {
                Zone("Z-301", "大型会议室", 0, 0, 1, 2, 24.1, 54, 48.3, 680, 32, "新风加强"),
                Zone("Z-302", "培训教室", 0, 2, 1, 1, 25.2, 56, 42.1, 610, 20, "制冷运行"),
                Zone("Z-303", "茶歇休息区", 1, 0, 1, 1, 23.0, 49, 21.6, 440, 9, "自然通风"),
                Zone("Z-304", "协作工位区", 1, 1, 1, 2, 22.9, 48, 39.4, 510, 18, "节能运行")
            }));

            Floors.Add(CreateFloor("F2", "核心办公层", "A", new[]
            {
                Zone("Z-201", "办公区 A", 0, 0, 1, 1, 22.6, 47, 54.2, 480, 24, "舒适运行"),
                Zone("Z-202", "办公区 B", 0, 1, 1, 1, 25.4, 53, 63.8, 590, 29, "制冷运行"),
                Zone("Z-203", "经理办公室", 0, 2, 1, 1, 21.8, 45, 22.5, 410, 3, "舒适运行"),
                Zone("Z-204", "服务器机房", 1, 0, 1, 1, 27.2, 36, 146.0, 380, 0, "高温告警"),
                Zone("Z-205", "中央共享区", 1, 1, 1, 2, 23.4, 50, 41.7, 495, 16, "节能模式")
            }));

            Floors.Add(CreateFloor("F1", "迎宾大堂层", "A+", new[]
            {
                Zone("Z-101", "主迎宾大堂", 0, 0, 1, 2, 23.8, 51, 72.5, 460, 40, "变频运行"),
                Zone("Z-102", "展厅空间", 0, 2, 1, 1, 22.2, 48, 49.0, 430, 15, "舒适运行"),
                Zone("Z-103", "咖啡书吧", 1, 0, 1, 1, 24.4, 55, 31.2, 520, 14, "舒适运行"),
                Zone("Z-104", "安防监控中心", 1, 1, 1, 2, 21.5, 44, 58.6, 405, 6, "独立制冷")
            }));

            Floors.Add(CreateFloor("B1", "能源站与车库", "B", new[]
            {
                Zone("Z-B01", "制冷机组房", 0, 0, 1, 2, 26.2, 62, 168.4, 410, 2, "满载运行"),
                Zone("Z-B02", "蓄冷/水泵间", 0, 2, 1, 1, 20.9, 66, 92.3, 395, 1, "正常运行"),
                Zone("Z-B03", "地下充电区", 1, 0, 1, 3, 24.9, 60, 115.8, 530, 8, "排风联动")
            }));
        }

        private static BuildingFloorItem CreateFloor(string code, string name, string rating, BuildingZoneItem[] zones)
        {
            BuildingFloorItem floor = new BuildingFloorItem
            {
                Code = code,
                Name = name,
                Rating = rating
            };
            foreach (BuildingZoneItem z in zones)
            {
                floor.Zones.Add(z);
            }
            return floor;
        }

        private static BuildingZoneItem Zone(
            string id, string name, int row, int col, int rowSpan, int colSpan,
            double temp, double humidity, double energy, int co2, int occupancy, string hvac)
        {
            return new BuildingZoneItem
            {
                Id = id,
                Name = name,
                GridRow = row,
                GridColumn = col,
                RowSpan = rowSpan,
                ColSpan = colSpan,
                Temperature = temp,
                Humidity = humidity,
                EnergyKwh = energy,
                Co2Ppm = co2,
                Occupancy = occupancy,
                HvacStatus = hvac
            };
        }
    }
}
