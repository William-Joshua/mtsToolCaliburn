using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 表格可选行包装器：将业务数据行与勾选状态解耦，无需污染原始实体或 DTO。
    /// </summary>
    public class SelectableRow<TItem> : PropertyChangedBase
    {
        private readonly Action<SelectableRow<TItem>, bool> _onSelectionChanged;
        private bool _isSelected;
        private bool _suppressNotification;

        public TItem Data { get; private set; }

        public SelectableRow(TItem data, bool isSelected, Action<SelectableRow<TItem>, bool> onSelectionChanged)
        {
            Data = data;
            _isSelected = isSelected;
            _onSelectionChanged = onSelectionChanged;
        }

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

                if (!_suppressNotification && _onSelectionChanged != null)
                {
                    _onSelectionChanged(this, value);
                }
            }
        }

        internal void SetSelectedSilently(bool value)
        {
            if (_isSelected == value)
            {
                return;
            }

            _suppressNotification = true;
            try
            {
                _isSelected = value;
                NotifyOfPropertyChange(() => IsSelected);
            }
            finally
            {
                _suppressNotification = false;
            }
        }
    }

    /// <summary>
    /// 通用跨页多选状态管理器：
    /// 按主键（Key）独立维护所有分页的选中项，翻页、搜索、修改每页条数后自动还原勾选状态，
    /// 并实时计算三态表头（全选 / 部分选中 / 未选）以及跨页选中统计。
    /// </summary>
    public class CrossPageSelectionTracker<TItem, TKey> : PropertyChangedBase
    {
        private readonly Func<TItem, TKey> _keySelector;
        private readonly Dictionary<TKey, TItem> _selectedMap = new Dictionary<TKey, TItem>();
        private IList<SelectableRow<TItem>> _currentPageRows = new List<SelectableRow<TItem>>();

        public BindableCollection<TItem> SelectedItems { get; private set; }

        public CrossPageSelectionTracker(Func<TItem, TKey> keySelector)
        {
            _keySelector = keySelector ?? throw new ArgumentNullException(nameof(keySelector));
            SelectedItems = new BindableCollection<TItem>();
        }

        public int TotalSelectedCount
        {
            get { return _selectedMap.Count; }
        }

        public int CurrentPageSelectedCount
        {
            get
            {
                if (_currentPageRows == null)
                {
                    return 0;
                }
                return _currentPageRows.Count(r => r.IsSelected);
            }
        }

        public int OtherPagesSelectedCount
        {
            get
            {
                int diff = TotalSelectedCount - CurrentPageSelectedCount;
                return diff < 0 ? 0 : diff;
            }
        }

        private bool? _isCurrentPageAllSelected = false;
        /// <summary>
        /// 当前页三态全选状态：true=本页全选，false=本页未选，null=本页部分选中。
        /// </summary>
        public bool? IsCurrentPageAllSelected
        {
            get { return _isCurrentPageAllSelected; }
        }

        public bool IsSelected(TItem item)
        {
            if (item == null)
            {
                return false;
            }
            return _selectedMap.ContainsKey(_keySelector(item));
        }

        /// <summary>
        /// 翻页或重新查询后调用：根据跨页缓存还原当前页每一行的勾选状态。
        /// </summary>
        public List<SelectableRow<TItem>> WrapAndSyncPage(IEnumerable<TItem> pageItems)
        {
            List<SelectableRow<TItem>> rows = new List<SelectableRow<TItem>>();
            if (pageItems != null)
            {
                foreach (TItem item in pageItems)
                {
                    bool selected = _selectedMap.ContainsKey(_keySelector(item));
                    if (selected)
                    {
                        // 用最新拉取的数据对象刷新缓存引用
                        _selectedMap[_keySelector(item)] = item;
                    }
                    rows.Add(new SelectableRow<TItem>(item, selected, OnRowSelectionChanged));
                }
            }

            _currentPageRows = rows;
            RecalculateSummary();
            return rows;
        }

        /// <summary>
        /// 仅切换当前页全选 / 取消全选，不影响其他页已选中的行。
        /// </summary>
        public void SetCurrentPageSelection(bool selectAll)
        {
            if (_currentPageRows == null || _currentPageRows.Count == 0)
            {
                return;
            }

            foreach (SelectableRow<TItem> row in _currentPageRows)
            {
                row.SetSelectedSilently(selectAll);
                UpdateMap(row.Data, selectAll);
            }

            SyncSelectedCollection();
            RecalculateSummary();
        }

        /// <summary>
        /// 跨页全选（覆盖当前筛选集下的所有分页数据）。
        /// </summary>
        public void SelectAllAcrossPages(IEnumerable<TItem> allItems)
        {
            if (allItems != null)
            {
                foreach (TItem item in allItems)
                {
                    UpdateMap(item, true);
                }
            }

            if (_currentPageRows != null)
            {
                foreach (SelectableRow<TItem> row in _currentPageRows)
                {
                    row.SetSelectedSilently(_selectedMap.ContainsKey(_keySelector(row.Data)));
                }
            }

            SyncSelectedCollection();
            RecalculateSummary();
        }

        /// <summary>
        /// 移除单条已选项（支持在任意页直接取消另一页的选中项）。
        /// </summary>
        public void RemoveItem(TItem item)
        {
            if (item == null)
            {
                return;
            }

            TKey key = _keySelector(item);
            if (_selectedMap.Remove(key))
            {
                if (_currentPageRows != null)
                {
                    foreach (SelectableRow<TItem> row in _currentPageRows)
                    {
                        if (EqualityComparer<TKey>.Default.Equals(_keySelector(row.Data), key))
                        {
                            row.SetSelectedSilently(false);
                        }
                    }
                }

                SyncSelectedCollection();
                RecalculateSummary();
            }
        }

        /// <summary>
        /// 清空所有分页的选中记录。
        /// </summary>
        public void ClearAll()
        {
            _selectedMap.Clear();
            if (_currentPageRows != null)
            {
                foreach (SelectableRow<TItem> row in _currentPageRows)
                {
                    row.SetSelectedSilently(false);
                }
            }

            SyncSelectedCollection();
            RecalculateSummary();
        }

        /// <summary>
        /// 获取全部跨页选中行的数据快照列表。
        /// </summary>
        public List<TItem> GetSelectedSnapshot()
        {
            return _selectedMap.Values.ToList();
        }

        private void OnRowSelectionChanged(SelectableRow<TItem> row, bool isSelected)
        {
            UpdateMap(row.Data, isSelected);
            SyncSelectedCollection();
            RecalculateSummary();
        }

        private void UpdateMap(TItem item, bool isSelected)
        {
            if (item == null)
            {
                return;
            }

            TKey key = _keySelector(item);
            if (isSelected)
            {
                _selectedMap[key] = item;
            }
            else
            {
                _selectedMap.Remove(key);
            }
        }

        private void SyncSelectedCollection()
        {
            SelectedItems.IsNotifying = false;
            SelectedItems.Clear();
            SelectedItems.AddRange(_selectedMap.Values);
            SelectedItems.IsNotifying = true;
            SelectedItems.Refresh();
        }

        private void RecalculateSummary()
        {
            int pageCount = _currentPageRows != null ? _currentPageRows.Count : 0;
            int pageSelected = CurrentPageSelectedCount;

            if (pageCount == 0 || pageSelected == 0)
            {
                _isCurrentPageAllSelected = false;
            }
            else if (pageSelected == pageCount)
            {
                _isCurrentPageAllSelected = true;
            }
            else
            {
                _isCurrentPageAllSelected = null;
            }

            NotifyOfPropertyChange(() => IsCurrentPageAllSelected);
            NotifyOfPropertyChange(() => TotalSelectedCount);
            NotifyOfPropertyChange(() => CurrentPageSelectedCount);
            NotifyOfPropertyChange(() => OtherPagesSelectedCount);
        }
    }
}
