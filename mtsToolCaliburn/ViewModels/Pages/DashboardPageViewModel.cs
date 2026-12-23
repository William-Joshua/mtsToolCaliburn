using Caliburn.Micro;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.ObjectModel;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class DashboardPageViewModel : Screen
    {
        private readonly Random _random = new Random();
        private readonly ObservableCollection<double> _timePowerValues;

        public ISeries[] LastHourSeries { get; }
        public Axis[] LastHourXAxes { get; }
        public Axis[] LastHourYAxes { get; }

        public ISeries[] TimePowerSeries { get; }
        public Axis[] TimePowerXAxes { get; }
        public Axis[] TimePowerYAxes { get; }

        private double _lastLecture = 142.8;
        public double LastLecture
        {
            get { return _lastLecture; }
            set
            {
                _lastLecture = value;
                NotifyOfPropertyChange(() => LastLecture);
            }
        }

        private double _averageConsumption = 20.45;
        public double AverageConsumption
        {
            get { return _averageConsumption; }
            set
            {
                _averageConsumption = value;
                NotifyOfPropertyChange(() => AverageConsumption);
            }
        }

        private string _weeklySalesText = "$ 15,000";
        public string WeeklySalesText
        {
            get { return _weeklySalesText; }
            set { _weeklySalesText = value; NotifyOfPropertyChange(() => WeeklySalesText); }
        }

        private string _weeklyOrdersText = "45,633";
        public string WeeklyOrdersText
        {
            get { return _weeklyOrdersText; }
            set { _weeklyOrdersText = value; NotifyOfPropertyChange(() => WeeklyOrdersText); }
        }

        private string _visitorsOnlineText = "95,574";
        public string VisitorsOnlineText
        {
            get { return _visitorsOnlineText; }
            set { _visitorsOnlineText = value; NotifyOfPropertyChange(() => VisitorsOnlineText); }
        }

        public DashboardPageViewModel()
        {
            LastHourSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = new double[] { 4, 6, 5, 8, 7, 10, 9, 12, 11, 14 },
                    Fill = new SolidColorPaint(new SKColor(255, 255, 255, 78)),
                    Stroke = new SolidColorPaint(SKColors.White, 3),
                    GeometrySize = 0,
                    LineSmoothness = 0.2
                }
            };

            LastHourXAxes = new Axis[]
            {
                new Axis { IsVisible = false }
            };

            LastHourYAxes = new Axis[]
            {
                new Axis { IsVisible = false, MinLimit = 0 }
            };

            _timePowerValues = new ObservableCollection<double> { 5, 9, 8, 6, 1, 5, 7, 3, 6, 3 };
            TimePowerSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = _timePowerValues,
                    Fill = new SolidColorPaint(SKColors.White),
                    MaxBarWidth = 8
                }
            };

            TimePowerXAxes = new Axis[]
            {
                new Axis
                {
                    LabelsPaint = new SolidColorPaint(new SKColor(255, 255, 255, 160)),
                    SeparatorsPaint = null,
                    MinStep = 1
                }
            };

            TimePowerYAxes = new Axis[]
            {
                new Axis
                {
                    MinLimit = 0,
                    MaxLimit = 10,
                    LabelsPaint = new SolidColorPaint(new SKColor(255, 255, 255, 160)),
                    SeparatorsPaint = new SolidColorPaint(new SKColor(255, 255, 255, 75), 1)
                }
            };
        }

        public void RefreshTimePower()
        {
            double sum = 0;
            for (int i = 0; i < _timePowerValues.Count; i++)
            {
                double next = _random.Next(1, 10);
                _timePowerValues[i] = next;
                sum += next;
            }
            AverageConsumption = Math.Round(sum / _timePowerValues.Count * 3.5, 2);
        }
    }
}
