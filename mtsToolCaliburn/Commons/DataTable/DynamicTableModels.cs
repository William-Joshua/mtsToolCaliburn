using Caliburn.Micro;
using System;
using System.Collections.Generic;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 来自数据库/接口的动态列元数据定义（表头、字段名、列宽、默认过滤运算符等）。
    /// </summary>
    public class DynamicColumnSchema
    {
        public string FieldName { get; set; }
        public string Header { get; set; }
        public double? Width { get; set; }
        public bool IsFilterable { get; set; } = true;
        public FilterOperator DefaultOperator { get; set; } = FilterOperator.Contains;

        public DynamicColumnSchema()
        {
        }

        public DynamicColumnSchema(
            string fieldName,
            string header,
            double? width = null,
            FilterOperator defaultOperator = FilterOperator.Contains,
            bool isFilterable = true)
        {
            FieldName = fieldName;
            Header = header;
            Width = width;
            DefaultOperator = defaultOperator;
            IsFilterable = isFilterable;
        }
    }

    /// <summary>
    /// 动态数据行：通过字符串索引器暴露字段值，供 WPF Binding("[FieldName]") 直接绑定；
    /// 同时支持携带数据库下发的子表表头(DetailColumns)与子表行数据(DetailRows)。
    /// </summary>
    public class DynamicTableRow : PropertyChangedBase
    {
        private readonly Dictionary<string, object> _values;

        public DynamicTableRow(
            IDictionary<string, object> values = null,
            IReadOnlyList<DynamicColumnSchema> detailColumns = null,
            IReadOnlyList<DynamicTableRow> detailRows = null)
        {
            _values = values != null
                ? new Dictionary<string, object>(values, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            DetailColumns = detailColumns ?? new List<DynamicColumnSchema>();
            DetailRows = detailRows ?? new List<DynamicTableRow>();
        }

        public object this[string fieldName]
        {
            get
            {
                if (string.IsNullOrEmpty(fieldName))
                {
                    return null;
                }

                object value;
                return _values.TryGetValue(fieldName, out value) ? value : null;
            }
            set
            {
                if (!string.IsNullOrEmpty(fieldName))
                {
                    _values[fieldName] = value;
                }
            }
        }

        public IEnumerable<object> Values
        {
            get { return _values.Values; }
        }

        public IReadOnlyList<DynamicColumnSchema> DetailColumns { get; set; }

        public IReadOnlyList<DynamicTableRow> DetailRows { get; set; }

        public bool HasDetails
        {
            get { return DetailRows != null && DetailRows.Count > 0; }
        }

        private bool _isExpanded;
        public bool IsExpanded
        {
            get { return _isExpanded; }
            set
            {
                if (_isExpanded == value)
                {
                    return;
                }

                _isExpanded = value;
                NotifyOfPropertyChange(() => IsExpanded);
            }
        }
    }

    /// <summary>
    /// 数据库/接口返回的动态表格完整结果（列元数据 + 行数据）。
    /// </summary>
    public class DynamicTableSchemaResult
    {
        public string TableName { get; set; }
        public IReadOnlyList<DynamicColumnSchema> Columns { get; set; }
        public IReadOnlyList<DynamicTableRow> Rows { get; set; }

        public DynamicTableSchemaResult(
            string tableName,
            IReadOnlyList<DynamicColumnSchema> columns,
            IReadOnlyList<DynamicTableRow> rows)
        {
            TableName = tableName;
            Columns = columns ?? new List<DynamicColumnSchema>();
            Rows = rows ?? new List<DynamicTableRow>();
        }
    }
}
