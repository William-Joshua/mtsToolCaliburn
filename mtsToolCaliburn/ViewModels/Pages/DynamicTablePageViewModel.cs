using Caliburn.Micro;
using mtsToolCaliburn.Commons.DataTable;
using mtsToolCaliburn.Repositories.Abstractions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// 元数据驱动动态表格页：表头(Columns)、数据绑定与行数据全部来自数据库/仓储，XAML 无需手写任何列定义。
    /// </summary>
    public class DynamicTablePageViewModel : Screen
    {
        private readonly IDynamicTableRepository _repository;
        private readonly DynamicDataTableProvider _provider;
        private bool _isInitialized;

        public DataTableController<DynamicTableRow> Table { get; }

        public ObservableCollection<string> AvailableTables { get; } = new ObservableCollection<string>();

        private string _selectedTableName;
        public string SelectedTableName
        {
            get { return _selectedTableName; }
            set
            {
                if (string.Equals(_selectedTableName, value, StringComparison.Ordinal))
                {
                    return;
                }

                _selectedTableName = value;
                NotifyOfPropertyChange(() => SelectedTableName);

                if (_isInitialized && !string.IsNullOrWhiteSpace(_selectedTableName))
                {
                    Task _ = LoadSelectedTableAsync(_selectedTableName);
                }
            }
        }

        private IReadOnlyList<DynamicColumnSchema> _columns = new List<DynamicColumnSchema>();
        public IReadOnlyList<DynamicColumnSchema> Columns
        {
            get { return _columns; }
            private set
            {
                _columns = value;
                NotifyOfPropertyChange(() => Columns);
            }
        }

        private string _schemaSummary = "表头与列绑定完全由数据库元数据自动生成";
        public string SchemaSummary
        {
            get { return _schemaSummary; }
            set
            {
                _schemaSummary = value;
                NotifyOfPropertyChange(() => SchemaSummary);
            }
        }

        public DynamicTablePageViewModel(IDynamicTableRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _provider = new DynamicDataTableProvider();
            Table = new DataTableController<DynamicTableRow>(_provider);
        }

        protected override async Task OnActivatedAsync(CancellationToken cancellationToken)
        {
            await base.OnActivatedAsync(cancellationToken);

            if (!_isInitialized)
            {
                IReadOnlyList<string> tables = await _repository.GetAvailableTablesAsync(cancellationToken);
                AvailableTables.Clear();
                foreach (string name in tables)
                {
                    AvailableTables.Add(name);
                }

                _isInitialized = true;

                if (AvailableTables.Count > 0)
                {
                    _selectedTableName = AvailableTables[0];
                    NotifyOfPropertyChange(() => SelectedTableName);
                    await LoadSelectedTableAsync(_selectedTableName, cancellationToken);
                }
            }
        }

        public async Task ReloadCurrentTable()
        {
            if (!string.IsNullOrWhiteSpace(SelectedTableName))
            {
                await LoadSelectedTableAsync(SelectedTableName);
            }
        }

        private async Task LoadSelectedTableAsync(string tableName, CancellationToken cancellationToken = default(CancellationToken))
        {
            DynamicTableSchemaResult schemaResult = await _repository.LoadTableAsync(tableName, cancellationToken);
            if (schemaResult == null)
            {
                return;
            }

            // 清空上一张表的列过滤条件并重置分页
            Table.ApplyColumnFilters(null);
            _provider.SetSource(schemaResult.Rows);

            // 更新 Columns 将自动触发 DynamicColumnsBehavior 重建 DataGrid 列与独立首行过滤行
            Columns = schemaResult.Columns;

            SchemaSummary = string.Format(
                "当前数据表：{0} | 动态生成 {1} 列 | 共 {2} 条记录",
                schemaResult.TableName,
                schemaResult.Columns.Count,
                schemaResult.Rows.Count);

            await Table.RefreshAsync(cancellationToken);
        }
    }
}
