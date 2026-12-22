using Caliburn.Micro;
using LiveChartsCore;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using mtsToolCaliburn.Commons.Charts;
using SkiaSharp;
using System.Collections.ObjectModel;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// 基础图表展示页：折线图、柱状图、饼图、环形图、条形图、面积图、仪表盘（LiveCharts2）与石川鱼骨图。
    /// </summary>
    public class BaseChartPageViewModel : Screen
    {
        public ISeries[] LineSeries { get; }
        public Axis[] LineXAxes { get; }

        public ISeries[] ColumnSeries { get; }
        public Axis[] ColumnXAxes { get; }

        public ISeries[] PieSeries { get; }
        public ISeries[] DoughnutSeries { get; }

        // 5. Bar 横向条形图
        public ISeries[] BarSeries { get; }
        public Axis[] BarYAxes { get; }

        // 6. Area 面积图
        public ISeries[] AreaSeries { get; }
        public Axis[] AreaXAxes { get; }

        // 7. Gauge 仪表盘
        public ISeries[] GaugeSeries { get; }

        // 8. 鱼骨图（因果分析图）
        public string FishboneEffectTitle { get; } = "产线良率波动";
        public ObservableCollection<FishboneCategory> FishboneCategories { get; } = new ObservableCollection<FishboneCategory>();

        public BaseChartPageViewModel()
        {
            // 1. 多序列折线图
            LineSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "Revenue",
                    Values = new double[] { 24, 38, 32, 49, 55, 68, 72 },
                    Stroke = new SolidColorPaint(SKColor.Parse("#b66dff"), 3),
                    Fill = new SolidColorPaint(SKColor.Parse("#33b66dff")),
                    GeometrySize = 8,
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#b66dff"), 2)
                },
                new LineSeries<double>
                {
                    Name = "Cost",
                    Values = new double[] { 16, 22, 20, 29, 31, 36, 40 },
                    Stroke = new SolidColorPaint(SKColor.Parse("#1bcfb4"), 3),
                    Fill = new SolidColorPaint(SKColor.Parse("#221bcfb4")),
                    GeometrySize = 8,
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#1bcfb4"), 2)
                }
            };

            LineXAxes = new Axis[]
            {
                new Axis { Labels = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" } }
            };

            // 2. 分组柱状图
            ColumnSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name = "Web",
                    Values = new double[] { 42, 58, 49, 73, 64, 88 },
                    Fill = new SolidColorPaint(SKColor.Parse("#198ae3")),
                    MaxBarWidth = 18
                },
                new ColumnSeries<double>
                {
                    Name = "Desktop",
                    Values = new double[] { 31, 44, 39, 52, 60, 71 },
                    Fill = new SolidColorPaint(SKColor.Parse("#fe7c96")),
                    MaxBarWidth = 18
                }
            };

            ColumnXAxes = new Axis[]
            {
                new Axis { Labels = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun" } }
            };

            // 3. 饼图
            PieSeries = new ISeries[]
            {
                new PieSeries<double> { Name = "Direct", Values = new double[] { 40 }, Fill = new SolidColorPaint(SKColor.Parse("#b66dff")) },
                new PieSeries<double> { Name = "Search", Values = new double[] { 28 }, Fill = new SolidColorPaint(SKColor.Parse("#1bcfb4")) },
                new PieSeries<double> { Name = "Social", Values = new double[] { 19 }, Fill = new SolidColorPaint(SKColor.Parse("#fe7c96")) },
                new PieSeries<double> { Name = "Referral", Values = new double[] { 13 }, Fill = new SolidColorPaint(SKColor.Parse("#fed713")) }
            };

            // 4. 环形图
            DoughnutSeries = new ISeries[]
            {
                new PieSeries<double> { Name = "Completed", Values = new double[] { 62 }, InnerRadius = 52, Fill = new SolidColorPaint(SKColor.Parse("#1bcfb4")) },
                new PieSeries<double> { Name = "In Progress", Values = new double[] { 25 }, InnerRadius = 52, Fill = new SolidColorPaint(SKColor.Parse("#198ae3")) },
                new PieSeries<double> { Name = "Pending", Values = new double[] { 13 }, InnerRadius = 52, Fill = new SolidColorPaint(SKColor.Parse("#fe7c96")) }
            };

            // 5. Bar 横向条形图
            BarSeries = new ISeries[]
            {
                new RowSeries<double>
                {
                    Name = "产量 (件)",
                    Values = new double[] { 180, 260, 210, 340, 290 },
                    Fill = new SolidColorPaint(SKColor.Parse("#b66dff")),
                    MaxBarWidth = 22
                }
            };

            BarYAxes = new Axis[]
            {
                new Axis { Labels = new[] { "Line E", "Line D", "Line C", "Line B", "Line A" } }
            };

            // 6. Area 面积图
            AreaSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "CPU %",
                    Values = new double[] { 28, 42, 36, 58, 64, 52, 71, 66 },
                    Stroke = new SolidColorPaint(SKColor.Parse("#198ae3"), 2.5f),
                    Fill = new SolidColorPaint(SKColor.Parse("#44198ae3")),
                    GeometrySize = 0,
                    LineSmoothness = 0.6
                },
                new LineSeries<double>
                {
                    Name = "Memory %",
                    Values = new double[] { 40, 46, 51, 49, 55, 60, 58, 62 },
                    Stroke = new SolidColorPaint(SKColor.Parse("#1bcfb4"), 2.5f),
                    Fill = new SolidColorPaint(SKColor.Parse("#441bcfb4")),
                    GeometrySize = 0,
                    LineSmoothness = 0.6
                }
            };

            AreaXAxes = new Axis[]
            {
                new Axis { Labels = new[] { "09:00", "10:00", "11:00", "12:00", "13:00", "14:00", "15:00", "16:00" } }
            };

            // 7. Gauge 仪表盘（基于 PieChart + IsFillSeries 背景环实现，兼容 LiveCharts2 2.2.0）
            GaugeSeries = new ISeries[]
            {
                new PieSeries<double>
                {
                    Name = "综合效率",
                    Values = new double[] { 78 },
                    Fill = new SolidColorPaint(SKColor.Parse("#b66dff")),
                    InnerRadius = 62,
                    MaxRadialColumnWidth = 22,
                    DataLabelsSize = 26,
                    DataLabelsPosition = PolarLabelsPosition.ChartCenter,
                    DataLabelsPaint = new SolidColorPaint(SKColor.Parse("#343a40")),
                    DataLabelsFormatter = point => string.Format("{0:F0}%", point.Coordinate.PrimaryValue)
                },
                new PieSeries<double>
                {
                    IsFillSeries = true,
                    Fill = new SolidColorPaint(SKColor.Parse("#eee7f4")),
                    InnerRadius = 62,
                    MaxRadialColumnWidth = 22,
                    IsHoverable = false
                }
            };

            // 8. 鱼骨图（5M1E 因果分析示例）
            FishboneCategories.Add(new FishboneCategory("人员 (Man)", "#b66dff", "培训不足", "操作不规范", "交接遗漏"));
            FishboneCategories.Add(new FishboneCategory("设备 (Machine)", "#198ae3", "主轴温升", "夹具磨损", "传感器漂移"));
            FishboneCategories.Add(new FishboneCategory("物料 (Material)", "#1bcfb4", "硬度离散", "包装受潮", "批次差异"));
            FishboneCategories.Add(new FishboneCategory("工艺 (Method)", "#fe7c96", "进给偏差", "参数未固化", "巡检频次低"));
            FishboneCategories.Add(new FishboneCategory("测量 (Measure)", "#fed713", "量具未校准", "读数误差"));
            FishboneCategories.Add(new FishboneCategory("环境 (Env)", "#eb5a13", "温湿度波动", "粉尘干扰"));
        }
    }
}
