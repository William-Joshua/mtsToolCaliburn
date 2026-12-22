using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 动态列附加行为：根据来自数据库/接口的 DynamicColumnSchema 集合自动生成 DataGrid 列与数据绑定，
    /// 并同步刷新独立首行过滤行（AutoFilterBehavior）。
    /// </summary>
    public static class DynamicColumnsBehavior
    {
        public static readonly DependencyProperty ColumnsProperty =
            DependencyProperty.RegisterAttached(
                "Columns",
                typeof(IEnumerable<DynamicColumnSchema>),
                typeof(DynamicColumnsBehavior),
                new PropertyMetadata(null, OnColumnsChanged));

        public static IEnumerable<DynamicColumnSchema> GetColumns(DependencyObject obj)
        {
            return (IEnumerable<DynamicColumnSchema>)obj.GetValue(ColumnsProperty);
        }

        public static void SetColumns(DependencyObject obj, IEnumerable<DynamicColumnSchema> value)
        {
            obj.SetValue(ColumnsProperty, value);
        }

        public static readonly DependencyProperty EnableRowDetailsToggleProperty =
            DependencyProperty.RegisterAttached(
                "EnableRowDetailsToggle",
                typeof(bool),
                typeof(DynamicColumnsBehavior),
                new PropertyMetadata(false));

        public static bool GetEnableRowDetailsToggle(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableRowDetailsToggleProperty);
        }

        public static void SetEnableRowDetailsToggle(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableRowDetailsToggleProperty, value);
        }

        private static void OnColumnsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DataGrid dataGrid = d as DataGrid;
            if (dataGrid == null)
            {
                return;
            }

            dataGrid.Columns.Clear();

            // 如果启用了行首展开子表箭头，自动在第一列插入 '>' 切换列
            if (GetEnableRowDetailsToggle(dataGrid))
            {
                DataTemplate toggleTemplate = Application.Current != null
                    ? Application.Current.TryFindResource("RowExpandColumnCellTemplate") as DataTemplate
                    : null;

                DataGridTemplateColumn expandColumn = new DataGridTemplateColumn
                {
                    Header = string.Empty,
                    Width = new DataGridLength(36),
                    CanUserResize = false,
                    CanUserSort = false,
                    CellTemplate = toggleTemplate
                };

                AutoFilterBehavior.SetIsFilterable(expandColumn, false);
                dataGrid.Columns.Add(expandColumn);
            }

            IEnumerable<DynamicColumnSchema> schemas = e.NewValue as IEnumerable<DynamicColumnSchema>;
            if (schemas != null)
            {
                foreach (DynamicColumnSchema schema in schemas)
                {
                    if (schema == null || string.IsNullOrWhiteSpace(schema.FieldName))
                    {
                        continue;
                    }

                    DataGridTextColumn column = new DataGridTextColumn
                    {
                        Header = !string.IsNullOrWhiteSpace(schema.Header) ? schema.Header : schema.FieldName,
                        Binding = new Binding("[" + schema.FieldName + "]"),
                        Width = schema.Width.HasValue
                            ? new DataGridLength(schema.Width.Value)
                            : new DataGridLength(1, DataGridLengthUnitType.Star)
                    };

                    AutoFilterBehavior.SetFieldName(column, schema.FieldName);
                    AutoFilterBehavior.SetIsFilterable(column, schema.IsFilterable);
                    AutoFilterBehavior.SetDefaultOperator(column, schema.DefaultOperator);

                    dataGrid.Columns.Add(column);
                }
            }

            // 同步重建首行独立过滤行
            AutoFilterBehavior.RefreshFilterCells(dataGrid);
        }
    }
}
