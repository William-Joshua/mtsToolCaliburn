using Caliburn.Micro;
using MahApps.Metro.IconPacks;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using mtsToolCaliburn.ViewModels.Components;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class IconPackCategory
    {
        public string DisplayName { get; }
        public string ControlTypeName { get; }
        public Type EnumType { get; }
        public string EnumTypeName { get { return EnumType != null ? EnumType.Name : string.Empty; } }

        public IconPackCategory(string displayName, string controlTypeName, Type enumType)
        {
            DisplayName = displayName;
            ControlTypeName = controlTypeName;
            EnumType = enumType;
        }

        public override string ToString()
        {
            return DisplayName;
        }
    }

    public class IconEntryItem : PropertyChangedBase
    {
        public Enum Kind { get; }
        public string Name { get; }
        public IconPackCategory Category { get; }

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

        public IconEntryItem(Enum kind, string name, IconPackCategory category)
        {
            Kind = kind;
            Name = name;
            Category = category;
        }
    }

    public class IconColorOption : PropertyChangedBase
    {
        public string Name { get; }
        public string Hex { get; }
        public SolidColorBrush Brush { get; }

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

        public IconColorOption(string name, string hex)
        {
            Name = name;
            Hex = hex;
            Color color = (Color)ColorConverter.ConvertFromString(hex);
            Brush = new SolidColorBrush(color);
            Brush.Freeze();
        }
    }

    /// <summary>
    /// 图标浏览器页面：支持切换 MahApps.Metro.IconPacks 所有类别、关键词筛选、分页浏览，
    /// 以及右侧放大预览、颜色切换、预览背景切换与 XAML 一键复制。
    /// </summary>
    public class IconsPageViewModel : Screen
    {
        private const int IconsPerPage = 120;
        private readonly DispatcherTimer _searchDebounceTimer;
        private readonly Dictionary<IconPackCategory, List<IconEntryItem>> _iconCache = new Dictionary<IconPackCategory, List<IconEntryItem>>();
        private List<IconEntryItem> _filteredIcons = new List<IconEntryItem>();

        public ObservableCollection<IconPackCategory> Categories { get; } = new ObservableCollection<IconPackCategory>();
        public ObservableCollection<IconEntryItem> VisibleIcons { get; } = new ObservableCollection<IconEntryItem>();
        public ObservableCollection<IconColorOption> ColorPresets { get; } = new ObservableCollection<IconColorOption>();
        public PaginationBarViewModel PaginationBar { get; } = new PaginationBarViewModel();

        private IconPackCategory _selectedCategory;
        public IconPackCategory SelectedCategory
        {
            get { return _selectedCategory; }
            set
            {
                if (_selectedCategory == value || value == null)
                {
                    return;
                }

                _selectedCategory = value;
                NotifyOfPropertyChange(() => SelectedCategory);
                LoadCategoryIcons(value);
            }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get { return _searchText; }
            set
            {
                string next = value ?? string.Empty;
                if (string.Equals(_searchText, next, StringComparison.Ordinal))
                {
                    return;
                }

                _searchText = next;
                NotifyOfPropertyChange(() => SearchText);
                NotifyOfPropertyChange(() => HasSearchText);

                _searchDebounceTimer.Stop();
                _searchDebounceTimer.Start();
            }
        }

        public bool HasSearchText
        {
            get { return !string.IsNullOrEmpty(_searchText); }
        }

        private IconEntryItem _selectedIcon;
        public IconEntryItem SelectedIcon
        {
            get { return _selectedIcon; }
            private set
            {
                if (_selectedIcon != null)
                {
                    _selectedIcon.IsSelected = false;
                }

                _selectedIcon = value;

                if (_selectedIcon != null)
                {
                    _selectedIcon.IsSelected = true;
                }

                NotifyOfPropertyChange(() => SelectedIcon);
                NotifyOfPropertyChange(() => HasSelectedIcon);
                NotifyOfPropertyChange(() => SelectedIconXaml);
            }
        }

        public bool HasSelectedIcon
        {
            get { return _selectedIcon != null; }
        }

        private string _previewColorHex = "#b66dff";
        public string PreviewColorHex
        {
            get { return _previewColorHex; }
            set
            {
                if (string.Equals(_previewColorHex, value, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                _previewColorHex = value;
                NotifyOfPropertyChange(() => PreviewColorHex);

                if (TryParseBrush(_previewColorHex, out SolidColorBrush brush))
                {
                    PreviewBrush = brush;
                    UpdateColorPresetSelection(_previewColorHex);
                    NotifyOfPropertyChange(() => SelectedIconXaml);
                }
            }
        }

        private SolidColorBrush _previewBrush;
        public SolidColorBrush PreviewBrush
        {
            get { return _previewBrush; }
            private set
            {
                _previewBrush = value;
                NotifyOfPropertyChange(() => PreviewBrush);
            }
        }

        private double _previewSize = 112;
        public double PreviewSize
        {
            get { return _previewSize; }
            set
            {
                _previewSize = value;
                NotifyOfPropertyChange(() => PreviewSize);
                NotifyOfPropertyChange(() => PreviewSizeText);
            }
        }

        public string PreviewSizeText
        {
            get { return string.Format("{0:F0} px", _previewSize); }
        }

        private bool _isDarkPreviewBackground;
        public bool IsDarkPreviewBackground
        {
            get { return _isDarkPreviewBackground; }
            set
            {
                _isDarkPreviewBackground = value;
                NotifyOfPropertyChange(() => IsDarkPreviewBackground);
                NotifyOfPropertyChange(() => PreviewStageBackground);
                NotifyOfPropertyChange(() => BackgroundToggleText);
            }
        }

        public SolidColorBrush PreviewStageBackground
        {
            get
            {
                Color c = (Color)ColorConverter.ConvertFromString(IsDarkPreviewBackground ? "#2c2f36" : "#f8f6fa");
                return new SolidColorBrush(c);
            }
        }

        public string BackgroundToggleText
        {
            get { return IsDarkPreviewBackground ? "浅色背景" : "深色背景"; }
        }

        private string _statusMessage = "点击左侧任意图标即可在右侧放大并切换颜色预览。";
        public string StatusMessage
        {
            get { return _statusMessage; }
            set
            {
                _statusMessage = value;
                NotifyOfPropertyChange(() => StatusMessage);
            }
        }

        public string SelectedIconXaml
        {
            get
            {
                if (_selectedIcon == null || _selectedIcon.Category == null)
                {
                    return string.Empty;
                }

                return string.Format(
                    "<iconPacks:{0} Kind=\"{1}\" Foreground=\"{2}\" />",
                    _selectedIcon.Category.ControlTypeName,
                    _selectedIcon.Name,
                    _previewColorHex);
            }
        }

        public IconsPageViewModel()
        {
            _searchDebounceTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(220)
            };
            _searchDebounceTimer.Tick += OnSearchDebounceTick;

            PaginationBar.PageChanged += (s, e) => RenderCurrentPage();

            InitializeColorPresets();
            InitializeCategories();
        }

        private void InitializeColorPresets()
        {
            string[][] presets =
            {
                new[] { "Purple", "#b66dff" },
                new[] { "Dark", "#343a40" },
                new[] { "Info", "#198ae3" },
                new[] { "Success", "#1bcfb4" },
                new[] { "Danger", "#fe7c96" },
                new[] { "Warning", "#fed713" },
                new[] { "Orange", "#eb5a13" },
                new[] { "Red", "#ce2156" },
                new[] { "Gray", "#6c757d" },
                new[] { "Black", "#000000" },
                new[] { "White", "#ffffff" }
            };

            foreach (string[] p in presets)
            {
                ColorPresets.Add(new IconColorOption(p[0], p[1]));
            }

            if (TryParseBrush(_previewColorHex, out SolidColorBrush brush))
            {
                PreviewBrush = brush;
            }
            UpdateColorPresetSelection(_previewColorHex);
        }

        private void InitializeCategories()
        {
            List<IconPackCategory> discovered = new List<IconPackCategory>();
            AssemblyName[] referenced = typeof(PackIconControl).Assembly.GetReferencedAssemblies();

            foreach (AssemblyName asmName in referenced.Where(a =>
                a.Name.StartsWith("MahApps.Metro.IconPacks.", StringComparison.Ordinal)
                && !string.Equals(a.Name, "MahApps.Metro.IconPacks.Core", StringComparison.Ordinal)))
            {
                try
                {
                    Assembly asm = Assembly.Load(asmName);
                    Type[] types = asm.GetExportedTypes();

                    foreach (Type enumType in types.Where(t =>
                        t.IsEnum
                        && t.Name.StartsWith("PackIcon", StringComparison.Ordinal)
                        && t.Name.EndsWith("Kind", StringComparison.Ordinal)))
                    {
                        string shortName = enumType.Name
                            .Substring("PackIcon".Length, enumType.Name.Length - "PackIcon".Length - "Kind".Length);
                        string controlTypeName = "PackIcon" + shortName;

                        discovered.Add(new IconPackCategory(shortName, controlTypeName, enumType));
                    }
                }
                catch
                {
                    // 忽略无法加载的程序集
                }
            }

            foreach (IconPackCategory cat in discovered.OrderBy(c => c.DisplayName, StringComparer.OrdinalIgnoreCase))
            {
                Categories.Add(cat);
            }

            IconPackCategory defaultCategory = Categories.FirstOrDefault(c => string.Equals(c.DisplayName, "Material", StringComparison.OrdinalIgnoreCase))
                ?? Categories.FirstOrDefault();

            if (defaultCategory != null)
            {
                _selectedCategory = defaultCategory;
                NotifyOfPropertyChange(() => SelectedCategory);
                LoadCategoryIcons(defaultCategory);
            }
        }

        private void LoadCategoryIcons(IconPackCategory category)
        {
            if (category == null)
            {
                return;
            }

            List<IconEntryItem> items;
            if (!_iconCache.TryGetValue(category, out items))
            {
                items = new List<IconEntryItem>();
                Array values = Enum.GetValues(category.EnumType);
                foreach (object val in values)
                {
                    Enum enumVal = val as Enum;
                    if (enumVal == null)
                    {
                        continue;
                    }

                    string name = enumVal.ToString();
                    if (string.Equals(name, "None", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    items.Add(new IconEntryItem(enumVal, name, category));
                }

                _iconCache[category] = items;
            }

            ApplyFilterAndResetPage();
        }

        private void OnSearchDebounceTick(object sender, EventArgs e)
        {
            _searchDebounceTimer.Stop();
            ApplyFilterAndResetPage();
        }

        public void ClearSearch()
        {
            _searchDebounceTimer.Stop();
            if (!string.IsNullOrEmpty(_searchText))
            {
                _searchText = string.Empty;
                NotifyOfPropertyChange(() => SearchText);
                NotifyOfPropertyChange(() => HasSearchText);
                ApplyFilterAndResetPage();
            }
        }

        private void ApplyFilterAndResetPage()
        {
            if (_selectedCategory == null || !_iconCache.TryGetValue(_selectedCategory, out List<IconEntryItem> allItems))
            {
                _filteredIcons = new List<IconEntryItem>();
                VisibleIcons.Clear();
                PaginationBar.Update(0, IconsPerPage, 1);
                return;
            }

            if (string.IsNullOrWhiteSpace(_searchText))
            {
                _filteredIcons = allItems;
            }
            else
            {
                string keyword = _searchText.Trim();
                _filteredIcons = allItems
                    .Where(i => i.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }

            PaginationBar.ResetToFirstPage();
            RenderCurrentPage();

            if (_selectedIcon == null || _selectedIcon.Category != _selectedCategory)
            {
                SelectedIcon = VisibleIcons.FirstOrDefault();
            }

            StatusMessage = string.Format("类别 {0} 共 {1} 个图标（当前筛选 {2} 个）。",
                _selectedCategory.DisplayName, allItems.Count, _filteredIcons.Count);
        }

        private void RenderCurrentPage()
        {
            int page = PaginationBar.CurrentPage < 1 ? 1 : PaginationBar.CurrentPage;
            int total = _filteredIcons.Count;
            int skip = (page - 1) * IconsPerPage;

            VisibleIcons.Clear();
            foreach (IconEntryItem item in _filteredIcons.Skip(skip).Take(IconsPerPage))
            {
                VisibleIcons.Add(item);
            }

            PaginationBar.Update(total, IconsPerPage, page);
        }

        public void SelectIcon(IconEntryItem item)
        {
            if (item == null)
            {
                return;
            }

            SelectedIcon = item;
            StatusMessage = string.Format("已选中 {0}.{1}", item.Category.DisplayName, item.Name);
        }

        public void SelectColor(IconColorOption option)
        {
            if (option == null)
            {
                return;
            }

            PreviewColorHex = option.Hex;
            if (string.Equals(option.Hex, "#ffffff", StringComparison.OrdinalIgnoreCase))
            {
                IsDarkPreviewBackground = true;
            }
        }

        public void TogglePreviewBackground()
        {
            IsDarkPreviewBackground = !IsDarkPreviewBackground;
        }

        public void CopyIconName()
        {
            if (_selectedIcon == null)
            {
                return;
            }

            try
            {
                Clipboard.SetText(_selectedIcon.Name);
                StatusMessage = string.Format("已复制名称：{0}", _selectedIcon.Name);
            }
            catch (Exception ex)
            {
                StatusMessage = "复制失败：" + ex.Message;
            }
        }

        public void CopyIconXaml()
        {
            if (string.IsNullOrEmpty(SelectedIconXaml))
            {
                return;
            }

            try
            {
                Clipboard.SetText(SelectedIconXaml);
                StatusMessage = "已复制 XAML 代码到剪贴板。";
            }
            catch (Exception ex)
            {
                StatusMessage = "复制失败：" + ex.Message;
            }
        }

        private void UpdateColorPresetSelection(string hex)
        {
            foreach (IconColorOption option in ColorPresets)
            {
                option.IsSelected = string.Equals(option.Hex, hex, StringComparison.OrdinalIgnoreCase);
            }
        }

        private static bool TryParseBrush(string hex, out SolidColorBrush brush)
        {
            brush = null;
            if (string.IsNullOrWhiteSpace(hex))
            {
                return false;
            }

            try
            {
                object converted = ColorConverter.ConvertFromString(hex.Trim());
                if (converted is Color color)
                {
                    brush = new SolidColorBrush(color);
                    brush.Freeze();
                    return true;
                }
            }
            catch
            {
                // 用户输入未完成的 Hex 字符串时忽略
            }

            return false;
        }
    }
}
