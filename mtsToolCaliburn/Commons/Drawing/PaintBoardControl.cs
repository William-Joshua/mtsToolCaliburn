using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace mtsToolCaliburn.Commons.Drawing
{
    public enum PaintToolMode
    {
        Pen,
        Highlighter,
        Line,
        Arrow,
        Rectangle,
        Ellipse,
        Eraser,
        Select
    }

    /// <summary>
    /// 仿 Windows 附件「画图板 (MS Paint)」原生 WPF 控件：
    /// 支持铅笔/荧光笔/橡皮擦/套索选择、直线/箭头/矩形/椭圆实时橡皮筋绘制、填充开关、统一撤销/重做、加载底图与 PNG 导出。
    /// </summary>
    public class PaintBoardControl : Grid
    {
        private readonly Image _bgImage;
        private readonly Canvas _shapeLayer;
        private readonly InkCanvas _inkLayer;

        private readonly Stack<HistoryEntry> _undoStack = new Stack<HistoryEntry>();
        private readonly Stack<HistoryEntry> _redoStack = new Stack<HistoryEntry>();

        private bool _isDrawingShape;
        private Point _startPoint;
        private Shape _previewShape;

        private sealed class HistoryEntry
        {
            public bool IsStroke;
            public Stroke StrokeItem;
            public UIElement ShapeElement;
        }

        public PaintBoardControl()
        {
            Background = Brushes.White;
            ClipToBounds = true;

            _bgImage = new Image
            {
                Stretch = Stretch.Uniform,
                IsHitTestVisible = false
            };

            _shapeLayer = new Canvas
            {
                Background = Brushes.Transparent
            };

            _inkLayer = new InkCanvas
            {
                Background = Brushes.Transparent,
                UseCustomCursor = false
            };
            _inkLayer.StrokeCollected += OnInkStrokeCollected;

            Children.Add(_bgImage);
            Children.Add(_shapeLayer);
            Children.Add(_inkLayer);

            PreviewMouseMove += OnBoardPreviewMouseMove;
            _shapeLayer.MouseLeftButtonDown += OnShapeLayerMouseDown;
            _shapeLayer.MouseMove += OnShapeLayerMouseMove;
            _shapeLayer.MouseLeftButtonUp += OnShapeLayerMouseUp;

            ApplyToolMode();
            ApplyDrawingAttributes();
        }

        #region Dependency Properties
        public static readonly DependencyProperty ToolModeProperty =
            DependencyProperty.Register(nameof(ToolMode), typeof(PaintToolMode), typeof(PaintBoardControl),
                new PropertyMetadata(PaintToolMode.Pen, (d, e) => ((PaintBoardControl)d).ApplyToolMode()));

        public PaintToolMode ToolMode
        {
            get { return (PaintToolMode)GetValue(ToolModeProperty); }
            set { SetValue(ToolModeProperty, value); }
        }

        public static readonly DependencyProperty StrokeColorHexProperty =
            DependencyProperty.Register(nameof(StrokeColorHex), typeof(string), typeof(PaintBoardControl),
                new PropertyMetadata("#111827", (d, e) => ((PaintBoardControl)d).ApplyDrawingAttributes()));

        public string StrokeColorHex
        {
            get { return (string)GetValue(StrokeColorHexProperty); }
            set { SetValue(StrokeColorHexProperty, value); }
        }

        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.Register(nameof(StrokeThickness), typeof(double), typeof(PaintBoardControl),
                new PropertyMetadata(3.0, (d, e) => ((PaintBoardControl)d).ApplyDrawingAttributes()));

        public double StrokeThickness
        {
            get { return (double)GetValue(StrokeThicknessProperty); }
            set { SetValue(StrokeThicknessProperty, value); }
        }

        public static readonly DependencyProperty FillShapesProperty =
            DependencyProperty.Register(nameof(FillShapes), typeof(bool), typeof(PaintBoardControl),
                new PropertyMetadata(false));

        public bool FillShapes
        {
            get { return (bool)GetValue(FillShapesProperty); }
            set { SetValue(FillShapesProperty, value); }
        }

        public static readonly DependencyProperty CursorPositionTextProperty =
            DependencyProperty.Register(nameof(CursorPositionText), typeof(string), typeof(PaintBoardControl),
                new FrameworkPropertyMetadata("X: 0, Y: 0 px", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public string CursorPositionText
        {
            get { return (string)GetValue(CursorPositionTextProperty); }
            set { SetValue(CursorPositionTextProperty, value); }
        }

        public static readonly DependencyProperty ActionHistoryCountProperty =
            DependencyProperty.Register(nameof(ActionHistoryCount), typeof(int), typeof(PaintBoardControl),
                new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public int ActionHistoryCount
        {
            get { return (int)GetValue(ActionHistoryCountProperty); }
            set { SetValue(ActionHistoryCountProperty, value); }
        }
        #endregion

        #region Public Operations
        public bool Undo()
        {
            if (_undoStack.Count == 0) return false;
            HistoryEntry entry = _undoStack.Pop();
            if (entry.IsStroke)
            {
                _inkLayer.Strokes.Remove(entry.StrokeItem);
            }
            else
            {
                _shapeLayer.Children.Remove(entry.ShapeElement);
            }
            _redoStack.Push(entry);
            ActionHistoryCount = _undoStack.Count;
            return true;
        }

        public bool Redo()
        {
            if (_redoStack.Count == 0) return false;
            HistoryEntry entry = _redoStack.Pop();
            if (entry.IsStroke)
            {
                _inkLayer.Strokes.Add(entry.StrokeItem);
            }
            else
            {
                _shapeLayer.Children.Add(entry.ShapeElement);
            }
            _undoStack.Push(entry);
            ActionHistoryCount = _undoStack.Count;
            return true;
        }

        public void ClearAll()
        {
            _inkLayer.Strokes.Clear();
            _shapeLayer.Children.Clear();
            _bgImage.Source = null;
            _undoStack.Clear();
            _redoStack.Clear();
            ActionHistoryCount = 0;
        }

        public void LoadBackgroundImage(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) return;
            BitmapImage bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.UriSource = new Uri(filePath, UriKind.Absolute);
            bmp.EndInit();
            bmp.Freeze();
            _bgImage.Source = bmp;
        }

        public void ExportPng(string filePath)
        {
            ScadaCanvasBehavior.ExportVisualToPng(this, filePath);
        }
        #endregion

        #region Mode & Attributes
        private bool IsShapeMode()
        {
            return ToolMode == PaintToolMode.Line
                   || ToolMode == PaintToolMode.Arrow
                   || ToolMode == PaintToolMode.Rectangle
                   || ToolMode == PaintToolMode.Ellipse;
        }

        private void ApplyToolMode()
        {
            bool shapeMode = IsShapeMode();
            _inkLayer.IsHitTestVisible = !shapeMode;
            Panel.SetZIndex(_shapeLayer, shapeMode ? 20 : 10);
            Panel.SetZIndex(_inkLayer, shapeMode ? 10 : 20);

            if (ToolMode == PaintToolMode.Pen || ToolMode == PaintToolMode.Highlighter)
            {
                _inkLayer.EditingMode = InkCanvasEditingMode.Ink;
                Cursor = Cursors.Pen;
            }
            else if (ToolMode == PaintToolMode.Eraser)
            {
                _inkLayer.EditingMode = InkCanvasEditingMode.EraseByStroke;
                Cursor = Cursors.Cross;
            }
            else if (ToolMode == PaintToolMode.Select)
            {
                _inkLayer.EditingMode = InkCanvasEditingMode.Select;
                Cursor = Cursors.Arrow;
            }
            else
            {
                _inkLayer.EditingMode = InkCanvasEditingMode.None;
                Cursor = Cursors.Cross;
            }

            ApplyDrawingAttributes();
        }

        private void ApplyDrawingAttributes()
        {
            Color color = ParseColor(StrokeColorHex);
            bool isHighlighter = ToolMode == PaintToolMode.Highlighter;
            double thickness = Math.Max(1.0, StrokeThickness);

            _inkLayer.DefaultDrawingAttributes = new DrawingAttributes
            {
                Color = color,
                Width = isHighlighter ? thickness * 4.0 : thickness,
                Height = isHighlighter ? thickness * 4.0 : thickness,
                IsHighlighter = isHighlighter,
                FitToCurve = true
            };
        }

        private static Color ParseColor(string hex)
        {
            try
            {
                return (Color)ColorConverter.ConvertFromString(hex);
            }
            catch
            {
                return Colors.Black;
            }
        }
        #endregion

        #region Mouse & Drawing Handlers
        private void OnBoardPreviewMouseMove(object sender, MouseEventArgs e)
        {
            Point pt = e.GetPosition(this);
            CursorPositionText = string.Format("X: {0:0}, Y: {1:0} px", Math.Max(0, pt.X), Math.Max(0, pt.Y));
        }

        private void OnInkStrokeCollected(object sender, InkCanvasStrokeCollectedEventArgs e)
        {
            _undoStack.Push(new HistoryEntry { IsStroke = true, StrokeItem = e.Stroke });
            _redoStack.Clear();
            ActionHistoryCount = _undoStack.Count;
        }

        private void OnShapeLayerMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!IsShapeMode()) return;

            _isDrawingShape = true;
            _startPoint = e.GetPosition(_shapeLayer);
            _shapeLayer.CaptureMouse();

            Color color = ParseColor(StrokeColorHex);
            Brush strokeBrush = new SolidColorBrush(color);
            Brush fillBrush = FillShapes ? new SolidColorBrush(Color.FromArgb(64, color.R, color.G, color.B)) : Brushes.Transparent;

            if (ToolMode == PaintToolMode.Line)
            {
                _previewShape = new Line
                {
                    X1 = _startPoint.X,
                    Y1 = _startPoint.Y,
                    X2 = _startPoint.X,
                    Y2 = _startPoint.Y,
                    Stroke = strokeBrush,
                    StrokeThickness = StrokeThickness,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round
                };
            }
            else if (ToolMode == PaintToolMode.Arrow)
            {
                _previewShape = new System.Windows.Shapes.Path
                {
                    Stroke = strokeBrush,
                    Fill = strokeBrush,
                    StrokeThickness = StrokeThickness,
                    StrokeLineJoin = PenLineJoin.Round,
                    Data = BuildArrowGeometry(_startPoint, _startPoint, StrokeThickness)
                };
            }
            else if (ToolMode == PaintToolMode.Rectangle)
            {
                Rectangle rect = new Rectangle
                {
                    Stroke = strokeBrush,
                    Fill = fillBrush,
                    StrokeThickness = StrokeThickness,
                    Width = 0,
                    Height = 0
                };
                Canvas.SetLeft(rect, _startPoint.X);
                Canvas.SetTop(rect, _startPoint.Y);
                _previewShape = rect;
            }
            else if (ToolMode == PaintToolMode.Ellipse)
            {
                Ellipse ellipse = new Ellipse
                {
                    Stroke = strokeBrush,
                    Fill = fillBrush,
                    StrokeThickness = StrokeThickness,
                    Width = 0,
                    Height = 0
                };
                Canvas.SetLeft(ellipse, _startPoint.X);
                Canvas.SetTop(ellipse, _startPoint.Y);
                _previewShape = ellipse;
            }

            if (_previewShape != null)
            {
                _shapeLayer.Children.Add(_previewShape);
            }
        }

        private void OnShapeLayerMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDrawingShape || _previewShape == null) return;

            Point current = e.GetPosition(_shapeLayer);

            if (_previewShape is Line line)
            {
                line.X2 = current.X;
                line.Y2 = current.Y;
            }
            else if (_previewShape is System.Windows.Shapes.Path arrowPath)
            {
                arrowPath.Data = BuildArrowGeometry(_startPoint, current, StrokeThickness);
            }
            else
            {
                double x = Math.Min(_startPoint.X, current.X);
                double y = Math.Min(_startPoint.Y, current.Y);
                double w = Math.Abs(current.X - _startPoint.X);
                double h = Math.Abs(current.Y - _startPoint.Y);
                Canvas.SetLeft(_previewShape, x);
                Canvas.SetTop(_previewShape, y);
                _previewShape.Width = w;
                _previewShape.Height = h;
            }
        }

        private void OnShapeLayerMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDrawingShape) return;

            _isDrawingShape = false;
            _shapeLayer.ReleaseMouseCapture();

            if (_previewShape != null)
            {
                _undoStack.Push(new HistoryEntry { IsStroke = false, ShapeElement = _previewShape });
                _redoStack.Clear();
                ActionHistoryCount = _undoStack.Count;
                _previewShape = null;
            }
        }

        private static Geometry BuildArrowGeometry(Point start, Point end, double thickness)
        {
            StreamGeometry geo = new StreamGeometry();
            using (StreamGeometryContext ctx = geo.Open())
            {
                ctx.BeginFigure(start, false, false);
                ctx.LineTo(end, true, false);

                Vector vec = end - start;
                if (vec.Length > 4)
                {
                    double angle = Math.Atan2(vec.Y, vec.X);
                    double headLen = Math.Max(12, thickness * 4.0);
                    double spread = 0.45;

                    Point p1 = new Point(
                        end.X - headLen * Math.Cos(angle - spread),
                        end.Y - headLen * Math.Sin(angle - spread));
                    Point p2 = new Point(
                        end.X - headLen * Math.Cos(angle + spread),
                        end.Y - headLen * Math.Sin(angle + spread));

                    ctx.BeginFigure(end, true, true);
                    ctx.LineTo(p1, true, false);
                    ctx.LineTo(p2, true, false);
                }
            }
            geo.Freeze();
            return geo;
        }
        #endregion
    }
}
