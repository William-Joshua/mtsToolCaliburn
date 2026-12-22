# mtsToolCaliburn 项目规划与下一步开发计划

本文档基于当前仓库代码现状制定，目标是把 `mtsToolCaliburn` 从「UI 演示原型」逐步改造为**稳定、可复用、易于扩展的 WPF 基础开发脚手架**，便于后续在其上快速构建实际业务项目。

---

## 一、核心目标

1. **夯实基础架构**：修复现有启动/导航/生命周期缺陷，统一编码与工程规范，接入依赖注入与异常兜底。
2. **解耦通用 DataTable 组件**：将数据管理、分页、过滤/搜索栏与 `DataGrid` 视图彻底分离，做到业务页面只需提供「数据源 + 列定义/查询回调」即可快速接入。
3. **补全 LiveCharts 图表体系**：先完成 `Dashboard` 示例数据绑定，再提供独立 `ChartsPage` 展示常用图表模板（折线图、柱状图、饼图/环图、实时曲线）。
4. **向实际项目演进**：预留日志、配置、数据访问/HTTP 服务层接口，补齐常用表单与弹窗组件，形成开箱即用的业务项目基座。

---

## 二、分阶段开发路线图

```mermaid
flowchart LR
    P0["Phase 0: 基础修复与规范"] --> P1["Phase 1: 通用 DataTable 解耦"]
    P1 --> P2["Phase 2: LiveCharts 图表补全"]
    P2 --> P3["Phase 3: 业务基座能力完善"]
```

---

### Phase 0：基础修复与工程规范化（优先）

**目标**：消除阻断性和结构性隐患，为后续组件开发铺平道路。

- [x] **统一文件编码**：将 `ShellViewModel.cs` 等非 UTF-8 文件统一转为 UTF-8（无 BOM）。
- [x] **修复导航与生命周期机制**：
  - 将 `ShellViewModel.MainWindow` 切换为基于 `Conductor<Screen>.ActivateItem(...)`（或 `ActiveItem`）驱动，确保页面 `OnActivate` / `OnDeactivate` 正常工作。
  - 在 `AppBootstrapper.cs` 中注册页面/服务（按命名约定自动注册），通过 `IScreenFactory` 替换散落在 `ShellViewModel`、`PurpleGenericTemplateViewModel` 中的 `Activator.CreateInstance`，并增加类型为空时的安全兜底。
- [x] **新增 `Repositories/` 数据访问层**：定义 `IApiClient`、`IMessageQueueClient`、`INavigationMenuRepository`、`IDataTableRepository` 及默认实现，完成 DI 注入改造。
- [ ] **修复已知小缺陷**：
  - 修正 `ShellView.xaml` 顶栏 `Spacing` 图标误绑 `PowerOff()` 的问题。
  - 清理 `NavigateBarViewModel` 构造函数中重复创建 `NavigateBarItemViewModel` 的冗余代码。
  - 清理 `DataTablePageViewModel` 中模拟数据 `"$2100\t"` 的多余制表符。

**验收标准**：
- 菜单切换稳定，配置不存在的 `url` 时不会崩溃。
- 页面切换时能正常触发 Caliburn 生命周期回调。

---

### Phase 1：DataTable 组件解耦与重构（核心重点）

**现状痛点**：
- 当前 `DataTablePageView` 与 `DataTablePageViewModel` 把模拟数据、每页条数 `PaginationLine`、搜索词 `TableSearchValue`、表达式树过滤逻辑、分页 UI 全部耦合在一起。
- 搜索方法抛出 `NotImplementedException`，且表达式树对 `typeof(T).GetMethod("Contains")` 的调用存在 Bug。
- 分页控件（`Showing X to Y of Z entries`、页码按钮、上/下一页）只有 XAML 壳，没有 VM 逻辑。

**解耦设计方案**：

把 DataTable 拆分为 **4 个职责清晰的独立层/组件**：

1. **查询与分页模型 (`Commons/DataTable/`)**
   - `PagedRequest`：`PageIndex`（当前页）、`PageSize`（每页条数，支持 `5/10/15/All`）、`SearchText`（关键字）、`SortField`、`IsAscending`。
   - `PagedResult<T>`：`Items`（当前页数据集合）、`TotalCount`（总条数）。
   - `IDataTableProvider<T>`（数据提供接口）：`Task<PagedResult<T>> QueryAsync(PagedRequest request)`。
     - 提供默认内存实现 `InMemoryDataTableProvider<T>`：内部维护完整列表，支持泛型多字段反射/表达式过滤、排序与 `Skip/Take` 分页。
     - 未来接真实数据库或 Web API 时，只需实现 `IDataTableProvider<T>`，**UI 与分页逻辑无需改动**。

2. **分页控件 (`Components/PaginationBar`)**
   - `PaginationBarViewModel` + `PaginationBarView.xaml`
   - 输入/双向绑定：`TotalCount`、`PageSize`、`PageIndex`。
   - 自动计算：`StartEntry`、`EndEntry`、`TotalPages`、可见页码按钮列表（含省略号策略）。
   - 动作：上一页、下一页、跳转指定页、切换每页条数（`PageChanged` 事件通知外部重新查询）。

3. **过滤/搜索工具栏 (`Components/TableFilterBar`)**
   - `TableFilterBarViewModel` + `TableFilterBarView.xaml`
   - 负责：每页条数选择、关键词输入框（支持回车触发 + 输入防抖）、清空按钮。
   - 预留扩展插槽（`ContentControl`），业务页面可按需传入状态筛选下拉框、日期范围等自定义筛选条件。

