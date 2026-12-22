using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Repositories.Abstractions
{
    /// <summary>
    /// WebAPI 请求客户端抽象，用于统一管理 BaseUrl、认证头、查询参数与序列化策略。
    /// </summary>
    public interface IApiClient
    {
        void SetBearerToken(string token);

        void AddDefaultHeader(string name, string value);

        Task<TResponse> GetAsync<TResponse>(
            string resource,
            IDictionary<string, string> queryParams = null,
            CancellationToken cancellationToken = default(CancellationToken));

        Task<TResponse> PostAsync<TRequest, TResponse>(
            string resource,
            TRequest payload,
            CancellationToken cancellationToken = default(CancellationToken)) where TRequest : class;

        Task<TResponse> PutAsync<TRequest, TResponse>(
            string resource,
            TRequest payload,
            CancellationToken cancellationToken = default(CancellationToken)) where TRequest : class;

        Task DeleteAsync(
            string resource,
            CancellationToken cancellationToken = default(CancellationToken));
    }
}
