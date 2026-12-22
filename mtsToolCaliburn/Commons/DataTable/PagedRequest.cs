using System.Collections.Generic;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 通用表格查询请求参数（同时兼容内存分页与 WebAPI 服务端分页）。
    /// </summary>
    public class PagedRequest
    {
        /// <summary>
        /// 当前页码（从 1 开始）。
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页条数；小于等于 0 表示显示全部。
        /// </summary>
        public int PageSize { get; set; } = 10;

        /// <summary>
        /// 全局搜索关键词。
        /// </summary>
        public string SearchText { get; set; } = string.Empty;

        /// <summary>
        /// 独立过滤行的多列条件集合（与逻辑 AND 组合）。
        /// </summary>
        public List<ColumnFilterCondition> ColumnFilters { get; set; } = new List<ColumnFilterCondition>();

        /// <summary>
        /// 排序字段名（可选）。
        /// </summary>
        public string SortField { get; set; }

        /// <summary>
        /// 是否升序排序。
        /// </summary>
        public bool IsAscending { get; set; } = true;
    }
}
