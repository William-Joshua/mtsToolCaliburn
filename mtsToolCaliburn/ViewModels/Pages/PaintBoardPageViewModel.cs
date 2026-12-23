using Caliburn.Micro;
using Microsoft.Win32;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Commons.Drawing;
using System;
using System.Windows;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class PaintColorSwatch
    {
        public string Name { get; set; }
        public string Hex { get; set; }
    }

    /// <summary>
    /// User Pages -> Paint Board（仿 Windows 附件画图板 MS Paint）：
    /// 纯粹的绘图与批注画板，支持自由画笔、荧光笔、直线、箭头、矩形、椭圆、橡皮擦、套索选择、12 色调色板、撤销/重做、加载底图与 PNG 导出。
    /// </summary>
    public class PaintBoardPageViewModel : Screen
    {
        private readonly IToastService _toastService;

        public BindableCollection<PaintColorSwatch> ColorSwatches { get; private set; }

        public PaintBoardPageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));

            ColorSwatches = new BindableCollection<PaintColorSwatch>
            {
                new PaintColorSwatch { Name = "黑色", Hex = "#111827" },
                new PaintColorSwatch { Name = "深灰", Hex = "#64748b" },
                new PaintColorSwatch { Name = "白色", Hex = "#ffffff" },
                new PaintColorSwatch { Name = "正红", Hex = "#ef4444" },
                new PaintColorSwatch { Name = "橙黄", Hex = "#f59e0b" },
                new PaintColorSwatch { Name = "明黄", Hex = "#eab308" },
                new PaintColorSwatch { Name = "翠绿", Hex = "#10b981" },
                new PaintColorSwatch { Name = "青色", Hex = "#06b6d4" },
                new PaintColorSwatch { Name = "宝蓝", Hex = "#3b82f6" },
                new PaintColorSwatch { Name = "紫罗兰", Hex = "#8b5cf6" },
                new PaintColorSwatch { Name = "品红", Hex = "#ec4899" },
                new PaintColorSwatch { Name = "棕色", Hex = "#92400e" }
            };
        }

        private PaintToolMode _activeTool = PaintToolMode.Pen;
        public PaintToolMode ActiveTool
        {
            get { return _activeTool; }
            set
            {
                if (_activeTool == value) return;
                _activeTool = value;
                NotifyOfPropertyChange(() => ActiveTool);
                NotifyOfPropertyChange(() => ActiveToolLabel);
            }
        }

        public string ActiveToolLabel
        {
            get
            {
                switch (ActiveTool)
                {
                    case PaintToolMode.Highlighter: return "荧光笔";
                    case PaintToolMode.Line: return "直线";
                    case PaintToolMode.Arrow: return "箭头标注";
                    case PaintToolMode.Rectangle: return "矩形";
                    case PaintToolMode.Ellipse: return "椭圆 / 圆";
                    case PaintToolMode.Eraser: return "橡皮擦";
                    case PaintToolMode.Select: return "套索选择";
                    default: return "自由画笔";
                }
            }
        }

        private string _strokeColorHex = "#111827";
        public string StrokeColorHex
        {
            get { return _strokeColorHex; }
            set { _strokeColorHex = value; NotifyOfPropertyChange(() => StrokeColorHex); }
        }

        private double _strokeThickness = 3.0;
        public double StrokeThickness
        {
            get { return _strokeThickness; }
            set { _strokeThickness = value; NotifyOfPropertyChange(() => StrokeThickness); }
        }

        private bool _fillShapes;
        public bool FillShapes
        {
            get { return _fillShapes; }
            set { _fillShapes = value; NotifyOfPropertyChange(() => FillShapes); }
        }

        private bool _isDarkPaper;
        public bool IsDarkPaper
        {
            get { return _isDarkPaper; }
            set
            {
                _isDarkPaper = value;
                NotifyOfPropertyChange(() => IsDarkPaper);
                NotifyOfPropertyChange(() => PaperBgHex);
                if (value && StrokeColorHex == "#111827")
                {
                    StrokeColorHex = "#ffffff";
                }
                else if (!value && StrokeColorHex == "#ffffff")
                {
                    StrokeColorHex = "#111827";
                }
            }
        }

        public string PaperBgHex { get { return IsDarkPaper ? "#181e27" : "#ffffff"; } }

        private string _cursorPositionText = "X: 0, Y: 0 px";
        public string CursorPositionText
        {
            get { return _cursorPositionText; }
            set { _cursorPositionText = value; NotifyOfPropertyChange(() => CursorPositionText); }
        }

        private int _actionHistoryCount;
        public int ActionHistoryCount
        {
            get { return _actionHistoryCount; }
            set { _actionHistoryCount = value; NotifyOfPropertyChange(() => ActionHistoryCount); }
        }

        #region 工具切换
        public void UsePen() { ActiveTool = PaintToolMode.Pen; }
        public void UseHighlighter() { ActiveTool = PaintToolMode.Highlighter; }
        public void UseLine() { ActiveTool = PaintToolMode.Line; }
        public void UseArrow() { ActiveTool = PaintToolMode.Arrow; }
        public void UseRectangle() { ActiveTool = PaintToolMode.Rectangle; }
        public void UseEllipse() { ActiveTool = PaintToolMode.Ellipse; }
        public void UseEraser() { ActiveTool = PaintToolMode.Eraser; }
        public void UseSelect() { ActiveTool = PaintToolMode.Select; }

        public void PickSwatch(PaintColorSwatch swatch)
        {
            if (swatch != null)
            {
                StrokeColorHex = swatch.Hex;
            }
        }
        #endregion

        #region 画布操作（撤销 / 重做 / 清空 / 打开底图 / 导出 PNG）
        private PaintBoardControl FindBoard()
        {
            FrameworkElement view = GetView() as FrameworkElement;
            return view != null ? view.FindName("PaintCanvas") as PaintBoardControl : null;
        }

        public void UndoAction()
        {
            PaintBoardControl board = FindBoard();
            if (board != null && !board.Undo())
            {
                _toastService.Show("没有可撤销的步骤", null, ToastType.Info, ToastStyleVariant.CompactPill, 1500);
            }
        }

        public void RedoAction()
        {
            PaintBoardControl board = FindBoard();
            if (board != null && !board.Redo())
            {
                _toastService.Show("没有可重做的步骤", null, ToastType.Info, ToastStyleVariant.CompactPill, 1500);
            }
        }

        public void ClearBoard()
        {
            PaintBoardControl board = FindBoard();
            if (board != null)
            {
                board.ClearAll();
                _toastService.Show("画布已清空", null, ToastType.Info, ToastStyleVariant.CompactPill, 1800);
            }
        }

        public void OpenBackgroundImage()
        {
            PaintBoardControl board = FindBoard();
            if (board == null) return;

            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "选择底图进行批注绘图",
                Filter = "图片文件 (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|所有文件 (*.*)|*.*"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    board.LoadBackgroundImage(dlg.FileName);
                    _toastService.Success("已加载底图，可直接使用箭头/矩形/画笔进行标注。", "底图加载成功");
                }
                catch (Exception ex)
                {
                    _toastService.Error("加载底图失败：" + ex.Message, "打开失败");
                }
            }
        }

        public void SaveAsPng()
        {
            PaintBoardControl board = FindBoard();
            if (board == null) return;

            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "保存画图板为 PNG",
                FileName = "paint_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png",
                Filter = "PNG 图片 (*.png)|*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    board.ExportPng(dlg.FileName);
                    _toastService.Success("画板图片已保存：" + dlg.FileName, "保存成功");
                }
                catch (Exception ex)
                {
                    _toastService.Error("保存失败：" + ex.Message, "保存错误");
                }
            }
        }
        #endregion
    }
}
