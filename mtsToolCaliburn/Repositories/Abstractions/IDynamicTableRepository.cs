using mtsToolCaliburn.Commons.DataTable;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Repositories.Abstractions
{
    /// <summary>
    /// 动态元数据表格仓储接口：返回来自数据库/后端的表头结构（Columns）与动态行数据（Rows）。
    /// </summary>
    public interface IDynamicTableRepository
    {
        Task<IReadOnlyList<string>> GetAvailableTablesAsync(CancellationToken cancellationToken = default(CancellationToken));

        Task<DynamicTableSchemaResult> LoadTableAsync(string tableName, CancellationToken cancellationToken = default(CancellationToken));
    }
}
