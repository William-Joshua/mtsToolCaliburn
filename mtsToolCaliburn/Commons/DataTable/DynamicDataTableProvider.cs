using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 面向动态列数据行(DynamicTableRow)的数据提供器，支持全局搜索、多列条件过滤与分页。
    /// </summary>
    public class DynamicDataTableProvider : IDataTableProvider<DynamicTableRow>
    {
        private IReadOnlyList<DynamicTableRow> _rows = new List<DynamicTableRow>();

        public void SetSource(IReadOnlyList<DynamicTableRow> rows)
        {
            _rows = rows ?? new List<DynamicTableRow>();
        }

        public Task<PagedResult<DynamicTableRow>> QueryAsync(PagedRequest request, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (request == null)
            {
                request = new PagedRequest();
            }

            IEnumerable<DynamicTableRow> query = _rows;

            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                string keyword = request.SearchText.Trim();
                query = query.Where(row => MatchesGlobalSearch(row, keyword));
            }

            if (request.ColumnFilters != null && request.ColumnFilters.Count > 0)
            {
                List<ColumnFilterCondition> activeFilters = request.ColumnFilters
                    .Where(f => f != null && !string.IsNullOrWhiteSpace(f.FieldName) && !string.IsNullOrWhiteSpace(f.Value))
                    .ToList();

                if (activeFilters.Count > 0)
                {
                    query = query.Where(row => MatchesAllColumnFilters(row, activeFilters));
                }
            }

            List<DynamicTableRow> filtered = query.ToList();
            int totalCount = filtered.Count;

            if (request.PageSize <= 0)
            {
                return Task.FromResult(new PagedResult<DynamicTableRow>(filtered, totalCount));
            }

            int pageIndex = request.PageIndex < 1 ? 1 : request.PageIndex;
            int skip = (pageIndex - 1) * request.PageSize;
            List<DynamicTableRow> pageItems = filtered.Skip(skip).Take(request.PageSize).ToList();

            return Task.FromResult(new PagedResult<DynamicTableRow>(pageItems, totalCount));
        }

        private static bool MatchesGlobalSearch(DynamicTableRow row, string keyword)
        {
            if (row == null)
            {
                return false;
            }

            foreach (object value in row.Values)
            {
                if (value != null && value.ToString().IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool MatchesAllColumnFilters(DynamicTableRow row, List<ColumnFilterCondition> filters)
        {
            if (row == null)
            {
                return false;
            }

            foreach (ColumnFilterCondition filter in filters)
            {
                object rawValue = row[filter.FieldName];
                if (!FilterConditionEvaluator.Evaluate(rawValue, filter.Operator, filter.Value.Trim()))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
