using Caliburn.Micro;
using Microsoft.Win32;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Commons.Drawing;
using mtsToolCaliburn.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class ScadaWidgetItem : PropertyChangedBase, IScadaDraggableItem
    {
        public string Id { get; set; }
        public ScadaPaletteItemModel Metadata { get; set; }

        public string Kind { get { return Metadata != null ? Metadata.Kind : string.Empty; } }
        public string Category { get { return Metadata != null ? Metadata.Category : string.Empty; } }
        public string ShapeTemplate { get { return Metadata != null ? Metadata.ShapeTemplate : "CustomPath"; } }
        public string PathData { get { return Metadata != null ? Metadata.PathData : string.Empty; } }
        public string IconKind { get { return Metadata != null ? Metadata.IconKind : "CubeOutline"; } }
        public Dictionary<string, string> ExtraProperties { get { return Metadata != null ? Metadata.ExtraProperties : null; } }

        private string _title;
        public string Title
        {
            get { return _title; }
            set { _title = value; NotifyOfPropertyChange(() => Title); }
        }

        private string _valueText;
        public string ValueText
        {
            get { return _valueText; }
            set { _valueText = value; NotifyOfPropertyChange(() => ValueText); }
        }

        private string _accentHex;
        public string AccentHex
        {
            get { return _accentHex; }
            set { _accentHex = value; NotifyOfPropertyChange(() => AccentHex); }
        }

        private double _x;
        public double X
        {
            get { return _x; }
            set { _x = value; NotifyOfPropertyChange(() => X); }
        }

        private double _y;
        public double Y
        {
            get { return _y; }
            set { _y = value; NotifyOfPropertyChange(() => Y); }
        }

        private double _width;
        public double Width
        {
            get { return _width; }
            set { _width = value; NotifyOfPropertyChange(() => Width); }
        }

        private double _height;
        public double Height
        {
            get { return _height; }
            set { _height = value; NotifyOfPropertyChange(() => Height); }
        }

        private bool _isRunning = true;
        public bool IsRunning
        {
            get { return _isRunning; }
            set
            {
                _isRunning = value;
                NotifyOfPropertyChange(() => IsRunning);
                NotifyOfPropertyChange(() => StatusBadge);
                NotifyOfPropertyChange(() => StatusDotColor);
            }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get { return _isSelected; }
            set { _isSelected = value; NotifyOfPropertyChange(() => IsSelected); }
        }

        public string StatusBadge { get { return IsRunning ? "RUN" : "STOP"; } }
        public string StatusDotColor { get { return IsRunning ? "#1bcfb4" : "#fe7c96"; } }
    }

    /// <summary>
    /// User Pages -> SCADA Board（JSON 驱动的工业元件组态画布）：
    /// 从 Resources/scadaPalette.json 动态加载元件库（ScadaPaletteModel），支持自定义 SVG PathData 异形外框与热重载。
    /// </summary>
    public class ScadaBoardPageViewModel : Screen, IScadaCanvasHost
    {
        private readonly IToastService _toastService;
        private ScadaPaletteRootObject _paletteRoot;
        private int _widgetSeq = 1;

        public BindableCollection<ScadaPaletteItemModel> PaletteItems { get; private set; }
        public BindableCollection<ScadaWidgetItem> CanvasWidgets { get; private set; }

        public ScadaBoardPageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));
            PaletteItems = new BindableCollection<ScadaPaletteItemModel>();
            CanvasWidgets = new BindableCollection<ScadaWidgetItem>();

            LoadPaletteFromJson(showToast: false);
            LoadDefaultLayout();
        }

        private bool _snapToGrid = true;
        public bool SnapToGrid
        {
            get { return _snapToGrid; }
            set { _snapToGrid = value; NotifyOfPropertyChange(() => SnapToGrid); }
        }

        private ScadaWidgetItem _selectedWidget;
        public ScadaWidgetItem SelectedWidget
        {
            get { return _selectedWidget; }
            set
            {
                if (_selectedWidget == value) return;
                if (_selectedWidget != null) _selectedWidget.IsSelected = false;
                _selectedWidget = value;
                if (_selectedWidget != null) _selectedWidget.IsSelected = true;
                NotifyOfPropertyChange(() => SelectedWidget);
                NotifyOfPropertyChange(() => HasSelectedWidget);
            }
        }

        public bool HasSelectedWidget { get { return SelectedWidget != null; } }

        public void ReloadPaletteFromJson()
        {
            LoadPaletteFromJson(showToast: true);
        }

        private void LoadPaletteFromJson(bool showToast)
        {
            string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "scadaPalette.json");
            try
            {
                if (File.Exists(jsonPath))
                {
                    string json = File.ReadAllText(jsonPath, Encoding.UTF8);
                    _paletteRoot = JsonConvert.DeserializeObject<ScadaPaletteRootObject>(json);
                }
            }
            catch (Exception ex)
            {
                if (showToast)
                {
                    _toastService.Error("解析 scadaPalette.json 失败：" + ex.Message, "加载失败");
                }
            }

            if (_paletteRoot == null || _paletteRoot.Components == null)
            {
                _paletteRoot = new ScadaPaletteRootObject();
            }

            PaletteItems.IsNotifying = false;
            PaletteItems.Clear();
            PaletteItems.AddRange(_paletteRoot.Components);
            PaletteItems.IsNotifying = true;
            PaletteItems.Refresh();

            if (showToast)
            {
                _toastService.Success(string.Format("已从 scadaPalette.json 重新加载 {0} 个元件定义。", PaletteItems.Count), "重载成功");
            }
        }

        public void OnPaletteItemDropped(object paletteItem, double x, double y)
        {
            ScadaPaletteItemModel model = paletteItem as ScadaPaletteItemModel;
            if (model == null) return;

            ScadaWidgetItem widget = CreateWidgetFromModel(model, x, y);
            CanvasWidgets.Add(widget);
            SelectedWidget = widget;
        }

        public void QuickAddFromPalette(ScadaPaletteItemModel model)
        {
            if (model == null) return;
            double offset = (CanvasWidgets.Count % 6) * 24;
            OnPaletteItemDropped(model, 64 + offset, 64 + offset);
        }

        public void SelectWidget(object widget)
        {
            SelectedWidget = widget as ScadaWidgetItem;
        }

        public void DeleteSelectedWidget()
        {
            if (SelectedWidget == null) return;
            ScadaWidgetItem target = SelectedWidget;
            SelectedWidget = null;
            CanvasWidgets.Remove(target);
        }

        public void ResetBoard()
        {
            LoadDefaultLayout();
            _toastService.Show("已按 scadaPalette.json 恢复默认组态画面", null, ToastType.Info, ToastStyleVariant.CompactPill, 2000);
        }

        public void CopyLayoutJson()
        {
            var snapshot = CanvasWidgets.Select(w => new
            {
                w.Id,
                w.Kind,
                w.Category,
                w.ShapeTemplate,
                w.Title,
                w.ValueText,
                X = Math.Round(w.X),
                Y = Math.Round(w.Y),
                w.IsRunning,
                w.ExtraProperties
            }).ToList();

            string json = JsonConvert.SerializeObject(snapshot, Formatting.Indented);
            try
            {
                Clipboard.SetText(json);
                _toastService.Success(string.Format("已复制 {0} 个组态元件的 JSON 布局到剪贴板。", snapshot.Count), "导出 JSON");
            }
            catch
            {
                _toastService.Warning("剪贴板繁忙，请重试。", "复制失败");
            }
        }

        public void ExportPng()
        {
            FrameworkElement view = GetView() as FrameworkElement;
            FrameworkElement boardSurface = view != null ? view.FindName("BoardSurface") as FrameworkElement : null;
            if (boardSurface == null) return;

            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "导出组态画面为 PNG",
                FileName = "scada_layout_" + DateTime.Now.ToString("HHmmss") + ".png",
                Filter = "PNG 图片 (*.png)|*.png"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    ScadaCanvasBehavior.ExportVisualToPng(boardSurface, dlg.FileName);
                    _toastService.Success("组态画面已导出为 PNG：" + dlg.FileName, "导出成功");
                }
                catch (Exception ex)
                {
                    _toastService.Error("导出失败：" + ex.Message, "导出错误");
                }
            }
        }

        private void LoadDefaultLayout()
        {
            CanvasWidgets.Clear();
            _widgetSeq = 1;

            if (_paletteRoot != null && _paletteRoot.DefaultLayout != null && _paletteRoot.DefaultLayout.Count > 0)
            {
                foreach (ScadaInitialPlacementModel place in _paletteRoot.DefaultLayout)
                {
                    ScadaPaletteItemModel model = PaletteItems.FirstOrDefault(p =>
                        string.Equals(p.Kind, place.Kind, StringComparison.OrdinalIgnoreCase));
                    if (model != null)
                    {
                        CanvasWidgets.Add(CreateWidgetFromModel(model, place.X, place.Y));
                    }
                }
            }

            if (CanvasWidgets.Count > 0)
            {
                SelectedWidget = CanvasWidgets[0];
            }
        }

        private ScadaWidgetItem CreateWidgetFromModel(ScadaPaletteItemModel model, double x, double y)
        {
            int seq = _widgetSeq++;
            return new ScadaWidgetItem
            {
                Id = (model.Kind ?? "DEV").ToUpperInvariant() + "-" + seq.ToString("D2"),
                Metadata = model,
                Title = model.Title + " #" + seq,
                AccentHex = model.AccentHex,
                ValueText = model.DefaultValue,
                X = x,
                Y = y,
                Width = model.Width > 0 ? model.Width : 136,
                Height = model.Height > 0 ? model.Height : 116,
                IsRunning = true
            };
        }
    }
}
