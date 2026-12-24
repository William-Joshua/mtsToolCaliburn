# mtsToolCaliburn

> [!IMPORTANT]
> **设计致谢与版权声明**：本项目中的 **Purple 主题界面风格与基础布局** 是对开源项目 [**BootstrapDash / PurpleAdmin-Free-Admin-Template**](https://github.com/BootstrapDash/PurpleAdmin-Free-Admin-Template.git)（MIT License）的 **WPF 桌面端复刻**，在此向原作者与开源社区致谢。

基于 **WPF (.NET Framework 4.8)** + **Caliburn.Micro 5** + **MahApps.Metro 3** 的桌面后台管理组件库与工业级演示工作台，支持 **Purple（浅色紫）/ MetroBlue（原生蓝白）/ Industrial（深灰工业风）** 三主题实时切换，集成 **LiveCharts2**、**GMap.NET（高德地图）**、**AvalonEdit**、**Nodify**、**DataGridExtensions** 等开源免费（MIT/Apache）生态组件。

> **分支说明**：
> - `master`（默认推荐）：目标框架 **`.NET Framework 4.8`**，包含完整功能与 `Nodify 6.5.0` 无限画布节点流编排；
> - `net462`（旧环境兼容分支）：目标框架 **`.NET Framework 4.6.2`**，启动自动启用 TLS 1.2，并将节点流编排替换为原生 WPF 贝塞尔画布（零 4.7.2+ 依赖），可直接 `git checkout net462` 切换使用。

> 项目已完成 DI 依赖注入、`Repositories` 数据访问层、通用 DataTable 跨页/过滤/动态表头解耦、全套基础控件与工业组态演示。详细演进路线与剩余生产化任务请见 [docs/PROJECT_PLAN.md](docs/PROJECT_PLAN.md)。

---

## 技术栈与主要依赖

| 分类 | 包名 | 版本 | 协议 | 用途 |
| :--- | :--- | :--- | :--- | :--- |
| 目标框架 | .NET Framework | 4.8 | — | WPF 桌面客户端（C# 7.3；老旧环境可切换 `net462` 分支） |
| MVVM 框架 | `Caliburn.Micro` / `Caliburn.Micro.Core` | 5.0.258 | MIT | 异步生命周期、约定式绑定、`SimpleContainer` DI |
| UI 框架 | `MahApps.Metro` / `ControlzEx` | 3.0.0 / 7.0.4 | MIT | `MetroWindow`、主题引擎、Dialog、`NumericUpDown`、`ToggleSwitch` |
| 图标库 | `MahApps.Metro.IconPacks` | 6.2.1 | MIT | 全 42 类矢量图标库与在线检索预览 |
| 表格增强 | `DataGridExtensions` | 2.9.1 | MIT | 原生 WPF `DataGrid` 行为扩展 |
| 图表库 | `LiveChartsCore.SkiaSharpView.WPF` | 2.2.0 | MIT | 折线/柱状/条形/面积/饼图/仪表盘/热力/雷达/K线/地理地图等 |
| 真实地图 | `GMap.NET.WinPresentation` | 2.1.7 | MIT | 高德矢量/卫星瓦片地图（免 Key 测试、缩放/钉标） |
| 代码编辑器 | `AvalonEdit` | 6.3.0.90 | MIT | 原生 WPF 代码编辑内核（支持 `.md`/`.py`/`.cs`/`.json`/`.sql`/`.xml` 高亮与 `Ctrl+F`） |
| 节点流编排 | `Nodify` | 6.5.0 | MIT | 无限画布节点拖拽、端口吸附连线、滚轮缩放与拓扑导出 |
| WebAPI 客户端 | `RestSharp` | 114.1.0 | Apache-2.0 | 封装 RESTful WebAPI 请求（`RestApiClient`） |
| JSON / SVG | `Newtonsoft.Json` / `SharpVectors` | 13.0.4 / 1.8.6 | MIT / BSD | 菜单/元件库配置序列化与 SVG 矢量渲染 |

---

## 目录结构

```text
mtsToolCaliburn/
├── mtsToolCaliburn.sln
├── docs/
│   └── PROJECT_PLAN.md                      # 分阶段演进路线图与生产化清单
└── mtsToolCaliburn/
    ├── App.xaml / AppBootstrapper.cs        # 应用入口、主题字典、DI 分层注册与 ViewModel 自动扫描
    ├── Commons/
    │   ├── IThemeService / ThemeService     # Purple / Industrial 双主题实时切换
    │   ├── IToastService / ToastService     # 全局 Toast 通知浮层服务（4 位置 / 5 样式）
    │   ├── IDialogService / MahAppsDialogService # 统一消息框、确认框与自定义 Dialog 服务
    │   ├── IPermissionService / PermissionService # 页面与字段级可见/读写权限服务
    │   ├── IScreenFactory / ScreenFactory   # 基于 DI 容器的页面解析工厂
    │   ├── TextBoxAssist / ComboBoxAssist   # 输入框与下拉框通用附加属性/行为库
    │   ├── MouseWheelBubbleBehavior.cs      # 嵌套滚轮穿透 + 滚动自动收起浮层 + 缩放控件放行
    │   ├── DataTable/                       # 解耦表格控制器、独立首行条件过滤、动态列、跨页多选、鱼骨模型
    │   ├── Charts/                          # 自定义图表（鱼骨/水波/捆绑/旭日）、高德地图 Provider、缩放平移
    │   ├── Controls/                        # DataVBorderBox（6 种大屏科技特效边框）
    │   ├── Editor/                          # AvalonEdit MVVM 行为、.xshd 高亮、原生 Markdown 实时预览
    │   └── Drawing/                         # SCADA 拖放行为、仿 MS Paint 画图板控件
    ├── Models/
    │   ├── DataTableEntry.cs                # 表格实体模型
    │   ├── NavigateMenusRootObject.cs       # 导航菜单与权限 JSON 映射模型
    │   └── ScadaPaletteModel.cs             # SCADA JSON 元件库可扩展模型（支持自定义 PathData）
    ├── Repositories/                        # 数据访问层（Abstractions / Api / Messaging / Local）
    ├── Resources/
    │   ├── navMenuItems.json                # 菜单路由与权限配置
    │   └── scadaPalette.json                # SCADA 异形工业元件库配置（支持热重载）
    ├── ViewModels/                          # Shell、Components、Dialogs、Templates、Pages
    └── Views/
        ├── ShellView.xaml                   # 无边框可拖拽顶栏 + 全局 Toast 浮层 + 可折叠侧边栏
        ├── Components/                      # NavigateBarView（已合并简化）、LoginUserCard（含浮动菜单）、分页/过滤栏
        ├── Dialogs/                         # 独立自定义 Dialog 视图
        ├── Pages/                           # 全套功能演示页面
        ├── Templates/                       # 双主题化样式字典（Buttons/Badges/ComboBox/Table/TextBox/Card）
        └── Themes/                          # PurpleThemeDict.xaml / IndustrialThemeDict.xaml
```

---

## 核心功能一览

- **主框架与主题**：`Purple` / `Industrial` 一键实时切换；无边框顶栏支持拖拽与双击最大化；左侧导航栏支持折叠、关键字搜索回车自动展开；用户头像区支持浮动配置下拉菜单；顶栏铃铛支持右下角交互式 Toast 推送。
- **Basic UI Elements**：
  - `Buttons`：渐变/圆角/描边/单色/反色按钮 + 5 类 **Toggle 切换开关与分段选择器**；
  - `Badges` / `Typography` / `BorderBox`（6 种 DataV 科技特效边框）；
  - `TextBoxes`：基础/水印/一键清空/多行/数字限制/实时校验（`IDataErrorInfo`）/图标前后缀/复选框联动/只读与禁用；
  - `ComboBoxes`：单选/数据绑定/复选框多选/多列表格下拉/树状分层下拉（附可复制示例代码）；
  - `Toast`：全局 `IToastService` 演示（4 位置、5 语义类型、5 样式变体、自定义调试器）。
- **Icons**：完整浏览 MahApps.Metro.IconPacks 全 42 个类别，支持搜索、点击放大预览与配色。
- **Forms**：`Step Form`（三态进度条）、`Permission Form`（角色驱动字段可见/可编辑）、`Green Layout Form`（多楼层绿建温场与能耗看板）、`Tab Pagination`（下划线分页表单 / 动态可增删标签 / 竖向设置 Tab / 快速跳页）。
- **Charts**：`Dashboard`、`Base Chart`（折线/柱状/饼图/条形/面积/仪表盘/鱼骨图）、`Advanced Chart`（热力/水波/捆绑/雷达/K线/旭日/黑底仪器看板 Axes Style）、`Map Chart`（GeoMap 缩放与钉标）、`Real Map`（高德矢量/卫星瓦片）。
- **Tables**：`Basic Table`（含弹窗操作）、`Data table`（解耦分页 + DevExpress 风格独立条件过滤行 + 自定义子表）、`Dynamic table`（数据库动态表头 + 自动绑定子表）、`Fishbone table`（鱼骨分叉表）、`MultiSelect table`（**跨页多选记忆 + 三态表头全选 + 完整行快照提取**）。
- **User Pages**：
  - `Login`（支持一键切换**独立真实登录页演示**，点击 `SIGN IN` 跳转首页）、`Register`、`404`、`500`；
  - `Monitor Screen`（复刻 DataV 电子档案大屏 + `F10` 真全屏）；
  - `Code / MD Editor`（`AvalonEdit` + Python/Markdown/JSON/SQL/C#/XML 高亮 + Markdown 实时分屏预览）；
  - `SCADA Board`（`scadaPalette.json` 驱动的 6 类工业异形 + 自定义 `PathData` 元件库、网格吸附、热重载、PNG/JSON 导出）；
  - `Paint Board`（仿 Windows 附件画图板：画笔/荧光笔/橡皮擦/套索/直线/箭头/矩形/椭圆/撤销重做/底图标注/PNG 导出）；
  - `Node Flow Editor`（基于 `Nodify` 的无限画布节点流与端口连线编排）。

---

## 安全实践提示：身份认证与「记住密码」合规方案

> [!IMPORTANT]
> **面向实际业务项目落地时，请勿在客户端实现「记住密码（本地保存明文或可逆密文密码）」功能。**

### 为什么现代安全规范不推荐「记住密码」
1. **本地凭证易泄露**：只要客户端可自动回填密码，本地必然存有明文或可逆密文（桌面端硬编码 AES 密钥可被反编译还原），设备失窃或配置外泄会直接导致账号沦陷。
2. **无法集中吊销**：密码无生命周期，员工离职或权限变更后客户端本地仍残留凭证。
3. **工业现场共享工位风险**：车间工控机、值班台常多人共用，记住密码会导致越权操作且无法追溯审计责任人。

### 推荐的 WPF 合规落地方案
当前 `LoginPageView` 已采用合规的 **「Keep me signed in（保持登录状态）」** 交互形态，后续对接真实后端 WebAPI 时建议按以下方案实现：

1. **首选方案：Refresh Token + Windows DPAPI（替代记住密码）**
   - 客户端**绝不保存用户密码**；登录成功后服务端返回短期 `AccessToken`（15~30 分钟）+ 可吊销的 `RefreshToken`（7 天，绑定设备标识）。
   - 勾选 **Keep me signed in** 时，使用 Windows 原生 DPAPI（`ProtectedData.Protect(bytes, entropy, DataProtectionScope.CurrentUser)`）或 **Windows 凭据管理器** 加密保存 `RefreshToken`（仅限当前机器当前 Windows 账号解密，拷贝至他机无效）；未勾选时仅存内存，关闭应用即失效。
   - 服务端可随时强制踢下线或吊销指定设备的 `RefreshToken`。
2. **企业内网首选：SSO / OAuth2 (PKCE) / Windows 域认证**
   - 对接企业 AD / Keycloak / OIDC 统一认证中心，客户端全程不接触用户密码。
3. **共享工控机折中方案：仅记住「用户名 / 服务器地址」**
   - 仅缓存上次登录的 `UserName` 与环境节点，每次打开仍需输入密码或刷工卡/扫码验证。

---

## 快速开始

### 环境要求
- Windows 10 / 11
- Visual Studio 2022（勾选「.NET 桌面开发」工作负载）
- .NET Framework 4.8 Developer Pack（如需 4.6.2 兼容环境，请切换 `net462` 分支）

### 通过 NuGet 项目模板新建项目（推荐）
仓库已内置打包好的 `dotnet new` 模板包：[nupkg/MagicBird.PurpleWpf.Template.1.0.0.nupkg](nupkg/MagicBird.PurpleWpf.Template.1.0.0.nupkg)，完整参数与模块裁剪说明请见 [manual.md](manual.md)。

```powershell
# 1. 安装本地 NuGet 模板包
dotnet new install ./nupkg/MagicBird.PurpleWpf.Template.1.0.0.nupkg

# 2. 基于模板快速创建新项目（支持 -f net48 / net462 与 --theme Purple / Industrial）
dotnet new mts-wpf -n MyApp -f net48 --theme Industrial
```

### 运行源码步骤
1. 使用 Visual Studio 打开 `mtsToolCaliburn.sln`。
2. 还原 NuGet 包（项目采用 `PackageReference`）。
3. 将 `mtsToolCaliburn` 设为启动项目，按 `F5` 运行。

> **添加新页面的约定**：
> 1. 在 `ViewModels/Pages/` 下新建继承自 `Screen` 的 `XxxPageViewModel`（支持直接构造函数注入服务与仓储，容器自动注册），在 `Views/Pages/` 下新建对应的 `XxxPageView.xaml`（无需 `.xaml.cs` 代码隐藏）。
> 2. 在 `Resources/navMenuItems.json` 中添加菜单项，`url` 设为 `"Pages.XxxPageViewModel"`，`master` 设为 `true`（使用母版）或 `false`（全内容渲染）。

---

## 许可证

请参阅仓库根目录下的 [LICENSE](LICENSE) 文件。