4. **通用表格控制器 (`DataTableController<T>` / 可复用基类)**
   - 组合 `IDataTableProvider<T>`、`PaginationBarViewModel`、`TableFilterBarViewModel`，对外仅暴露：
     - `ObservableCollection<T> Items`（直接绑定 `DataGrid.ItemsSource`）
     - `bool IsLoading`（加载状态指示）
     - `RefreshAsync()`（刷新当前页）
   - 业务页面示例（如重构后的 `DataTablePageViewModel`）将缩减到 **20~30 行核心代码**，只关注列定义、数据来源与行操作（`View` / `Update`）。

**任务清单**：
- [ ] 新增 `PagedRequest`、`PagedResult<T>`、`IDataTableProvider<T>` 及 `InMemoryDataTableProvider<T>`。
- [ ] 修复并封装泛型多字段 `Contains` 过滤（安全处理 `null` 值与大小写不敏感匹配）。
- [ ] 开发可复用 `PaginationBar` 组件（VM + View）。
- [ ] 开发可复用 `TableFilterBar` 组件（VM + View），支持防抖搜索与自定义筛选插槽。
- [ ] 重构 `DataTablePage` 接入新组件，补全行内操作按钮示例与 `DataTableStatus` 对应的 Badge 样式展示。

**验收标准**：
- `DataTablePage` 支持实时/回车搜索、每页条数切换（5/10/15/All）、上/下一页与页码跳转、统计文字动态更新。
- 编写第二张业务表时，不需要复制任何分页与过滤代码。

---

### Phase 2：LiveCharts 图表完善与演示页

**现状痛点**：
- `DashboardPageView.xaml` 已引入 `lvc:CartesianChart`，但 `DashboardPageViewModel` 为空，图表无数据。
- `navMenuItems.json` 中的 `Charts` 菜单项 `url` 为空。

**开发任务**：
- [ ] **补全 `DashboardPageViewModel`**：
  - 填充顶部 3 个 KPI 渐变卡片的图标、标题与数值数据绑定。
  - 绑定左侧折线图 `LastHourSeries` 与 `LastLecture`（支持模拟数据或 `DispatcherTimer` 实时刷新）。
  - 绑定右侧柱状图 `TimePowerChart` 的 `Series` 与刷新按钮命令。
- [ ] **新增 `ChartsPage` (`ChartsPageViewModel` + `ChartsPageView.xaml`)**：
  - 封装与 Purple 主题协调的图表卡片样式（抽取到 `Views/Templates/`）。
  - 提供常用演示模板：
    1. 折线/面积图（多序列对比 + Hover Tooltip）
    2. 分组/堆叠柱状图
    3. 饼图 / 环形图（占比展示）
    4. 实时滚动数据曲线（可用于设备/工控/工具监控类场景）
- [ ] 更新 `Resources/navMenuItems.json`，将 `charts` 指向 `Pages.ChartsPageViewModel`。
- [ ] **版本评估（可选）**：当前使用 `LiveCharts 0.9.7`（.NET 4.7.2 下稳定够用，但已停止维护）。若后续项目需要大数据量高性能曲线或升级 .NET 8，可评估迁移至 `LiveCharts2` 或 `ScottPlot`。

**验收标准**：
- 打开 `Dashboard` 与 `Charts` 页面即可看到完整的图表渲染、交互 Tooltip 与数据刷新效果。

---

### Phase 3：面向实际项目的基座能力完善

当核心组件稳定后，按需补齐实际业务项目所需的基础设施：

- [ ] **弹窗与消息通知**：基于 MahApps.Metro `IDialogCoordinator` 封装统一的确认框、提示框、输入弹窗服务。
- [ ] **基础页面补齐**：实现 `404` 占位页、`Forms` 基础表单示例页（表单校验 `IDataErrorInfo`）。
- [ ] **服务层骨架**：
  - `Services/Logging`：统一日志接口（可接入 NLog 或 Serilog）。
  - `Services/Config`：本地 JSON 配置读写服务。
  - `Services/Http`：统一 HTTP/REST API 客户端封装（如后续需要对接后端服务）。
- [ ] **项目模板化（可选）**：整理基础组件与 `Demo` 示例页面分离的方案（例如拆分为 `mtsTool.Core` 类库 + `mtsTool.Demo` 演示壳），方便新业务项目直接引用组件库。

---

## 三、建议的迭代节奏

| 迭代 | 重点内容 | 预期产出 |
| :--- | :--- | :--- |
| **第 1 步** | Phase 0 基础修复 | 编码统一、导航稳定、生命周期正常 |
| **第 2 步** | Phase 1 DataTable 解耦 | 可复用分页栏、过滤栏、数据提供接口与重构后的 `DataTablePage` |
| **第 3 步** | Phase 2 图表补全 | 有数据的 `Dashboard` 与独立 `ChartsPage` 演示页 |
| **第 4 步** | Phase 3 业务基座 | 按实际项目需求逐步接入弹窗、表单、日志与后端接口 |

---

## 四、后续决策确认点

在正式开始 Phase 1 编码前，建议先确认以下几点：
1. **实际项目的数据来源**：未来主要是本地数据库（如 SQLite / SQL Server）、REST Web API，还是设备/文件采集数据？（决定 `IDataTableProvider<T>` 优先提供哪种异步实现）
2. **是否继续使用 .NET Framework 4.7.2**：若无老旧驱动/DLL 限制，可评估是否保持当前框架（改动最小）还是未来规划升级到 .NET 8 WPF。
3. **图表选型**：演示与常规监控场景继续用现有 `LiveCharts 0.9.7` 即可，若有高频实时波形需求再考虑更换。
