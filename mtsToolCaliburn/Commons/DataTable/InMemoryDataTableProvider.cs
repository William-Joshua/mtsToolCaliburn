using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 基于内存集合的默认数据提供器：支持全局模糊搜索、多列条件过滤（Contains/Equals/Greater/Less 等）与分页切片。
    /// </summary>
    public class InMemoryDataTableProvider<T> : IDataTableProvider<T>
    {
        private readonly Func<CancellationToken, Task<IReadOnlyList<T>>> _loader;
        private readonly Func<T, string, bool> _customSearchPredicate;
        private readonly PropertyInfo[] _searchableProperties;
        private readonly Dictionary<string, PropertyInfo> _propertyMap;
        private IReadOnlyList<T> _cachedItems;

        public InMemoryDataTableProvider(
            Func<CancellationToken, Task<IReadOnlyList<T>>> loader,
            Func<T, string, bool> customSearchPredicate = null)
        {
            _loader = loader ?? throw new ArgumentNullException(nameof(loader));
            _customSearchPredicate = customSearchPredicate;
            _searchableProperties = typeof(T)
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
                .ToArray();
            _propertyMap = _searchableProperties.ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);
        }

        public void InvalidateCache()
        {
            _cachedItems = null;
        }

        public async Task<PagedResult<T>> QueryAsync(PagedRequest request, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (request == null)
            {
                request = new PagedRequest();
            }

            if (_cachedItems == null)
            {
                _cachedItems = await _loader(cancellationToken).ConfigureAwait(false) ?? new List<T>();
            }

            IEnumerable<T> query = _cachedItems;

            // 1. 全局搜索
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                string keyword = request.SearchText.Trim();
                query = query.Where(item => MatchesSearch(item, keyword));
            }

            // 2. 独立过滤行多列条件（AND 组合）
            if (request.ColumnFilters != null && request.ColumnFilters.Count > 0)
            {
                List<ColumnFilterCondition> activeFilters = request.ColumnFilters
                    .Where(f => f != null && !string.IsNullOrWhiteSpace(f.FieldName) && !string.IsNullOrWhiteSpace(f.Value))
                    .ToList();

                if (activeFilters.Count > 0)
                {
                    query = query.Where(item => MatchesAllColumnFilters(item, activeFilters));
                }
            }

            List<T> filtered = query.ToList();
            int totalCount = filtered.Count;

            if (request.PageSize <= 0)
            {
                return new PagedResult<T>(filtered, totalCount);
            }

            int pageIndex = request.PageIndex < 1 ? 1 : request.PageIndex;
            int skip = (pageIndex - 1) * request.PageSize;
            List<T> pageItems = filtered.Skip(skip).Take(request.PageSize).ToList();

            return new PagedResult<T>(pageItems, totalCount);
        }

        private bool MatchesSearch(T item, string keyword)
        {
            if (item == null)
            {
                return false;
            }

            if (_customSearchPredicate != null)
            {
                return _customSearchPredicate(item, keyword);
            }

            foreach (PropertyInfo prop in _searchableProperties)
            {
                object value = prop.GetValue(item, null);
                if (value != null && value.ToString().IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private bool MatchesAllColumnFilters(T item, List<ColumnFilterCondition> filters)
        {
            if (item == null)
            {
                return false;
            }

            foreach (ColumnFilterCondition filter in filters)
            {
                PropertyInfo prop;
                if (!_propertyMap.TryGetValue(filter.FieldName, out prop))
                {
                    continue;
                }

                object rawValue = prop.GetValue(item, null);
                if (!EvaluateCondition(rawValue, filter.Operator, filter.Value.Trim()))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool EvaluateCondition(object rawValue, FilterOperator op, string filterText)
        {
            string actualText = rawValue != null ? rawValue.ToString().Trim() : string.Empty;

            switch (op)
            {
                case FilterOperator.Contains:
                    return actualText.IndexOf(filterText, StringComparison.OrdinalIgnoreCase) >= 0;

                case FilterOperator.StartsWith:
                    return actualText.StartsWith(filterText, StringComparison.OrdinalIgnoreCase);

                case FilterOperator.EndsWith:
                    return actualText.EndsWith(filterText, StringComparison.OrdinalIgnoreCase);

                case FilterOperator.Equals:
                    int eqCompare;
                    if (TryCompareValues(rawValue, actualText, filterText, out eqCompare))
                    {
                        return eqCompare == 0;
                    }
                    return string.Equals(actualText, filterText, StringComparison.OrdinalIgnoreCase);

                case FilterOperator.NotEquals:
                    int neCompare;
                    if (TryCompareValues(rawValue, actualText, filterText, out neCompare))
                    {
                        return neCompare != 0;
                    }
                    return !string.Equals(actualText, filterText, StringComparison.OrdinalIgnoreCase);

                case FilterOperator.GreaterThan:
                    int gtCompare;
                    return TryCompareValues(rawValue, actualText, filterText, out gtCompare) && gtCompare > 0;

                case FilterOperator.GreaterOrEqual:
                    int geCompare;
                    return TryCompareValues(rawValue, actualText, filterText, out geCompare) && geCompare >= 0;

                case FilterOperator.LessThan:
                    int ltCompare;
                    return TryCompareValues(rawValue, actualText, filterText, out ltCompare) && ltCompare < 0;

                case FilterOperator.LessOrEqual:
                    int leCompare;
                    return TryCompareValues(rawValue, actualText, filterText, out leCompare) && leCompare <= 0;

                default:
                    return true;
            }
        }

        private static bool TryCompareValues(object rawValue, string actualText, string filterText, out int comparison)
        {
            // 1. 尝试数值/金额比较（兼容 "$1500"、"¥2,300"、"12.5" 等）
            decimal actualNum;
            decimal filterNum;
            if (TryParseNumber(actualText, out actualNum) && TryParseNumber(filterText, out filterNum))
            {
                comparison = actualNum.CompareTo(filterNum);
                return true;
            }

            // 2. 尝试日期比较（兼容 "2024/08/03"、"2024-08-03" 等）
            DateTime actualDate;
            DateTime filterDate;
            if (DateTime.TryParse(actualText, CultureInfo.InvariantCulture, DateTimeStyles.None, out actualDate)
                && DateTime.TryParse(filterText, CultureInfo.InvariantCulture, DateTimeStyles.None, out filterDate))
            {
                comparison = actualDate.CompareTo(filterDate);
                return true;
            }

            // 3. 回退到不区分大小写的字典序比较
            comparison = string.Compare(actualText, filterText, StringComparison.OrdinalIgnoreCase);
            return true;
        }

        private static bool TryParseNumber(string input, out decimal result)
        {
            result = 0m;
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            string cleaned = input.Trim()
                .Replace("$", string.Empty)
                .Replace("¥", string.Empty)
                .Replace("€", string.Empty)
                .Replace(",", string.Empty);

            return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
        }
    }
}
