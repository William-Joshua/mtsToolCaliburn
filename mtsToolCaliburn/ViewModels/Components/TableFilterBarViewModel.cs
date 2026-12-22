using Caliburn.Micro;
using System;
using System.Collections.ObjectModel;
using System.Windows.Threading;

namespace mtsToolCaliburn.ViewModels.Components
{
    public class PageSizeOption
    {
        public string Label { get; set; }
        public int Value { get; set; }

        public PageSizeOption(string label, int value)
        {
            Label = label;
            Value = value;
        }

        public override string ToString()
        {
            return Label;
        }
    }

    /// <summary>
    /// 可复用表格过滤栏组件：包含每页条数选择、防抖全局搜索框、清空按钮以及自定义扩展筛选插槽。
    /// </summary>
    public class TableFilterBarViewModel : PropertyChangedBase
    {
        private readonly DispatcherTimer _debounceTimer;

        public event EventHandler FilterChanged;

        public ObservableCollection<PageSizeOption> PageSizeOptions { get; }

        private PageSizeOption _selectedPageSizeOption;
        public PageSizeOption SelectedPageSizeOption
        {
            get { return _selectedPageSizeOption; }
            set
            {
                if (_selectedPageSizeOption == value || value == null)
                {
                    return;
                }

                _selectedPageSizeOption = value;
                NotifyOfPropertyChange(() => SelectedPageSizeOption);
                RaiseFilterChanged();
            }
        }

        public int SelectedPageSizeValue
        {
            get { return _selectedPageSizeOption != null ? _selectedPageSizeOption.Value : 10; }
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get { return _searchText; }
            set
            {
                if (string.Equals(_searchText, value, StringComparison.Ordinal))
                {
                    return;
                }

                _searchText = value ?? string.Empty;
                NotifyOfPropertyChange(() => SearchText);
                NotifyOfPropertyChange(() => HasSearchText);

                // 防抖触发，避免每输入一个字符就发起一次查询
                _debounceTimer.Stop();
                _debounceTimer.Start();
            }
        }

        public bool HasSearchText
        {
            get { return !string.IsNullOrEmpty(_searchText); }
        }

        private object _extraFilterContent;
        /// <summary>
        /// 扩展筛选插槽：业务页面可注入自定义下拉框、日期选择等附加筛选控件。
        /// </summary>
        public object ExtraFilterContent
        {
            get { return _extraFilterContent; }
            set
            {
                _extraFilterContent = value;
                NotifyOfPropertyChange(() => ExtraFilterContent);
            }
        }

        public TableFilterBarViewModel()
        {
            PageSizeOptions = new ObservableCollection<PageSizeOption>
            {
                new PageSizeOption("5", 5),
                new PageSizeOption("10", 10),
                new PageSizeOption("15", 15),
                new PageSizeOption("All", 0)
            };

            _selectedPageSizeOption = PageSizeOptions[1];

            _debounceTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(280)
            };
            _debounceTimer.Tick += OnDebounceTick;
        }

        private void OnDebounceTick(object sender, EventArgs e)
        {
            _debounceTimer.Stop();
            RaiseFilterChanged();
        }

        public void ExecuteSearch()
        {
            _debounceTimer.Stop();
            RaiseFilterChanged();
        }

        public void ClearSearch()
        {
            _debounceTimer.Stop();
            if (!string.IsNullOrEmpty(_searchText))
            {
                _searchText = string.Empty;
                NotifyOfPropertyChange(() => SearchText);
                NotifyOfPropertyChange(() => HasSearchText);
                RaiseFilterChanged();
            }
        }

        private void RaiseFilterChanged()
        {
            EventHandler handler = FilterChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
