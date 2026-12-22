using mtsToolCaliburn.Repositories.Abstractions;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Repositories.Messaging
{
    /// <summary>
    /// 内存态消息队列占位实现，便于本地开发与无外部 MQ 环境下的联调测试。
    /// 后续对接 RabbitMQ / MQTT / Kafka 时，新增对应实现并在 AppBootstrapper 中替换注册即可。
    /// </summary>
    public class InMemoryMessageQueueClient : IMessageQueueClient
    {
        private readonly ConcurrentDictionary<string, List<Delegate>> _subscribers =
            new ConcurrentDictionary<string, List<Delegate>>(StringComparer.OrdinalIgnoreCase);
        private readonly object _syncRoot = new object();

        public bool IsConnected { get; private set; }

        public Task ConnectAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            IsConnected = true;
            return Task.CompletedTask;
        }

        public Task DisconnectAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            IsConnected = false;
            return Task.CompletedTask;
        }

        public Task PublishAsync<TMessage>(string topic, TMessage message, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (string.IsNullOrWhiteSpace(topic))
            {
                throw new ArgumentException("Topic cannot be null or empty.", nameof(topic));
            }

            List<Delegate> snapshot = null;
            lock (_syncRoot)
            {
                List<Delegate> handlers;
                if (_subscribers.TryGetValue(topic, out handlers) && handlers.Count > 0)
                {
                    snapshot = new List<Delegate>(handlers);
                }
            }

            if (snapshot != null)
            {
                foreach (Delegate handler in snapshot)
                {
                    Action<TMessage> typedHandler = handler as Action<TMessage>;
                    if (typedHandler != null)
                    {
                        typedHandler(message);
                    }
                }
            }

            return Task.CompletedTask;
        }

        public IDisposable Subscribe<TMessage>(string topic, Action<TMessage> handler)
        {
            if (string.IsNullOrWhiteSpace(topic))
            {
                throw new ArgumentException("Topic cannot be null or empty.", nameof(topic));
            }
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            lock (_syncRoot)
            {
                List<Delegate> handlers = _subscribers.GetOrAdd(topic, _ => new List<Delegate>());
                handlers.Add(handler);
            }

            return new SubscriptionToken(() => Unsubscribe(topic, handler));
        }

        private void Unsubscribe(string topic, Delegate handler)
        {
            lock (_syncRoot)
            {
                List<Delegate> handlers;
                if (_subscribers.TryGetValue(topic, out handlers))
                {
                    handlers.Remove(handler);
                }
            }
        }

        public void Dispose()
        {
            IsConnected = false;
            lock (_syncRoot)
            {
                _subscribers.Clear();
            }
        }

        private sealed class SubscriptionToken : IDisposable
        {
            private Action _onDispose;

            public SubscriptionToken(Action onDispose)
            {
                _onDispose = onDispose;
            }

            public void Dispose()
            {
                Action action = Interlocked.Exchange(ref _onDispose, null);
                if (action != null)
                {
                    action();
                }
            }
        }
    }
}
