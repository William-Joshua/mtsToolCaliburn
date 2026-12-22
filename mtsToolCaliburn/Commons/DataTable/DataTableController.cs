using Caliburn.Micro;
using mtsToolCaliburn.ViewModels.Components;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 面向 UI 绑定与独立过滤行行为的非泛型控制器接口。
    /// </summary>
    public interface IDataTableController
    {
        void ApplyColumnFilters(IEnumerable<ColumnFilterCondition> conditions);
    }

    /// <summary>
    /// 通用表格控制器：将数据源(IDataTableProvider)、过滤栏(TableFilterBar)、独立过滤行(ColumnFilters)与分页栏(PaginationBar)解耦组合。
    /// 业务页面只需持有此控制器并绑定 Items / FilterBar / PaginationBar 即可。
    /// </summary>
    public class DataTableController<T> : PropertyChangedBase, IDataTableController
    {
        private readonly IDataTableProvider<T> _provider;
        private CancellationTokenSource _queryCts;
        private List<ColumnFilterCondition> _columnFilters = new List<ColumnFilterCondition>();

        public TableFilterBarViewModel FilterBar { get; }
        public PaginationBarViewModel PaginationBar { get; }

        private ObservableCollection<T> _items = new ObservableCollection<T>();
        public ObservableCollection<T> Items
        {
            get { return _items; }
            private set
            {
                _items = value;
                NotifyOfPropertyChange(() => Items);
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get { return _isLoading; }
            private set
            {
                _isLoading = value;
                NotifyOfPropertyChange(() => IsLoading);
            }
        }

        public DataTableController(
            IDataTableProvider<T> provider,
            TableFilterBarViewModel filterBar = null,
            PaginationBarViewModel paginationBar = null)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            FilterBar = filterBar ?? new TableFilterBarViewModel();
            PaginationBar = paginationBar ?? new PaginationBarViewModel();

            FilterBar.FilterChanged += OnFilterChanged;
            PaginationBar.PageChanged += OnPageChanged;
        }

        public async void ApplyColumnFilters(IEnumerable<ColumnFilterCondition> conditions)
        {
            _columnFilters = conditions != null
                ? new List<ColumnFilterCondition>(conditions)
                : new List<ColumnFilterCondition>();

            PaginationBar.ResetToFirstPage();
            await RefreshAsync();
        }

        private async void OnFilterChanged(object sender, EventArgs e)
        {
            PaginationBar.ResetToFirstPage();
            await RefreshAsync();
        }

        private async void OnPageChanged(object sender, EventArgs e)
        {
            await RefreshAsync();
        }

        public async Task RefreshAsync(CancellationToken externalToken = default(CancellationToken))
        {
            if (_queryCts != null)
            {
                _queryCts.Cancel();
                _queryCts.Dispose();
            }

            _queryCts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
            CancellationToken token = _queryCts.Token;

            IsLoading = true;
            try
            {
                PagedRequest request = new PagedRequest
                {
                    PageIndex = PaginationBar.CurrentPage,
                    PageSize = FilterBar.SelectedPageSizeValue,
                    SearchText = FilterBar.SearchText,
                    ColumnFilters = new List<ColumnFilterCondition>(_columnFilters)
                };

                PagedResult<T> result = await _provider.QueryAsync(request, token);
                if (token.IsCancellationRequested)
                {
                    return;
                }

                Items = new ObservableCollection<T>(result.Items);
                PaginationBar.Update(result.TotalCount, request.PageSize, request.PageIndex);
            }
            catch (OperationCanceledException)
            {
                // 忽略被新查询取消的旧请求
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
