# Repositories 数据访问层说明

本目录用于封装所有外部数据与消息通道访问，与 ViewModel 通过接口解耦，并统一在 `AppBootstrapper.ConfigureRepositories()` 中注册到 Caliburn.Micro `SimpleContainer`。

## 目录职责

- `Abstractions/`：仓储与通信客户端接口定义（`IApiClient`、`IMessageQueueClient`、`INavigationMenuRepository`、`IDataTableRepository` 等）。
- `Api/`：基于 HTTP/REST 的 WebAPI 客户端及业务 API 仓储实现。
- `Messaging/`：消息队列（RabbitMQ / MQTT / Kafka 等）客户端及主题订阅/发布封装，当前内置 `InMemoryMessageQueueClient` 方便本地联调。
- `Local/`：本地 JSON、文件或开发态 Mock 仓储实现。

## 接入真实 WebAPI / MQ 的步骤

1. 在 `Abstractions/` 中定义业务仓储接口（例如 `IOrderRepository`）。
2. 在 `Api/` 中注入 `IApiClient` 实现该接口，或在 `Messaging/` 中注入 `IMessageQueueClient` 实现消息订阅/推送。
3. 在 `AppBootstrapper.ConfigureRepositories()` 中将接口绑定到目标实现（`Singleton` 或 `PerRequest`）。
4. 在 ViewModel 构造函数中直接声明对应接口参数即可自动完成依赖注入。
