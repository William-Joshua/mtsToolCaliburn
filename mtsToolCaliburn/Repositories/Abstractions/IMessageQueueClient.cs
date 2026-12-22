using System;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Repositories.Abstractions
{
    /// <summary>
    /// 消息队列客户端抽象，用于后续对接 RabbitMQ / MQTT / Kafka 等消息中间件。
    /// </summary>
    public interface IMessageQueueClient : IDisposable
    {
        bool IsConnected { get; }

        Task ConnectAsync(CancellationToken cancellationToken = default(CancellationToken));

        Task DisconnectAsync(CancellationToken cancellationToken = default(CancellationToken));

        Task PublishAsync<TMessage>(string topic, TMessage message, CancellationToken cancellationToken = default(CancellationToken));

        IDisposable Subscribe<TMessage>(string topic, Action<TMessage> handler);
    }
}
