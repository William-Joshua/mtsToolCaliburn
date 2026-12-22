using Caliburn.Micro;
using LiveChartsCore;
using LiveChartsCore.Measure;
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
    public class DigitalFlopItem : PropertyChangedBase
    {
        public string Title { get; set; }
        public string Unit { get; set; }
        public string AccentHex { get; set; }

        private int _value;
        public int Value
        {
            get { return _value; }
            set
            {
                _value = value;
                NotifyOfPropertyChange(() => Value);
                NotifyOfPropertyChange(() => ValueText);
            }
        }

        public string ValueText { get { return Value.ToString("N0"); } }

        public DigitalFlopItem(string title, int value, string unit, string accentHex)
        {
            Title = title;
            _value = value;
            Unit = unit;
            AccentHex = accentHex;
        }
    }

    public class RankingBoardItem : PropertyChangedBase
    {
        public int Rank { get; set; }
        public string Name { get; set; }

        private double _value;
        public double Value
        {
            get { return _value; }
            set
            {
                _value = value;
                NotifyOfPropertyChange(() => Value);
                NotifyOfPropertyChange(() => ValueText);
                NotifyOfPropertyChange(() => Percent);
            }
        }

        public double MaxValue { get; set; }
        public double Percent { get { return MaxValue > 0 ? Math.Min(100, Value / MaxValue * 100.0) : 0; } }
        public string ValueText { get { return string.Format("{0:F0} 条", Value); } }

        public RankingBoardItem(int rank, string name, double value, double maxValue)
        {
            Rank = rank;
            Name = name;
            _value = value;
            MaxValue = maxValue;
        }
    }

    public class ElectronicFileScrollRow
    {
        public string Time { get; set; }
        public string Area { get; set; }
        public string FileType { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }

        public ElectronicFileScrollRow(string time, string area, string fileType, string status, string statusColor)
        {
            Time = time;
            Area = area;
            FileType = fileType;
            Status = status;
            StatusColor = statusColor;
        }
    }

    public class ElectronicFileCardItem
    {
        public string Title { get; set; }
        public string TotalText { get; set; }
        public string SubLabel { get; set; }
        public string SubValue { get; set; }
        public string AccentHex { get; set; }

        public ElectronicFileCardItem(string title, string totalText, string subLabel, string subValue, string accentHex)
        {
            Title = title;
            TotalText = totalText;
            SubLabel = subLabel;
            SubValue = subValue;
            AccentHex = accentHex;
        }
    }

    /// <summary>
    /// 复刻 DataV 电子档案大屏（electronic-file demo）：
    /// 顶部对称科技标题栏 + 数字翻牌器 + 左侧排名轮播 + 中部玫瑰图/水位图/滚动表 + 右侧概览卡片与趋势图。
    /// </summary>
    public class MonitorScreenPageViewModel : Screen
    {
        private readonly IShell _shell;
        private readonly Random _random = new Random();
        private readonly DispatcherTimer _timer;
        private int _tick;

        // 顶部数字翻牌器指标
        public ObservableCollection<DigitalFlopItem> DigitalFlops { get; } = new ObservableCollection<DigitalFlopItem>();

        // 左侧排名轮播榜（RankingBoard）
        public ObservableCollection<RankingBoardItem> RankingItems { get; } = new ObservableCollection<RankingBoardItem>();

        // 中部玫瑰图（占比）
        public ISeries[] RosePieSeries { get; }

        // 中部水位图（WaterLevelPond）
        private double _completionRate = 66;
        public double CompletionRate
        {
            get { return _completionRate; }
            set { _completionRate = value; NotifyOfPropertyChange(() => CompletionRate); }
        }

        // 中部底部滚动表（ScrollBoard）
        public ObservableCollection<ElectronicFileScrollRow> ScrollRows { get; } = new ObservableCollection<ElectronicFileScrollRow>();

        // 右侧底部概览卡片（Cards）
        public ObservableCollection<ElectronicFileCardItem> SummaryCards { get; } = new ObservableCollection<ElectronicFileCardItem>();

        // 右侧近 7 日接入趋势柱状图
        public ISeries[] DailyArchiveSeries { get; }
        public Axis[] DailyArchiveXAxes { get; }
        public Axis[] DailyArchiveYAxes { get; }

        // 深色大屏图例文字画刷
        public SolidColorPaint DarkLegendTextPaint { get; } = new SolidColorPaint(SKColor.Parse("#cfe4f7"));

        private string _currentTimeText = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        public string CurrentTimeText
        {
            get { return _currentTimeText; }
            private set { _currentTimeText = value; NotifyOfPropertyChange(() => CurrentTimeText); }
        }

        public MonitorScreenPageViewModel(IShell shell)
        {
            _shell = shell;

            // 1. 顶部数字翻牌器
            DigitalFlops.Add(new DigitalFlopItem("电子档案总数", 284520, "份", "#00e5ff"));
            DigitalFlops.Add(new DigitalFlopItem("在线监测点位", 1248, "个", "#1bcfb4"));
            DigitalFlops.Add(new DigitalFlopItem("今日归档量", 3862, "份", "#b66dff"));
            DigitalFlops.Add(new DigitalFlopItem("异常预警", 27, "项", "#fe7c96"));
            DigitalFlops.Add(new DigitalFlopItem("待复核记录", 114, "条", "#ffb300"));
            DigitalFlops.Add(new DigitalFlopItem("完整率", 98, "%", "#39ff14"));

            // 2. 左侧排名轮播榜
            RankingItems.Add(new RankingBoardItem(1, "浦东新区", 58420, 65000));
            RankingItems.Add(new RankingBoardItem(2, "闵行区", 49180, 65000));
            RankingItems.Add(new RankingBoardItem(3, "徐汇区", 42360, 65000));
            RankingItems.Add(new RankingBoardItem(4, "黄浦区", 38910, 65000));
            RankingItems.Add(new RankingBoardItem(5, "静安区", 34250, 65000));
            RankingItems.Add(new RankingBoardItem(6, "宝山区", 29840, 65000));
            RankingItems.Add(new RankingBoardItem(7, "杨浦区", 25410, 65000));

            // 3. 中部玫瑰图 / 分类占比
            RosePieSeries = new ISeries[]
            {
                new PieSeries<double>
                {
                    Name = "设备档案",
                    Values = new double[] { 42 },
                    Fill = new SolidColorPaint(SKColor.Parse("#00e5ff")),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 11,
                    DataLabelsPosition = PolarLabelsPosition.Middle,
                    DataLabelsFormatter = p => p.Coordinate.PrimaryValue + "%"
                },
                new PieSeries<double>
                {
                    Name = "巡检记录",
                    Values = new double[] { 26 },
                    Fill = new SolidColorPaint(SKColor.Parse("#1bcfb4")),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 11,
                    DataLabelsPosition = PolarLabelsPosition.Middle,
                    DataLabelsFormatter = p => p.Coordinate.PrimaryValue + "%"
                },
                new PieSeries<double>
                {
                    Name = "维修工单",
                    Values = new double[] { 19 },
                    Fill = new SolidColorPaint(SKColor.Parse("#b66dff")),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 11,
                    DataLabelsPosition = PolarLabelsPosition.Middle,
                    DataLabelsFormatter = p => p.Coordinate.PrimaryValue + "%"
                },
                new PieSeries<double>
                {
                    Name = "异常告警",
                    Values = new double[] { 13 },
                    Fill = new SolidColorPaint(SKColor.Parse("#ffb300")),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 11,
                    DataLabelsPosition = PolarLabelsPosition.Middle,
                    DataLabelsFormatter = p => p.Coordinate.PrimaryValue + "%"
                }
            };

            // 4. 滚动档案表
            ScrollRows.Add(new ElectronicFileScrollRow("16:04:12", "浦东新区·A01", "设备健康档案", "已归档", "#1bcfb4"));
            ScrollRows.Add(new ElectronicFileScrollRow("16:03:58", "闵行区·B04", "定期巡检记录", "待审核", "#ffb300"));
            ScrollRows.Add(new ElectronicFileScrollRow("16:03:41", "徐汇区·C02", "异常告警档案", "处理中", "#fe7c96"));
            ScrollRows.Add(new ElectronicFileScrollRow("16:03:19", "黄浦区·D07", "维修闭环单", "已归档", "#1bcfb4"));
            ScrollRows.Add(new ElectronicFileScrollRow("16:02:55", "静安区·E03", "校准证书档案", "已归档", "#00e5ff"));
            ScrollRows.Add(new ElectronicFileScrollRow("16:02:30", "宝山区·F09", "设备健康档案", "已归档", "#1bcfb4"));
            ScrollRows.Add(new ElectronicFileScrollRow("16:02:08", "杨浦区·G02", "异常告警档案", "待审核", "#ffb300"));

            // 5. 右侧概览卡片
            SummaryCards.Add(new ElectronicFileCardItem("东区档案库", "124,860", "健康率", "99.2%", "#00e5ff"));
            SummaryCards.Add(new ElectronicFileCardItem("西区档案库", "96,420", "健康率", "97.8%", "#1bcfb4"));
            SummaryCards.Add(new ElectronicFileCardItem("南区档案库", "63,240", "健康率", "98.5%", "#b66dff"));

            // 6. 右侧趋势柱状图
            DailyArchiveSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "归档量",
                    Values = new double[] { 2420, 3180, 2940, 3680, 4120, 3560, 3862 },
                    Fill = new SolidColorPaint(SKColor.Parse("#00e5ff")),
                    MaxBarWidth = 18
                },
                new LineSeries<double>
                {
                    Name = "审核量",
                    Values = new double[] { 2100, 2890, 2650, 3400, 3880, 3310, 3640 },
                    Stroke = new SolidColorPaint(SKColor.Parse("#1bcfb4"), 2.5f),
                    Fill = null,
                    GeometrySize = 6,
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#1bcfb4"), 1.5f)
                }
            };

            DailyArchiveXAxes = new Axis[]
            {
                new Axis
                {
                    Labels = new[] { "周一", "周二", "周三", "周四", "周五", "周六", "周日" },
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#8fa6bc")),
                    TextSize = 11
                }
            };

            DailyArchiveYAxes = new Axis[]
            {
                new Axis
                {
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#6f8599")),
                    TextSize = 10,
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#16283b"), 1)
                }
            };

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2)
            };
            _timer.Tick += OnTick;
        }

        protected override Task OnActivatedAsync(CancellationToken cancellationToken)
        {
            if (!_timer.IsEnabled)
            {
                _timer.Start();
            }
            return base.OnActivatedAsync(cancellationToken);
        }

        protected override Task OnDeactivateAsync(bool close, CancellationToken cancellationToken)
        {
            _timer.Stop();
            ShellViewModel shellVm = _shell as ShellViewModel;
            if (shellVm != null && shellVm.IsBigScreenFullScreen)
            {
                shellVm.SetBigScreenFullScreen(false);
            }
            return base.OnDeactivateAsync(close, cancellationToken);
        }

        public void ToggleFullScreen()
        {
            ShellViewModel shellVm = _shell as ShellViewModel;
            if (shellVm != null)
            {
                shellVm.ToggleBigScreenFullScreen();
                NotifyOfPropertyChange(() => FullScreenButtonText);
            }
        }

        public string FullScreenButtonText
        {
            get
            {
                ShellViewModel shellVm = _shell as ShellViewModel;
                return (shellVm != null && shellVm.IsBigScreenFullScreen) ? "退出全屏 (F10)" : "全屏 (F10)";
            }
        }

        public async Task BackToHome()
        {
            ShellViewModel shellVm = _shell as ShellViewModel;
            if (shellVm != null)
            {
                shellVm.SetBigScreenFullScreen(false);
                await shellVm.InitializeHomePageAsync();
            }
        }

        private void OnTick(object sender, EventArgs e)
        {
            _tick++;
            CurrentTimeText = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // 模拟翻牌器增量与水位微调
            DigitalFlops[0].Value += _random.Next(1, 9);
            DigitalFlops[2].Value += _random.Next(1, 6);
            CompletionRate = Math.Max(50, Math.Min(96, CompletionRate + _random.Next(-2, 3)));

            // 滚动表模拟新记录插到顶部
            string[] areas = { "浦东新区·A01", "闵行区·B04", "徐汇区·C02", "黄浦区·D07", "静安区·E03" };
            string[] types = { "设备健康档案", "定期巡检记录", "维修闭环单", "异常告警档案", "校准证书档案" };
            string[] statuses = { "已归档", "待审核", "处理中" };
            string[] colors = { "#1bcfb4", "#ffb300", "#fe7c96" };
            int idx = _random.Next(statuses.Length);

            ScrollRows.Insert(0, new ElectronicFileScrollRow(
                DateTime.Now.ToString("HH:mm:ss"),
                areas[_random.Next(areas.Length)],
                types[_random.Next(types.Length)],
                statuses[idx],
                colors[idx]));

            if (ScrollRows.Count > 10)
            {
                ScrollRows.RemoveAt(ScrollRows.Count - 1);
            }
        }
    }
}
