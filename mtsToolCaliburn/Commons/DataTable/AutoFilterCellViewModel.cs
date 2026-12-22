using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace mtsToolCaliburn.Commons.DataTable
{
    public class FilterOperatorOption
    {
        public FilterOperator Operator { get; }
        public string Symbol { get; }
        public string DisplayName { get; }

        public FilterOperatorOption(FilterOperator op, string symbol, string displayName)
        {
            Operator = op;
            Symbol = symbol;
            DisplayName = displayName;
        }

        public override string ToString()
        {
            return Symbol;
        }
    }

    /// <summary>
    /// 独立过滤行中每一列对应的筛选单元格模型（运算符选择 + 筛选值输入 + 清除）。
    /// </summary>
    public class AutoFilterCellViewModel : PropertyChangedBase
    {
        public static readonly IReadOnlyList<FilterOperatorOption> DefaultOperators = new List<FilterOperatorOption>
        {
            new FilterOperatorOption(FilterOperator.Contains, "∋", "Contains (包含)"),
            new FilterOperatorOption(FilterOperator.Equals, "=", "Equals (等于)"),
            new FilterOperatorOption(FilterOperator.NotEquals, "≠", "Not Equals (不等于)"),
            new FilterOperatorOption(FilterOperator.StartsWith, "a*", "Starts With (开头是)"),
            new FilterOperatorOption(FilterOperator.EndsWith, "*a", "Ends With (结尾是)"),
            new FilterOperatorOption(FilterOperator.GreaterThan, ">", "Greater Than (大于)"),
            new FilterOperatorOption(FilterOperator.GreaterOrEqual, "≥", "Greater Or Equal (大于等于)"),
            new FilterOperatorOption(FilterOperator.LessThan, "<", "Less Than (小于)"),
            new FilterOperatorOption(FilterOperator.LessOrEqual, "≤", "Less Or Equal (小于等于)")
        }.AsReadOnly();

        private readonly DispatcherTimer _debounceTimer;

        public event EventHandler FilterChanged;

        public DataGridColumn Column { get; }
        public string FieldName { get; }
        public bool IsFilterable { get; }
        public IReadOnlyList<FilterOperatorOption> AvailableOperators { get { return DefaultOperators; } }
        public ICommand ClearCommand { get; }

        private FilterOperatorOption _selectedOperator;
        public FilterOperatorOption SelectedOperator
        {
            get { return _selectedOperator; }
            set
            {
                if (_selectedOperator == value || value == null)
                {
                    return;
                }

                _selectedOperator = value;
                NotifyOfPropertyChange(() => SelectedOperator);

                if (HasFilterText)
                {
                    RaiseFilterChanged();
                }
            }
        }

        private string _filterText = string.Empty;
        public string FilterText
        {
            get { return _filterText; }
            set
            {
                string next = value ?? string.Empty;
                if (string.Equals(_filterText, next, StringComparison.Ordinal))
                {
                    return;
                }

                _filterText = next;
                NotifyOfPropertyChange(() => FilterText);
                NotifyOfPropertyChange(() => HasFilterText);

                _debounceTimer.Stop();
                _debounceTimer.Start();
            }
        }

        public bool HasFilterText
        {
            get { return !string.IsNullOrEmpty(_filterText); }
        }

        public AutoFilterCellViewModel(DataGridColumn column, string fieldName, bool isFilterable, FilterOperator defaultOperator)
        {
            Column = column;
            FieldName = fieldName ?? string.Empty;
            IsFilterable = isFilterable && !string.IsNullOrWhiteSpace(FieldName);
            _selectedOperator = DefaultOperators.FirstOrDefault(o => o.Operator == defaultOperator) ?? DefaultOperators[0];

            ClearCommand = new SimpleRelayCommand(Clear);

            _debounceTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(260)
            };
            _debounceTimer.Tick += OnDebounceTick;
        }

        public ColumnFilterCondition ToCondition()
        {
            if (!IsFilterable || string.IsNullOrWhiteSpace(FilterText))
            {
                return null;
            }

            return new ColumnFilterCondition(FieldName, SelectedOperator.Operator, FilterText.Trim());
        }

        public void Clear()
        {
            _debounceTimer.Stop();
            if (!string.IsNullOrEmpty(_filterText))
            {
                _filterText = string.Empty;
                NotifyOfPropertyChange(() => FilterText);
                NotifyOfPropertyChange(() => HasFilterText);
                RaiseFilterChanged();
            }
        }

        private void OnDebounceTick(object sender, EventArgs e)
        {
            _debounceTimer.Stop();
            RaiseFilterChanged();
        }

        private void RaiseFilterChanged()
        {
            EventHandler handler = FilterChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private sealed class SimpleRelayCommand : ICommand
        {
            private readonly System.Action _execute;

            public SimpleRelayCommand(System.Action execute)
            {
                _execute = execute;
            }

            public event EventHandler CanExecuteChanged { add { } remove { } }

            public bool CanExecute(object parameter)
            {
                return true;
            }

            public void Execute(object parameter)
            {
                if (_execute != null)
                {
                    _execute();
                }
            }
        }
    }
}
