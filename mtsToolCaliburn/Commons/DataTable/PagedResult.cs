using System.Collections.Generic;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 通用表格分页查询结果。
    /// </summary>
    public class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; set; }

        public int TotalCount { get; set; }

        public PagedResult(IReadOnlyList<T> items, int totalCount)
        {
            Items = items ?? new List<T>();
            TotalCount = totalCount;
        }
    }
}
