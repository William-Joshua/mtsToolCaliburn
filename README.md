# mtsToolCaliburn

基于 **WPF (.NET Framework 4.7.2)** + **Caliburn.Micro 5** + **MahApps.Metro 3** 的后台管理界面组件库与演示项目，采用 Purple 主题风格，集成 **LiveCharts2 (`LiveChartsCore.SkiaSharpView.WPF`)** 图表控件、**DataGridExtensions** 表格增强库与 **SharpVectors** SVG 矢量图标支持。

> 项目已完成 DI 依赖注入改造与 `Repositories` 数据访问层搭建，后续将在此基础上继续解耦通用 DataTable（分页/过滤/数据源分离）与完善图表体系，演进为可直接落地的业务项目基座。详细开发规划请见 [docs/PROJECT_PLAN.md](docs/PROJECT_PLAN.md)。

---

## 技术栈与主要依赖

| 分类 | 包名 | 版本 | 用途 |
| :--- | :--- | :--- | :--- |
| 目标框架 | .NET Framework | 4.7.2 | WPF 桌面客户端 |
| MVVM 框架 | `Caliburn.Micro` / `Caliburn.Micro.Core` | 5.0.258 | 异步生命周期、约定式绑定、View/ViewModel 定位、DI 容器 (`SimpleContainer`) |
| UI 框架 | `MahApps.Metro` | 3.0.0 | `MetroWindow` 窗口与 `Light.Purple` 主题 |
| 控件依赖 | `ControlzEx` | 7.0.4 | MahApps 底层依赖 |
| 图标库 | `MahApps.Metro.IconPacks` | 6.2.1 | Material Design 等矢量图标 |
| 表格增强 | `DataGridExtensions` | 2.9.1 | 原生 WPF `DataGrid` 列过滤栏与行为扩展 |
| 图表库 | `LiveChartsCore.SkiaSharpView.WPF` | 2.2.0 | 基于 SkiaSharp 的 LiveCharts2 现代化图表（折线、柱状、饼图等） |
| SVG 支持 | `SharpVectors` | 1.8.6 | 页面 SVG 装饰图形渲染 (`circle.svg`) |
| JSON 解析 | `Newtonsoft.Json` | 13.0.4 | 导航菜单配置与 JSON 序列化 |
| WebAPI 客户端 | `RestSharp` | 112.1.0 | 封装 RESTful WebAPI 请求（`RestApiClient`） |
| 组合导出 | `System.ComponentModel.Composition` | 11.0.1 | MEF 扩展支持 |

---

## 目录结构

```text
mtsToolCaliburn/
├── mtsToolCaliburn.sln
├── docs/
│   └── PROJECT_PLAN.md                      # 分阶段重构与演进路线图
└── mtsToolCaliburn/
    ├── App.xaml / AppBootstrapper.cs        # 应用入口、资源字典聚合、DI 容器分层注册与自动扫描
    ├── IShell.cs / ILoginPage.cs            # 顶层窗口与页面契约接口
    ├── Commons/
    │   ├── GlobalSolutionCenter.cs          # 页面 ViewModel 全类名拼接工具
    │   └── IScreenFactory.cs / ScreenFactory.cs # 基于 DI 容器的页面解析工厂
    ├── Models/
    │   ├── DataTableEntry.cs                # DataTable 演示数据模型与状态枚举
    │   └── NavigateMenusRootObject.cs       # 左侧导航菜单 JSON 映射模型
    ├── Repositories/                        # 数据访问层（面向 WebAPI / MQ / 本地数据源）
    │   ├── Abstractions/                    # IApiClient、IMessageQueueClient、业务仓储接口
    │   ├── Api/                             # RestApiClient 及后续 REST WebAPI 实现
    │   ├── Messaging/                       # InMemoryMessageQueueClient 及后续 MQ 实现
    │   └── Local/                           # JsonNavigationMenuRepository、MockDataTableRepository
    ├── Resources/
    │   ├── navMenuItems.json                # 动态菜单配置（标题、图标、目标 VM、是否启用母版）
    │   └── Images/                          # Logo、头像及 SVG 装饰图
    ├── ViewModels/
    │   ├── ShellViewModel.cs                # 主框架（顶栏、窗口控制、异步 Conductor 导航）
    │   ├── Components/                      # 可复用业务组件 VM（导航栏、菜单项、用户卡片）
    │   ├── Templates/
    │   │   └── PurpleGenericTemplateViewModel.cs  # 通用页面母版 VM 及值转换器
    │   └── Pages/                           # 各业务/演示页面 VM
    └── Views/
        ├── ShellView.xaml                   # 主窗口布局
        ├── Components/                      # 对应组件视图
        ├── Pages/                           # 对应页面视图
        └── Templates/                       # 通用母版与主题样式字典
            ├── GlobalTemplateDict.xaml
            ├── ButtonsUIStyleDict.xaml
            ├── BadgesUIStyleDict.xaml
            ├── CardFontStyleDict.xaml
            ├── ComboBoxUIStyleDict.xaml
            ├── TableUIStyleDict.xaml
            └── TextBlocksUIStyleDict.xaml
```

