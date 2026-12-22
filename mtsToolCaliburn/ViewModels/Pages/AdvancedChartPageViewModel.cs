using Caliburn.Micro;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.Painting.Effects;
using mtsToolCaliburn.Commons.Charts;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// 高级图表展示页：实时滚动曲线、堆叠面积图、柱线组合图、Radar 雷达图、
    /// Heatmap 热力图、Liquid 水波图、CirclePacking 捆绑图、Stock 股票图、Sunburst 旭日图。
    /// </summary>
    public class AdvancedChartPageViewModel : Screen
    {
        private readonly Random _random = new Random();
        private readonly DispatcherTimer _streamTimer;
        private readonly ObservableCollection<ObservablePoint> _streamPoints = new ObservableCollection<ObservablePoint>();
        private int _tickIndex;

        public ISeries[] LiveStreamSeries { get; }
        public Axis[] LiveStreamYAxes { get; }

        public ISeries[] StackedAreaSeries { get; }
        public Axis[] StackedAreaXAxes { get; }

        public ISeries[] ComboSeries { get; }
        public Axis[] ComboXAxes { get; }

        // Radar 雷达图
        public ISeries[] RadarSeries { get; }
        public PolarAxis[] RadarAngleAxes { get; }

        // Heatmap 热力图
        public ISeries[] HeatmapSeries { get; }
        public Axis[] HeatmapXAxes { get; }
        public Axis[] HeatmapYAxes { get; }

        // Stock 股票 K 线图
        public ISeries[] StockSeries { get; }
        public Axis[] StockXAxes { get; }

        // Liquid 水波图
        private double _liquidPrimaryValue = 72;
        public double LiquidPrimaryValue
        {
            get { return _liquidPrimaryValue; }
            set { _liquidPrimaryValue = value; NotifyOfPropertyChange(() => LiquidPrimaryValue); }
        }

        private double _liquidSecondaryValue = 46;
        public double LiquidSecondaryValue
        {
            get { return _liquidSecondaryValue; }
            set { _liquidSecondaryValue = value; NotifyOfPropertyChange(() => LiquidSecondaryValue); }
        }

        // CirclePacking 捆绑图 / 圆堆积图
        public CirclePackNode CirclePackRoot { get; }

        // Sunburst 旭日图
        public ObservableCollection<SunburstNode> SunburstNodes { get; } = new ObservableCollection<SunburstNode>();

        // Axes Style（自定义坐标轴样式示例，对应 LiveCharts2 samples.axes.style）
        public ISeries[] StyledAxesSeries { get; }
        public Axis[] StyledXAxes { get; }
        public Axis[] StyledYAxes { get; }
        public DrawMarginFrame StyledFrame { get; }

        private bool _isStreaming = true;
        public bool IsStreaming
        {
            get { return _isStreaming; }
            set
            {
                _isStreaming = value;
                NotifyOfPropertyChange(() => IsStreaming);
                NotifyOfPropertyChange(() => StreamToggleText);
            }
        }

        public string StreamToggleText
        {
            get { return IsStreaming ? "Pause" : "Resume"; }
        }

        public AdvancedChartPageViewModel()
        {
            // 1. 实时滚动监控曲线
            for (int i = 0; i < 20; i++)
            {
                _streamPoints.Add(new ObservablePoint(_tickIndex++, _random.Next(30, 85)));
            }

            LiveStreamSeries = new ISeries[]
            {
                new LineSeries<ObservablePoint>
                {
                    Name = "Sensor Telemetry",
                    Values = _streamPoints,
                    Stroke = new SolidColorPaint(SKColor.Parse("#b66dff"), 2.5f),
                    Fill = new SolidColorPaint(SKColor.Parse("#28b66dff")),
                    GeometrySize = 0,
                    LineSmoothness = 0.3
                }
            };

            LiveStreamYAxes = new Axis[]
            {
                new Axis { MinLimit = 0, MaxLimit = 100 }
            };

            _streamTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(700)
            };
            _streamTimer.Tick += OnStreamTimerTick;

            // 2. 堆叠面积图
            StackedAreaSeries = new ISeries[]
            {
                new StackedAreaSeries<double>
                {
                    Name = "CPU Load",
                    Values = new double[] { 20, 26, 22, 35, 30, 42, 38, 45 },
                    Fill = new SolidColorPaint(SKColor.Parse("#66b66dff")),
                    Stroke = new SolidColorPaint(SKColor.Parse("#b66dff"), 2)
                },
                new StackedAreaSeries<double>
                {
                    Name = "Memory Load",
                    Values = new double[] { 18, 20, 25, 22, 28, 26, 30, 29 },
                    Fill = new SolidColorPaint(SKColor.Parse("#661bcfb4")),
                    Stroke = new SolidColorPaint(SKColor.Parse("#1bcfb4"), 2)
                },
                new StackedAreaSeries<double>
                {
                    Name = "IO Wait",
                    Values = new double[] { 8, 12, 10, 14, 11, 15, 13, 12 },
                    Fill = new SolidColorPaint(SKColor.Parse("#66fe7c96")),
                    Stroke = new SolidColorPaint(SKColor.Parse("#fe7c96"), 2)
                }
            };

            StackedAreaXAxes = new Axis[]
            {
                new Axis { Labels = new[] { "00:00", "03:00", "06:00", "09:00", "12:00", "15:00", "18:00", "21:00" } }
            };

            // 3. 柱线组合图
            ComboSeries = new ISeries[]
            {
                new StackedColumnSeries<double>
                {
                    Name = "Online Orders",
                    Values = new double[] { 35, 42, 38, 55, 48, 62 },
                    Fill = new SolidColorPaint(SKColor.Parse("#198ae3")),
                    MaxBarWidth = 22
                },
                new StackedColumnSeries<double>
                {
                    Name = "Offline Orders",
                    Values = new double[] { 18, 22, 20, 25, 24, 28 },
                    Fill = new SolidColorPaint(SKColor.Parse("#1bcfb4")),
                    MaxBarWidth = 22
                },
                new LineSeries<double>
                {
                    Name = "Target Line",
                    Values = new double[] { 50, 58, 60, 70, 75, 85 },
                    Stroke = new SolidColorPaint(SKColor.Parse("#fe7c96"), 3),
                    Fill = null,
                    GeometrySize = 8,
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#fe7c96"), 2)
                }
            };

            ComboXAxes = new Axis[]
            {
                new Axis { Labels = new[] { "Q1", "Q2", "Q3", "Q4", "Q5", "Q6" } }
            };

            // 4. Radar 雷达图
            RadarSeries = new ISeries[]
            {
                new PolarLineSeries<double>
                {
                    Name = "System A",
                    Values = new double[] { 85, 72, 90, 68, 80, 88 },
                    Fill = new SolidColorPaint(SKColor.Parse("#44b66dff")),
                    Stroke = new SolidColorPaint(SKColor.Parse("#b66dff"), 2),
                    IsClosed = true
                },
                new PolarLineSeries<double>
                {
                    Name = "System B",
                    Values = new double[] { 70, 88, 74, 82, 65, 79 },
                    Fill = new SolidColorPaint(SKColor.Parse("#441bcfb4")),
                    Stroke = new SolidColorPaint(SKColor.Parse("#1bcfb4"), 2),
                    IsClosed = true
                }
            };

            RadarAngleAxes = new PolarAxis[]
            {
                new PolarAxis
                {
                    Labels = new[] { "Throughput", "Latency", "Reliability", "Security", "Scalability", "UX" }
                }
            };

            // 5. Heatmap 热力图（一周各时段产线活跃度）
            List<WeightedPoint> heatValues = new List<WeightedPoint>();
            double[,] heatMatrix =
            {
                { 12, 28, 45, 72, 85, 64, 30 },
                { 18, 35, 62, 90, 78, 52, 24 },
                { 22, 48, 76, 95, 88, 60, 38 },
                { 15, 30, 58, 80, 92, 70, 42 },
                { 10, 24, 40, 66, 74, 58, 28 }
            };
            for (int y = 0; y < heatMatrix.GetLength(0); y++)
            {
                for (int x = 0; x < heatMatrix.GetLength(1); x++)
                {
                    heatValues.Add(new WeightedPoint(x, y, heatMatrix[y, x]));
                }
            }

            HeatmapSeries = new ISeries[]
            {
                new HeatSeries<WeightedPoint>
                {
                    Name = "Activity",
                    Values = heatValues,
                    HeatMap = new[]
                    {
                        SKColor.Parse("#f3e8ff").AsLvcColor(),
                        SKColor.Parse("#b66dff").AsLvcColor(),
                        SKColor.Parse("#198ae3").AsLvcColor(),
                        SKColor.Parse("#1bcfb4").AsLvcColor()
                    }
                }
            };

            HeatmapXAxes = new Axis[]
            {
                new Axis { Labels = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" } }
            };

            HeatmapYAxes = new Axis[]
            {
                new Axis { Labels = new[] { "Line A", "Line B", "Line C", "Line D", "Line E" } }
            };

            // 6. Stock 股票 K 线图
            StockSeries = new ISeries[]
            {
                new CandlesticksSeries<FinancialPointI>
                {
                    Name = "MTS",
                    Values = new[]
                    {
                        new FinancialPointI(132, 120, 128, 117),
                        new FinancialPointI(136, 128, 123, 121),
                        new FinancialPointI(130, 123, 129, 120),
                        new FinancialPointI(140, 129, 138, 127),
                        new FinancialPointI(145, 138, 134, 131),
                        new FinancialPointI(142, 134, 140, 132),
                        new FinancialPointI(149, 140, 146, 138),
                        new FinancialPointI(152, 146, 141, 139),
                        new FinancialPointI(148, 141, 147, 140),
                        new FinancialPointI(156, 147, 154, 145)
                    },
                    UpFill = new SolidColorPaint(SKColor.Parse("#1bcfb4")),
                    UpStroke = new SolidColorPaint(SKColor.Parse("#1bcfb4"), 1.5f),
                    DownFill = new SolidColorPaint(SKColor.Parse("#fe7c96")),
                    DownStroke = new SolidColorPaint(SKColor.Parse("#fe7c96"), 1.5f)
                }
            };

            StockXAxes = new Axis[]
            {
                new Axis { Labels = new[] { "D1", "D2", "D3", "D4", "D5", "D6", "D7", "D8", "D9", "D10" } }
            };

            // 7. CirclePacking 捆绑图 / 圆堆积图
            CirclePackRoot = new CirclePackNode("All", 0, "#b66dff",
                new CirclePackNode("Backend", 0, "#198ae3",
                    new CirclePackNode("WebAPI", 45, "#198ae3"),
                    new CirclePackNode("MQ", 28, "#3aa0ee"),
                    new CirclePackNode("Auth", 18, "#6cb9f3")),
                new CirclePackNode("Frontend", 0, "#1bcfb4",
                    new CirclePackNode("WPF", 50, "#1bcfb4"),
                    new CirclePackNode("Charts", 30, "#47dec7")),
                new CirclePackNode("Data", 0, "#fe7c96",
                    new CirclePackNode("SQL", 38, "#fe7c96"),
                    new CirclePackNode("Cache", 22, "#ff9eb2")));

            // 8. Sunburst 旭日图
            SunburstNodes.Add(new SunburstNode("研发", 0, "#b66dff",
                new SunburstNode("WPF", 32, "#b66dff",
                    new SunburstNode("UI", 18, "#b66dff"),
                    new SunburstNode("MVVM", 14, "#b66dff")),
                new SunburstNode("API", 24, "#b66dff",
                    new SunburstNode("REST", 14, "#b66dff"),
                    new SunburstNode("MQ", 10, "#b66dff"))));
            SunburstNodes.Add(new SunburstNode("产线", 0, "#1bcfb4",
                new SunburstNode("Line A", 26, "#1bcfb4"),
                new SunburstNode("Line B", 18, "#1bcfb4")));
            SunburstNodes.Add(new SunburstNode("运维", 0, "#fe7c96",
                new SunburstNode("监控", 16, "#fe7c96"),
                new SunburstNode("日志", 12, "#fe7c96")));

            // 9. Axes Style（黑底仪器看板 / 示波器风格）
            StyledAxesSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "CH1 Voltage (V)",
                    Values = new double[] { -8, 14, 6, 28, -4, 18, 34, 12, 22, -6, 30, 16 },
                    Stroke = new SolidColorPaint(SKColor.Parse("#00e5ff"), 2.5f),
                    Fill = new SolidColorPaint(SKColor.Parse("#2600e5ff")),
                    GeometrySize = 6,
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#00e5ff"), 2),
                    GeometryFill = new SolidColorPaint(SKColor.Parse("#090d11")),
                    LineSmoothness = 0.25
                },
                new LineSeries<double>
                {
                    Name = "CH2 Current (A)",
                    Values = new double[] { 4, -6, 12, 8, 20, -2, 10, 24, 6, 15, -4, 11 },
                    Stroke = new SolidColorPaint(SKColor.Parse("#ffb300"), 2),
                    Fill = null,
                    GeometrySize = 5,
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#ffb300"), 1.5f),
                    GeometryFill = new SolidColorPaint(SKColor.Parse("#090d11")),
                    LineSmoothness = 0.25
                }
            };

            StyledXAxes = new Axis[]
            {
                new Axis
                {
                    Name = "TIME (ms)",
                    NamePaint = new SolidColorPaint(SKColor.Parse("#00e5ff")),
                    NameTextSize = 12,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#9fb0bf")),
                    TextSize = 11,
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#203240"))
                    {
                        StrokeThickness = 1f,
                        PathEffect = new DashEffect(new float[] { 4, 4 })
                    },
                    SubseparatorsPaint = new SolidColorPaint(SKColor.Parse("#131f28"))
                    {
                        StrokeThickness = 0.7f
                    },
                    SubseparatorsCount = 2,
                    ZeroPaint = new SolidColorPaint(SKColor.Parse("#39ff14"), 1.5f),
                    TicksPaint = new SolidColorPaint(SKColor.Parse("#00e5ff"), 1.5f),
                    SubticksPaint = new SolidColorPaint(SKColor.Parse("#3b5568"), 1)
                }
            };

            StyledYAxes = new Axis[]
            {
                new Axis
                {
                    Name = "AMPLITUDE",
                    NamePaint = new SolidColorPaint(SKColor.Parse("#ffb300")),
                    NameTextSize = 12,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#9fb0bf")),
                    TextSize = 11,
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#203240"))
                    {
                        StrokeThickness = 1f,
                        PathEffect = new DashEffect(new float[] { 4, 4 })
                    },
                    SubseparatorsPaint = new SolidColorPaint(SKColor.Parse("#131f28"))
                    {
                        StrokeThickness = 0.7f
                    },
                    SubseparatorsCount = 2,
                    ZeroPaint = new SolidColorPaint(SKColor.Parse("#39ff14"), 1.5f),
                    TicksPaint = new SolidColorPaint(SKColor.Parse("#ffb300"), 1.5f),
                    SubticksPaint = new SolidColorPaint(SKColor.Parse("#5d5336"), 1)
                }
            };

            StyledFrame = new DrawMarginFrame
            {
                Fill = new SolidColorPaint(SKColor.Parse("#090d11")),
                Stroke = new SolidColorPaint(SKColor.Parse("#00e5ff"), 1.5f)
            };
        }

        protected override Task OnActivatedAsync(CancellationToken cancellationToken)
        {
            if (IsStreaming && !_streamTimer.IsEnabled)
            {
                _streamTimer.Start();
            }

            return base.OnActivatedAsync(cancellationToken);
        }

        protected override Task OnDeactivateAsync(bool close, CancellationToken cancellationToken)
        {
            _streamTimer.Stop();
            return base.OnDeactivateAsync(close, cancellationToken);
        }

        public void ToggleStream()
        {
            IsStreaming = !IsStreaming;
            if (IsStreaming)
            {
                _streamTimer.Start();
            }
            else
            {
                _streamTimer.Stop();
            }
        }

        public void RandomizeLiquid()
        {
            LiquidPrimaryValue = _random.Next(20, 96);
            LiquidSecondaryValue = _random.Next(15, 92);
        }

        private void OnStreamTimerTick(object sender, EventArgs e)
        {
            _streamPoints.Add(new ObservablePoint(_tickIndex++, _random.Next(25, 92)));
            if (_streamPoints.Count > 25)
            {
                _streamPoints.RemoveAt(0);
            }
        }
    }
}
