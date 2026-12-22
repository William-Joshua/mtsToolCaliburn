using mtsToolCaliburn.Repositories.Abstractions;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Repositories.Api
{
    /// <summary>
    /// 基于 RestSharp 的 WebAPI 客户端默认实现（建议在 DI 容器中以 Singleton 方式注册）。
    /// </summary>
    public class RestApiClient : IApiClient, IDisposable
    {
        private readonly RestClient _client;
        private readonly bool _disposeClient;

        public RestApiClient()
            : this(new RestClient(), true)
        {
        }

        internal RestApiClient(RestClient client, bool disposeClient = false)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _disposeClient = disposeClient;
        }

        /// <summary>
        /// 使用指定 BaseUrl 和超时时间创建客户端实例（可在 AppBootstrapper 中通过 Instance 注册）。
        /// </summary>
        public static RestApiClient Create(string baseUrl, TimeSpan? timeout = null)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new ArgumentException("BaseUrl cannot be null or empty.", nameof(baseUrl));
            }

            RestClientOptions options = new RestClientOptions(baseUrl);
            if (timeout.HasValue)
            {
                options.Timeout = timeout.Value;
            }

            return new RestApiClient(new RestClient(options), true);
        }

        public void SetBearerToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return;
            }

            _client.AddDefaultHeader("Authorization", "Bearer " + token);
        }

        public void AddDefaultHeader(string name, string value)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Header name cannot be null or empty.", nameof(name));
            }

            _client.AddDefaultHeader(name, value ?? string.Empty);
        }

        public async Task<TResponse> GetAsync<TResponse>(
            string resource,
            IDictionary<string, string> queryParams = null,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            RestRequest request = new RestRequest(resource, Method.Get);
            if (queryParams != null)
            {
                foreach (KeyValuePair<string, string> kv in queryParams)
                {
                    request.AddQueryParameter(kv.Key, kv.Value);
                }
            }

            return await ExecuteAsync<TResponse>(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<TResponse> PostAsync<TRequest, TResponse>(
            string resource,
            TRequest payload,
            CancellationToken cancellationToken = default(CancellationToken)) where TRequest : class
        {
            RestRequest request = new RestRequest(resource, Method.Post);
            if (payload != null)
            {
                request.AddJsonBody(payload);
            }

            return await ExecuteAsync<TResponse>(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<TResponse> PutAsync<TRequest, TResponse>(
            string resource,
            TRequest payload,
            CancellationToken cancellationToken = default(CancellationToken)) where TRequest : class
        {
            RestRequest request = new RestRequest(resource, Method.Put);
            if (payload != null)
            {
                request.AddJsonBody(payload);
            }

            return await ExecuteAsync<TResponse>(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task DeleteAsync(
            string resource,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            RestRequest request = new RestRequest(resource, Method.Delete);
            RestResponse response = await _client.ExecuteAsync(request, cancellationToken).ConfigureAwait(false);
            EnsureSuccess(response, resource);
        }

        private async Task<TResponse> ExecuteAsync<TResponse>(RestRequest request, CancellationToken cancellationToken)
        {
            RestResponse<TResponse> response = await _client.ExecuteAsync<TResponse>(request, cancellationToken).ConfigureAwait(false);
            EnsureSuccess(response, request.Resource);
            return response.Data;
        }

        private static void EnsureSuccess(RestResponse response, string resource)
        {
            if (response.IsSuccessful)
            {
                return;
            }

            string message = string.Format(
                "API request failed ({0} {1}): {2}",
                (int)response.StatusCode,
                resource,
                !string.IsNullOrWhiteSpace(response.ErrorMessage) ? response.ErrorMessage : response.Content);

            throw new HttpRequestException(message, response.ErrorException);
        }

        public void Dispose()
        {
            if (_disposeClient)
            {
                _client.Dispose();
            }
        }
    }
}