---

## 功能与页面现状

### 已完成 / 可用
- **依赖注入与数据访问层**：`AppBootstrapper` 按核心服务 / 仓储 / ViewModel 分层注册并自动扫描 `ViewModels.*`；导航与页面创建全部走 `IScreenFactory` 与 `Conductor<Screen>.ActivateItemAsync(...)`。
- **主框架 (`ShellView`)**：自定义无边框顶栏（最小化、最大化/还原、退出）、左侧可折叠多级导航栏、右侧主内容区。
- **JSON 驱动导航菜单**：通过 `INavigationMenuRepository` 读取 `Resources/navMenuItems.json` 配置一级/二级菜单、图标及是否嵌套通用母版 `PurpleGenericTemplateView`。
- **Dashboard（LiveCharts2 示例）**：已迁移至 `LiveChartsCore.SkiaSharpView.WPF 2.2.0`，完成折线图、柱状图数据绑定与点击刷新演示。
- **Purple 主题样式字典**：统一封装了按钮（含 Outline / Inverse 等样式）、徽章（Badge + 圆角转换器）、卡片标题/正文排版、下拉框、输入框与表格基础样式。
- **基础演示页面**：`ButtonsPage`、`BadgesPage`、`BasicTablePage`、`LoginPage` / `SignInView`。

### 进行中 / 待完善（WIP）
- **DataTable 数据表格组件重构**：
  - `DataTablePageViewModel` 已接入 `IDataTableRepository` 异步加载数据，项目已引入 `DataGridExtensions 2.9.1`。
  - **待完成**：将数据提供器（`IDataTableProvider<T>`）、独立分页栏（`PaginationBar`）、过滤工具栏（`TableFilterBar`）与 `DataGridExtensions` 列筛选解耦整合。
- **独立 Charts 演示页**：菜单中 `Charts` 页面尚未创建（待补充饼图、多序列对比、实时滚动曲线等模板）。
- **占位菜单项**：`navMenuItems.json` 中的 `Typography`、`Icons`、`Forms`、`Charts`、`Register`、`404`、`500` 暂无对应页面实现（`url` 为空）。

---

## 快速开始

### 环境要求
- Windows 10 / 11
- Visual Studio 2022（勾选「.NET 桌面开发」工作负载）
- .NET Framework 4.7.2 Developer Pack

### 运行步骤
1. 使用 Visual Studio 打开 `mtsToolCaliburn.sln`。
2. 还原 NuGet 包（项目采用 `PackageReference`）。
3. 将 `mtsToolCaliburn` 设为启动项目，按 `F5` 运行。

> **添加新页面的约定**：
> 1. 在 `ViewModels/Pages/` 下新建继承自 `Screen` 的 `XxxPageViewModel`（支持直接构造函数注入仓储与服务，容器自动注册），在 `Views/Pages/` 下新建对应的 `XxxPageView.xaml`。
> 2. 在 `Resources/navMenuItems.json` 中添加菜单项，并将 `url` 设为 `"Pages.XxxPageViewModel"`，`master` 设为 `true`（使用母版）或 `false`（全内容渲染）。

---

## 已知待处理项
- `ShellView.xaml` 顶栏 `Spacing` 图标按钮仍误绑定到了 `PowerOff()`。
- `DataTablePageViewModel.QuickQueryTableSearch()` 尚未实现（待 Phase 1 解耦组件替换）。

---

## 许可证

请参阅仓库根目录下的 [LICENSE](LICENSE) 文件。
