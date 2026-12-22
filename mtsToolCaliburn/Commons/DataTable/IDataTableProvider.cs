using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 通用表格数据提供接口。业务侧可按需实现内存查询、数据库查询或 WebAPI 远程分页查询。
    /// </summary>
    public interface IDataTableProvider<T>
    {
        Task<PagedResult<T>> QueryAsync(PagedRequest request, CancellationToken cancellationToken = default(CancellationToken));
    }
}
