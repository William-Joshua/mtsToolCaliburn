using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 独立过滤行附加行为：自动根据 DataGrid.Columns 生成对齐的过滤单元格，并将多列条件推送给 IDataTableController。
    /// </summary>
    public static class AutoFilterBehavior
    {
        public static readonly DependencyProperty ControllerProperty =
            DependencyProperty.RegisterAttached(
                "Controller",
                typeof(IDataTableController),
                typeof(AutoFilterBehavior),
                new PropertyMetadata(null, OnControllerChanged));

        public static IDataTableController GetController(DependencyObject obj)
        {
            return (IDataTableController)obj.GetValue(ControllerProperty);
        }

        public static void SetController(DependencyObject obj, IDataTableController value)
        {
            obj.SetValue(ControllerProperty, value);
        }

        public static readonly DependencyProperty FilterCellsProperty =
            DependencyProperty.RegisterAttached(
                "FilterCells",
                typeof(ObservableCollection<AutoFilterCellViewModel>),
                typeof(AutoFilterBehavior),
                new PropertyMetadata(null));

        public static ObservableCollection<AutoFilterCellViewModel> GetFilterCells(DependencyObject obj)
        {
            return (ObservableCollection<AutoFilterCellViewModel>)obj.GetValue(FilterCellsProperty);
        }

        public static void SetFilterCells(DependencyObject obj, ObservableCollection<AutoFilterCellViewModel> value)
        {
            obj.SetValue(FilterCellsProperty, value);
        }

        public static readonly DependencyProperty IsFilterableProperty =
            DependencyProperty.RegisterAttached(
                "IsFilterable",
                typeof(bool),
                typeof(AutoFilterBehavior),
                new PropertyMetadata(true));

        public static bool GetIsFilterable(DependencyObject obj)
        {
            return (bool)obj.GetValue(IsFilterableProperty);
        }

        public static void SetIsFilterable(DependencyObject obj, bool value)
        {
            obj.SetValue(IsFilterableProperty, value);
        }

        public static readonly DependencyProperty FieldNameProperty =
            DependencyProperty.RegisterAttached(
                "FieldName",
                typeof(string),
                typeof(AutoFilterBehavior),
                new PropertyMetadata(null));

        public static string GetFieldName(DependencyObject obj)
        {
            return (string)obj.GetValue(FieldNameProperty);
        }

        public static void SetFieldName(DependencyObject obj, string value)
        {
            obj.SetValue(FieldNameProperty, value);
        }

        public static readonly DependencyProperty DefaultOperatorProperty =
            DependencyProperty.RegisterAttached(
                "DefaultOperator",
                typeof(FilterOperator),
                typeof(AutoFilterBehavior),
                new PropertyMetadata(FilterOperator.Contains));

        public static FilterOperator GetDefaultOperator(DependencyObject obj)
        {
            return (FilterOperator)obj.GetValue(DefaultOperatorProperty);
        }

        public static void SetDefaultOperator(DependencyObject obj, FilterOperator value)
        {
            obj.SetValue(DefaultOperatorProperty, value);
        }

        private static void OnControllerChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            DataGrid dataGrid = d as DataGrid;
            if (dataGrid == null)
            {
                return;
            }

            if (e.OldValue != null)
            {
                dataGrid.Columns.CollectionChanged -= OnColumnsCollectionChanged;
                dataGrid.Loaded -= OnDataGridLoaded;
            }

            if (e.NewValue != null)
            {
                dataGrid.Columns.CollectionChanged += OnColumnsCollectionChanged;
                dataGrid.Loaded += OnDataGridLoaded;
                RebuildFilterCells(dataGrid);
            }
        }

        private static void OnDataGridLoaded(object sender, RoutedEventArgs e)
        {
            DataGrid dataGrid = sender as DataGrid;
            if (dataGrid != null && GetFilterCells(dataGrid) == null)
            {
                RebuildFilterCells(dataGrid);
            }
        }

        private static void OnColumnsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // 当列集合动态变化时，会在 Loaded 或下一次触发时同步
        }

        public static void RefreshFilterCells(DataGrid dataGrid)
        {
            if (dataGrid == null)
            {
                return;
            }

            RebuildFilterCells(dataGrid);
        }

        private static void RebuildFilterCells(DataGrid dataGrid)
        {
            ObservableCollection<AutoFilterCellViewModel> cells = new ObservableCollection<AutoFilterCellViewModel>();

            foreach (DataGridColumn column in dataGrid.Columns)
            {
                bool isFilterable = GetIsFilterable(column);
                string fieldName = ResolveFieldName(column);
                FilterOperator defaultOp = GetDefaultOperator(column);

                AutoFilterCellViewModel cell = new AutoFilterCellViewModel(column, fieldName, isFilterable, defaultOp);
                cell.FilterChanged += (s, args) => PushFiltersToController(dataGrid);
                cells.Add(cell);
            }

            SetFilterCells(dataGrid, cells);
        }

        private static string ResolveFieldName(DataGridColumn column)
        {
            string explicitField = GetFieldName(column);
            if (!string.IsNullOrWhiteSpace(explicitField))
            {
                return explicitField;
            }

            DataGridBoundColumn boundColumn = column as DataGridBoundColumn;
            if (boundColumn != null)
            {
                Binding binding = boundColumn.Binding as Binding;
                if (binding != null && binding.Path != null)
                {
                    return binding.Path.Path;
                }
            }

            return null;
        }

        private static void PushFiltersToController(DataGrid dataGrid)
        {
            IDataTableController controller = GetController(dataGrid);
            ObservableCollection<AutoFilterCellViewModel> cells = GetFilterCells(dataGrid);
            if (controller == null || cells == null)
            {
                return;
            }

            List<ColumnFilterCondition> conditions = new List<ColumnFilterCondition>();
            foreach (AutoFilterCellViewModel cell in cells)
            {
                ColumnFilterCondition cond = cell.ToCondition();
                if (cond != null)
                {
                    conditions.Add(cond);
                }
            }

            controller.ApplyColumnFilters(conditions);
        }
    }
}
