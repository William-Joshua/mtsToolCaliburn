# mtsToolCaliburn 项目规划与下一步开发计划

本文档记录 `mtsToolCaliburn` 从「UI 演示原型」演进为**稳定、可复用、符合企业安全规范的 WPF 业务开发脚手架**的各阶段进展与后续规划。

---

## 一、核心目标

1. **夯实基础架构**：统一 UTF-8 编码、DI 容器分层注册、`Repositories` 仓储抽象与异步生命周期导航。
2. **沉淀可复用业务组件**：通用 DataTable（分页 / 独立条件过滤行 / 动态表头 / 跨页多选）、全套基础表单控件、全局 Toast / Dialog / Theme / Permission 服务。
3. **补全可视化与工业场景能力**：LiveCharts2 全套图表、高德真实地图、DataV 科技大屏、AvalonEdit 代码/Markdown 编辑器、JSON 驱动 SCADA 组态画板、画图板与 Nodify 节点流编排。
4. **面向生产落地加固**：按企业安全规范落地 Token 登录态（替代记住密码）、结构化日志、全局异常兜底与本地配置服务。

---

## 二、分阶段开发路线图

```mermaid
flowchart LR
    P0["Phase 0: 基础修复与 DI"] --> P1["Phase 1: DataTable 解耦"]
    P1 --> P2["Phase 2: 图表与地图体系"]
    P2 --> P3["Phase 3: UI/工业组件全景"]
    P3 --> P4["Phase 4: 生产底座与安全合规"]
```

---

### Phase 0：基础修复与工程规范化（已完成）

- [x] **统一文件编码**：统一为 UTF-8。
- [x] **修复导航与生命周期机制**：`ShellViewModel` 切换为 `Conductor<Screen>.ActivateItemAsync(...)`，通过 `IScreenFactory` 与 `AppBootstrapper` 自动扫描注册所有 ViewModel。
- [x] **新增 `Repositories/` 数据访问层**：定义 `IApiClient`（基于 `RestSharp` 的 `RestApiClient`）、`IMessageQueueClient`、`INavigationMenuRepository`、`IDataTableRepository`、`IDynamicTableRepository`。
- [x] **修复已知交互缺陷**：
  - 顶栏 `Spacing` 改为自动复位页面与子容器滚动条到顶部；
  - 合并精简 `NavigateBarView`（移除废弃 `NavigateItemView` 与多余 `NavigateBarItemView`）；
  - 解决嵌套 `ScrollViewer` 吞滚轮与 `Popup` 悬浮不跟随关闭问题；
  - 新增主窗体顶栏拖拽、双击最大化并修复按钮冒泡与 `Popup` 误触问题。

---

### Phase 1：DataTable 组件解耦与重构（已完成）

- [x] 新增 `PagedRequest`、`PagedResult<T>`、`IDataTableProvider<T>`、`InMemoryDataTableProvider<T>` 与 `DataTableController<T>`。
- [x] 开发可复用 `PaginationBar` 与 `TableFilterBar` 组件（支持每页条数、防抖搜索、扩展插槽）。
- [x] 实现 DevExpress 风格独立首行条件过滤行（`AutoFilterBehavior` + `FilterConditionEvaluator`）。
- [x] 实现 `DataTablePage`（自定义表头 + 子表展开）、`DynamicTablePage`（数据库动态列 + 自动绑定子表）、`FishboneTablePage`（鱼骨表）。
- [x] 实现 `MultiSelectTablePage` 与通用 `CrossPageSelectionTracker<TItem, TKey>`（跨页多选记忆 + 三态表头全选 + 完整行快照提取）。

---

### Phase 2：LiveCharts2 图表与地图体系（已完成）

- [x] 升级至 `LiveChartsCore.SkiaSharpView.WPF 2.2.0` 并补全 `Dashboard` 数据绑定。
- [x] 新增 `BaseChartPage`（折线、柱状、饼图、条形、面积、仪表盘、鱼骨图）。
- [x] 新增 `AdvancedChartPage`（热力图、水波图、捆绑图、雷达图、股票 K 线、旭日图、黑底仪器看板 `Axes Style`）。
- [x] 新增 `MapChartPage`（GeoMap 缩放平移与钉标）与 `RealMapPage`（`GMap.NET` + 高德免 Key 矢量/卫星瓦片）。

