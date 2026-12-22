using Caliburn.Micro;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// 基础图表展示页：折线图、柱状图、饼图、环形图（基于 LiveCharts2）。
    /// </summary>
    public class BaseChartPageViewModel : Screen
    {
        public ISeries[] LineSeries { get; }
        public Axis[] LineXAxes { get; }

        public ISeries[] ColumnSeries { get; }
        public Axis[] ColumnXAxes { get; }

        public ISeries[] PieSeries { get; }
        public ISeries[] DoughnutSeries { get; }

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
        }
    }
}
