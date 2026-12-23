using Caliburn.Micro;
using Microsoft.Win32;
using mtsToolCaliburn.Commons;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class EditorLanguageOption
    {
        public string DisplayName { get; set; }
        public string SyntaxKey { get; set; }
        public string Extension { get; set; }
    }

    /// <summary>
    /// User Pages -> Code / Markdown Editor（基于 AvalonEdit + 轻量原生 Markdown 实时预览）：
    /// 支持 Markdown 分屏预览、Python (.py) / C# / JSON / SQL / XML 语法高亮、本地文件读写与 Ctrl+F 搜索。
    /// </summary>
    public class UserEditorPageViewModel : Screen
    {
        private readonly IToastService _toastService;
        private readonly Dictionary<string, string> _buffers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public BindableCollection<EditorLanguageOption> LanguageOptions { get; private set; }

        public UserEditorPageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));

            LanguageOptions = new BindableCollection<EditorLanguageOption>
            {
                new EditorLanguageOption { DisplayName = "Markdown (.md)", SyntaxKey = "Markdown", Extension = ".md" },
                new EditorLanguageOption { DisplayName = "Python (.py)", SyntaxKey = "Python", Extension = ".py" },
                new EditorLanguageOption { DisplayName = "C# (.cs)", SyntaxKey = "C#", Extension = ".cs" },
                new EditorLanguageOption { DisplayName = "JSON (.json)", SyntaxKey = "JSON", Extension = ".json" },
                new EditorLanguageOption { DisplayName = "SQL (.sql)", SyntaxKey = "SQL", Extension = ".sql" },
                new EditorLanguageOption { DisplayName = "XML (.xml)", SyntaxKey = "XML", Extension = ".xml" }
            };

            foreach (EditorLanguageOption opt in LanguageOptions)
            {
                _buffers[opt.SyntaxKey] = GetStarterTemplate(opt.SyntaxKey);
            }

            SelectedLanguage = LanguageOptions[0];
        }

        private EditorLanguageOption _selectedLanguage;
        public EditorLanguageOption SelectedLanguage
        {
            get { return _selectedLanguage; }
            set
            {
                if (_selectedLanguage == value || value == null)
                {
                    return;
                }

                if (_selectedLanguage != null)
                {
                    _buffers[_selectedLanguage.SyntaxKey] = _editorText;
                }

                _selectedLanguage = value;
                NotifyOfPropertyChange(() => SelectedLanguage);
                NotifyOfPropertyChange(() => ActiveSyntaxKey);
                NotifyOfPropertyChange(() => IsMarkdownMode);
                NotifyOfPropertyChange(() => IsPreviewVisible);
                NotifyOfPropertyChange(() => PreviewColumnWidth);

                string cached;
                EditorText = _buffers.TryGetValue(value.SyntaxKey, out cached) ? cached : string.Empty;
                CurrentFileName = "untitled" + value.Extension;
            }
        }

        public string ActiveSyntaxKey
        {
            get { return SelectedLanguage != null ? SelectedLanguage.SyntaxKey : "Markdown"; }
        }

        public bool IsMarkdownMode
        {
            get { return string.Equals(ActiveSyntaxKey, "Markdown", StringComparison.OrdinalIgnoreCase); }
        }

        private bool _enableMarkdownPreview = true;
        public bool EnableMarkdownPreview
        {
            get { return _enableMarkdownPreview; }
            set
            {
                _enableMarkdownPreview = value;
                NotifyOfPropertyChange(() => EnableMarkdownPreview);
                NotifyOfPropertyChange(() => IsPreviewVisible);
                NotifyOfPropertyChange(() => PreviewColumnWidth);
            }
        }

        public bool IsPreviewVisible
        {
            get { return IsMarkdownMode && EnableMarkdownPreview; }
        }

        public GridLength PreviewColumnWidth
        {
            get { return IsPreviewVisible ? new GridLength(1, GridUnitType.Star) : new GridLength(0); }
        }

        private bool _wordWrap = true;
        public bool WordWrap
        {
            get { return _wordWrap; }
            set { _wordWrap = value; NotifyOfPropertyChange(() => WordWrap); }
        }

        private bool _isDarkEditor = true;
        public bool IsDarkEditor
        {
            get { return _isDarkEditor; }
            set
            {
                _isDarkEditor = value;
                NotifyOfPropertyChange(() => IsDarkEditor);
                NotifyOfPropertyChange(() => EditorBgHex);
                NotifyOfPropertyChange(() => EditorFgHex);
            }
        }

        public string EditorBgHex { get { return IsDarkEditor ? "#1e1e1e" : "#ffffff"; } }
        public string EditorFgHex { get { return IsDarkEditor ? "#d4d4d4" : "#24292f"; } }

        private double _editorFontSize = 13.5;
        public double EditorFontSize
        {
            get { return _editorFontSize; }
            set { _editorFontSize = value; NotifyOfPropertyChange(() => EditorFontSize); }
        }

        private string _currentFileName = "untitled.md";
        public string CurrentFileName
        {
            get { return _currentFileName; }
            set { _currentFileName = value; NotifyOfPropertyChange(() => CurrentFileName); }
        }

        private string _editorText = string.Empty;
        public string EditorText
        {
            get { return _editorText; }
            set
            {
                if (string.Equals(_editorText, value, StringComparison.Ordinal))
                {
                    return;
                }
                _editorText = value ?? string.Empty;
                NotifyOfPropertyChange(() => EditorText);
                NotifyOfPropertyChange(() => StatusSummary);
            }
        }

        private int _caretLine = 1;
        public int CaretLine
        {
            get { return _caretLine; }
            set { _caretLine = value; NotifyOfPropertyChange(() => CaretLine); NotifyOfPropertyChange(() => StatusSummary); }
        }

        private int _caretColumn = 1;
        public int CaretColumn
        {
            get { return _caretColumn; }
            set { _caretColumn = value; NotifyOfPropertyChange(() => CaretColumn); NotifyOfPropertyChange(() => StatusSummary); }
        }

        public string StatusSummary
        {
            get
            {
                int lines = string.IsNullOrEmpty(_editorText) ? 1 : _editorText.Split('\n').Length;
                int chars = _editorText != null ? _editorText.Length : 0;
                return string.Format("语言：{0}  |  行 {1}, 列 {2}  |  共 {3} 行, {4} 字符  |  Ctrl+F 打开查找",
                    ActiveSyntaxKey, CaretLine, CaretColumn, lines, chars);
            }
        }

        #region 工具栏操作
        public void ZoomIn()
        {
            if (EditorFontSize < 22) EditorFontSize += 1;
        }

        public void ZoomOut()
        {
            if (EditorFontSize > 10) EditorFontSize -= 1;
        }

        public void InsertMarkdownHeading()
        {
            EditorText = EditorText + Environment.NewLine + "## 新增章节标题" + Environment.NewLine;
        }

        public void InsertMarkdownCodeBlock()
        {
            EditorText = EditorText + Environment.NewLine + "```python" + Environment.NewLine + "def hello(name):" + Environment.NewLine + "    print(f\"Hello, {name}!\")" + Environment.NewLine + "```" + Environment.NewLine;
        }

        public void InsertMarkdownTable()
        {
            EditorText = EditorText + Environment.NewLine
                + "| 参数名 | 类型 | 说明 |" + Environment.NewLine
                + "| --- | --- | --- |" + Environment.NewLine
                + "| `timeout` | `int` | 超时时间（毫秒） |" + Environment.NewLine
                + "| `retry` | `bool` | 是否启用自动重试 |" + Environment.NewLine;
        }

        public void CopyAll()
        {
            try
            {
                Clipboard.SetText(EditorText ?? string.Empty);
                _toastService.Show("编辑器内容已复制到剪贴板", null, ToastType.Success, ToastStyleVariant.CompactPill, 2000);
            }
            catch
            {
                _toastService.Warning("剪贴板繁忙，请手动 Ctrl+A / Ctrl+C 复制。", "复制提示");
            }
        }

        public void ResetTemplate()
        {
            EditorText = GetStarterTemplate(ActiveSyntaxKey);
            _toastService.Show("已恢复当前语言默认示例", null, ToastType.Info, ToastStyleVariant.CompactPill, 2000);
        }

        public void OpenLocalFile()
        {
            OpenFileDialog dlg = new OpenFileDialog
            {
                Title = "打开脚本或文档文件",
                Filter = "支持的文件 (*.md;*.py;*.cs;*.json;*.sql;*.xml;*.txt)|*.md;*.py;*.cs;*.json;*.sql;*.xml;*.txt|所有文件 (*.*)|*.*"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    string ext = Path.GetExtension(dlg.FileName) ?? string.Empty;
                    foreach (EditorLanguageOption opt in LanguageOptions)
                    {
                        if (string.Equals(opt.Extension, ext, StringComparison.OrdinalIgnoreCase))
                        {
                            SelectedLanguage = opt;
                            break;
                        }
                    }

                    EditorText = File.ReadAllText(dlg.FileName, Encoding.UTF8);
                    CurrentFileName = Path.GetFileName(dlg.FileName);
                    _toastService.Success("已加载文件：" + CurrentFileName, "打开成功");
                }
                catch (Exception ex)
                {
                    _toastService.Error("读取文件失败：" + ex.Message, "打开失败");
                }
            }
        }

        public void SaveLocalFile()
        {
            string ext = SelectedLanguage != null ? SelectedLanguage.Extension : ".txt";
            SaveFileDialog dlg = new SaveFileDialog
            {
                Title = "保存文件",
                FileName = CurrentFileName,
                DefaultExt = ext,
                Filter = string.Format("{0} (*{1})|*{1}|所有文件 (*.*)|*.*",
                    SelectedLanguage != null ? SelectedLanguage.DisplayName : "文本文件", ext)
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(dlg.FileName, EditorText ?? string.Empty, new UTF8Encoding(false));
                    CurrentFileName = Path.GetFileName(dlg.FileName);
                    _toastService.Success("已保存到：" + dlg.FileName, "保存成功");
                }
                catch (Exception ex)
                {
                    _toastService.Error("保存文件失败：" + ex.Message, "保存失败");
                }
            }
        }
        #endregion

        private static string GetStarterTemplate(string syntaxKey)
        {
            switch (syntaxKey)
            {
                case "Python":
                    return
@"# -*- coding: utf-8 -*-
""""""工业设备遥测采集脚本示例 (Python)""""""
import json
from datetime import datetime

class SensorCollector:
    def __init__(self, station_id: str, threshold: float = 80.0):
        self.station_id = station_id
        self.threshold = threshold

    def evaluate(self, temperatures):
        avg_temp = sum(temperatures) / max(len(temperatures), 1)
        status = ""ALARM"" if avg_temp >= self.threshold else ""NORMAL""
        return {
            ""station"": self.station_id,
            ""avg_temp"": round(avg_temp, 2),
            ""status"": status,
            ""timestamp"": datetime.now().isoformat()
        }

if __name__ == ""__main__"":
    collector = SensorCollector(""SHOP-A1"", threshold=75.5)
    result = collector.evaluate([71.2, 74.8, 79.4, 76.1])
    print(json.dumps(result, ensure_ascii=False, indent=2))
";
                case "C#":
                    return
@"using System;
using System.Collections.Generic;
using System.Linq;

namespace Mts.Diagnostics
{
    public class HealthChecker
    {
        public string CheckNodes(IEnumerable<double> latenciesMs)
        {
            double avg = latenciesMs.DefaultIfEmpty(0).Average();
            return avg > 120 ? $""WARN: 平均延迟 {avg:F1}ms"" : $""OK: 平均延迟 {avg:F1}ms"";
        }
    }
}
";
                case "JSON":
                    return
@"{
  ""service"": ""mts-telemetry-gateway"",
  ""version"": ""2.4.0"",
  ""mqtt"": {
    ""broker"": ""10.10.2.18"",
    ""port"": 1883,
    ""autoReconnect"": true
  },
  ""channels"": [""PLC-A1"", ""SENSOR-B2"", ""ENERGY-C3""]
}
";
                case "SQL":
                    return
@"-- 查询近 7 天各车间告警数量 Top 5
SELECT
    w.WorkshopName,
    COUNT(a.AlarmId) AS AlarmCount,
    AVG(a.DurationSec) AS AvgDuration
FROM dbo.AlarmLogs a
INNER JOIN dbo.Workshops w ON a.WorkshopId = w.Id
WHERE a.CreatedAt >= DATEADD(DAY, -7, GETDATE())
GROUP BY w.WorkshopName
ORDER BY AlarmCount DESC;
";
                case "XML":
                    return
@"<?xml version=""1.0"" encoding=""utf-8""?>
<StationConfig name=""EastBase-01"" enabled=""true"">
  <Channels>
    <Channel id=""CH-01"" protocol=""ModbusTCP"" intervalMs=""500"" />
    <Channel id=""CH-02"" protocol=""OPC-UA"" intervalMs=""1000"" />
  </Channels>
</StationConfig>
";
                default:
                    return
@"# MTS 工具台 · Markdown & 代码编辑器

> 基于 **AvalonEdit**（原生 WPF 代码编辑内核）+ 轻量原生 **FlowDocument** 实时分屏预览，零 WebView2 依赖。

## 核心特性

- 支持 **Markdown (.md)** 左编右看实时渲染，支持 **加粗**、*斜体*、`行内代码`、表格与代码块
- 支持切换 **Python (.py)**、**C# (.cs)**、**JSON**、**SQL**、**XML** 语法高亮
- 支持 `Ctrl+F` 快捷查找、行号显示、自动换行、字体缩放、本地文件打开与保存

## 快捷对比表

| 模式 | 扩展名 | 典型用途 |
| --- | --- | --- |
| Markdown | `.md` | 运维手册、变更说明、接口文档 |
| Python | `.py` | 数据清洗脚本、算法测试、边缘采集规则 |
| SQL | `.sql` | 报表查询、历史数据排查 |

## 代码块示例

```python
def calc_efficiency(output_kw, input_kw):
    return round((output_kw / input_kw) * 100, 2)
```
";
            }
        }
    }
}