---

### Phase 3：UI 基础控件与工业演示全景（已完成）

- [x] **双主题体系**：`IThemeService` + `PurpleThemeDict` / `IndustrialThemeDict` 实时切换。
- [x] **弹窗与全局通知**：`IDialogService`（MahApps 消息框/确认框 + 自定义 Dialog）与全局 `IToastService`（4 位置 / 5 样式）。
- [x] **Basic UI Elements**：`Buttons`（含 5 类 Toggle 开关）、`Badges`、`Typography`、`BorderBox`（6 种 DataV 特效框）、`TextBoxes`（数字/校验/图标/复选框/只读/禁用）、`ComboBoxes`（多选/多列表格/树状下拉 + 可复制代码）、`Icons`（全 42 类 IconPacks 检索）。
- [x] **Forms**：`Step Form`、`Permission Form`（字段级角色权限）、`Green Layout Form`（多楼层绿建温场图）、`Tab Pagination`（下划线/动态增删/竖向 Tab + 快速跳页）。
- [x] **User Pages**：`Login`（含独立真实登录页演示与跳转首页）、`Register`、`404`、`500`、`Monitor Screen`（DataV 电子档案大屏 + `F10` 全屏）、`Code / MD Editor`（`AvalonEdit` + 原生 Markdown 分屏预览）、`SCADA Board`（`scadaPalette.json` + `ScadaPaletteModel` 异形元件库与热重载）、`Paint Board`（仿附件画图板）、`Node Flow Editor`（`Nodify` 节点流编排）。

---

### Phase 4：生产级工程底座与安全合规加固（下一步重点）

当基于本脚手架启动真实业务项目时，建议按以下清单逐项补齐：

- [ ] **身份认证与安全合规（替代「记住密码」）**：
  - **规范原则**：禁止在客户端以明文或可逆对称加密保存用户密码；保留 `LoginPageView` 现有的 **「Keep me signed in」** 交互形态。
  - **落地实现 (`Commons/Security/` + `Repositories/Api/`)**：
    1. 新增 `ITokenStore` 接口及基于 Windows 原生 **DPAPI**（`ProtectedData.Protect(..., DataProtectionScope.CurrentUser)`）的 `DpapiTokenStore` 实现（或对接 Windows 凭据管理器），仅加密持久化服务端签发的 `RefreshToken`；
    2. 在 `RestApiClient` 中接入 `AccessToken` 自动注入与 `401` 无感刷新机制；
    3. 勾选「Keep me signed in」时持久化 `RefreshToken`，未勾选时仅存内存、关窗即失效；退出登录时同步调用服务端吊销接口并清空本地 Token；
    4. 若部署于车间共享工控机，提供「仅记住用户名与环境地址、不持久化登录态」的安全开关，或对接企业 AD / OIDC (OAuth2 + PKCE) 单点登录。
- [ ] **全局异常兜底与结构化日志**：
  - 接入 `Serilog` 或 `NLog`，封装 `ILoggerService` 并按天滚动输出本地日志文件；
  - 在 `App.xaml.cs` / `AppBootstrapper` 中统一拦截 `DispatcherUnhandledException`、`AppDomain.UnhandledException`、`TaskScheduler.UnobservedTaskException`，记录日志并通过 `IToastService` / `IDialogService` 给出友好提示。
- [ ] **本地配置管理服务 (`IAppConfigService`)**：
  - 统一持久化用户偏好（当前主题 `Purple`/`Industrial`、窗口尺寸位置、上次登录用户名、API BaseUrl 等）到 `appsettings.json` 或 `%AppData%`。
- [ ] **组件库模板化拆分（可选）**：
  - 按需将通用样式、行为与服务抽离为 `mtsTool.Core` 类库，演示页面保留在 `mtsTool.Demo`，便于多个业务项目直接复用。
