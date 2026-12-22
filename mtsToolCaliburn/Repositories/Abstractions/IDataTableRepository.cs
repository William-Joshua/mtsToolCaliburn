using mtsToolCaliburn.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Repositories.Abstractions
{
    /// <summary>
    /// DataTable 示例数据仓储接口，后续可无缝切换至 WebAPI 或数据库实现。
    /// </summary>
    public interface IDataTableRepository
    {
        Task<IReadOnlyList<DataTableEntry>> GetAllAsync(CancellationToken cancellationToken = default(CancellationToken));
    }
}
