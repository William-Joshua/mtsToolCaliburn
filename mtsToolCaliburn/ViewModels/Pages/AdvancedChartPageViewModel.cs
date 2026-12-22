using Caliburn.Micro;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// 高级图表展示页：实时滚动曲线、堆叠面积图、柱线组合图、雷达/极坐标图（支持缩放拖拽）。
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

        public ISeries[] RadarSeries { get; }
        public PolarAxis[] RadarAngleAxes { get; }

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
            // 1. 实时滚动监控曲线（模拟 MQ / 设备高频采集）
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

            // 2. 堆叠面积图（支持鼠标滚轮缩放与拖拽）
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

            // 3. 柱线组合图（堆叠柱状 + 趋势折线）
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

            // 4. 雷达 / 极坐标图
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
