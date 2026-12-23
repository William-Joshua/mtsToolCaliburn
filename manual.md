# mtsToolCaliburn `dotnet new` 项目模板使用手册

本手册说明如何将 `mtsToolCaliburn` 安装为本机或团队的 **`dotnet new` 项目模板**，并通过命令行参数按需裁剪模块，快速生成全新的 WPF 业务项目。

---

## 一、前置要求

- 已安装 **.NET SDK**（`dotnet --version` 可正常运行，Visual Studio 2022 默认已自带）
- 目标框架对应运行库：
  - `master` 分支：`.NET Framework 4.8 Developer Pack`
  - `net462` 分支：`.NET Framework 4.6.2 Developer Pack`

---

## 二、安装与卸载模板

### 1. 从本地仓库安装模板
在仓库根目录（包含 `.template.config/template.json` 的目录）执行：

```bash
# 安装当前分支为本地模板（例如 master 或先 git checkout net462）
dotnet new install .
```

安装成功后，在模板列表中可以看到短名称 **`mts-wpf`**：

```bash
dotnet new list mts-wpf
```

> 同时，打开 **Visual Studio 2022 → 创建新项目**，直接搜索 `MTS WPF` 也能在图形界面中选择该模板。

### 2. 更新或卸载模板
如果你修改了模板源码，重新安装覆盖或先卸载再装即可：

```bash
# 重新覆盖安装
dotnet new install . --force

# 卸载模板
dotnet new uninstall .
```

---

## 三、创建新项目（常用命令示例）

### 1. 创建完整演示版（默认全量模块）
```bash
dotnet new mts-wpf -n MyFactoryWorkbench
```
会自动完成：
- 生成 `MyFactoryWorkbench/` 目录；
- 将 `.sln`、`.csproj`、程序集名和所有代码命名空间从 `mtsToolCaliburn` 替换为 `MyFactoryWorkbench`；
- 生成全新项目 GUID。

### 2. 创建「纯净业务脚手架」（去掉演示页与重型模块，推荐正式项目使用）
```bash
dotnet new mts-wpf -n MyCleanApp ^
  --withUiDemos false ^
  --withCharts false ^
  --withMap false ^
  --withEditor false ^
  --withScada false ^
  --withTables false
```
> PowerShell 中换行符请用反引号 `` ` ``，或直接写成一行：
> ```powershell
> dotnet new mts-wpf -n MyCleanApp --withUiDemos false --withCharts false --withMap false --withEditor false --withScada false --withTables false
> ```

### 3. 按业务场景精准组合模块

- **工业看板 / 监控系统（工业风深色主题 + 图表 + SCADA，不要地图与代码编辑器）**：
  ```powershell
  dotnet new mts-wpf -n ScadaMonitorApp --theme Industrial --withMap false --withEditor false --withUiDemos false
  ```

- **数据后台管理系统（浅色 Purple 主题 + 高级表格，不要地图/SCADA/代码编辑器）**：
  ```powershell
  dotnet new mts-wpf -n ErpDesktopApp --theme Purple --withMap false --withScada false --withEditor false --withCharts false --withUiDemos false
  ```

- **脚本运维工具（保留代码/Markdown 编辑器，去掉地图与 SCADA）**：
  ```powershell
  dotnet new mts-wpf -n OpsScriptTool --theme Industrial --withMap false --withScada false --withUiDemos false
  ```

---

## 四、全部模板参数说明

可随时运行 `dotnet new mts-wpf --help` 查看内置参数帮助：

| 参数名 | 类型 | 默认值 | 说明 |
| :--- | :--- | :--- | :--- |
| `-n` / `--name` | `string` | 目录名 | 新项目名称（自动替换命名空间、文件名与程序集名） |
| `-f` / `--framework` | `net48` \| `net462` | `net48` | 目标 `.NET Framework` 版本（自动替换 `.csproj` 与 `App.config` 中的 `v4.8` / `v4.6.2`） |
| `--theme` | `Purple` \| `Industrial` | `Purple` | 默认启动主题（浅色紫 / 工业风深色） |
| `--withCharts` | `bool` | `true` | 是否包含 `BaseChart`、`AdvancedChart`、`MapChart` 与自定义图表控件 |
| `--withMap` | `bool` | `true` | 是否包含 `RealMap`（GMap.NET 高德地图）与 `GMap.NET.WinPresentation` 引用 |
| `--withEditor` | `bool` | `true` | 是否包含 `Code / MD Editor`（AvalonEdit）与 `AvalonEdit` 引用 |
| `--withScada` | `bool` | `true` | 是否包含 `SCADA Board`、`Paint Board`、`Node Flow Editor` 及 `scadaPalette.json` |
| `--withTables` | `bool` | `true` | 是否包含 `DataTable`、`DynamicTable`、`FishboneTable`、`MultiSelectTable` |
| `--withUiDemos` | `bool` | `true` | 是否包含 `Buttons`、`TextBoxes`、`ComboBoxes`、`Toast`、`Cards`、`Icons`、`Forms`、`MonitorScreen` 等演示页 |

---

## 五、生成新项目后的检查清单（重要）

1. **精简左侧菜单 `Resources/navMenuItems.json`**：
   - 当你关闭了某些演示模块（例如 `--withMap false`）后，请打开新项目的 `Resources/navMenuItems.json`，删掉对应菜单项即可（即使暂未删除，`ScreenFactory` 也有空安全兜底，点击不会崩溃）。
2. **清理未使用的 `.csproj` 条目（如遇编译提示缺少文件）**：
   - 本项目使用经典 `.NET Framework` 非 SDK 风格 `.csproj`。当你通过 `--withXxx false` 排除了对应文件后，如果 `.csproj` 中仍有残留的 `<Compile>` / `<Page>` 引用，在 Visual Studio 解决方案资源管理器中右键带黄色感叹号的文件选择 **「从项目中排除」**，并按需卸载未用到的 NuGet 包（如 `GMap.NET.WinPresentation`、`AvalonEdit`）即可彻底瘦身。
3. **配置环境参数**：
   - 打开项目根目录的 `appsettings.json`，修改 `apiBaseUrl`、`mqBrokerUrl` 与 `defaultTheme` 为你新项目的实际环境地址。

---

## 六、打包为 NuGet 模板包 (`MagicBird.PurpleWpf.Template.nupkg`)

仓库根目录已提供打包项目 [MagicBird.PurpleWpf.Template.csproj](MagicBird.PurpleWpf.Template.csproj)，执行以下命令即可生成 `.nupkg`：

```powershell
# 打包生成 ./nupkg/MagicBird.PurpleWpf.Template.1.0.0.nupkg
dotnet pack MagicBird.PurpleWpf.Template.csproj -o ./nupkg

# 从 .nupkg 安装模板（团队成员拿到包后直接执行）
dotnet new install ./nupkg/MagicBird.PurpleWpf.Template.1.0.0.nupkg

# 使用模板分别生成 .NET 4.8 或 .NET 4.6.2 项目
dotnet new mts-wpf -n MyApp48 -f net48 --theme Industrial
dotnet new mts-wpf -n MyApp462 -f net462 --theme Purple
```

> 如需更新版本号，只需修改 `MagicBird.PurpleWpf.Template.csproj` 中的 `<PackageVersion>` 并重新 `dotnet pack`。
