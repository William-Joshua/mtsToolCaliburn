using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace mtsToolCaliburn.Commons.Editor
{
    /// <summary>
    /// 轻量级原生 WPF Markdown 实时渲染器（零外部依赖）：
    /// 支持标题（H1~H4）、代码块、引用块、列表、表格、分割线以及粗体/斜体/行内代码。
    /// </summary>
    public static class MarkdownPreviewBehavior
    {
        private static readonly Regex InlineTokenRegex =
            new Regex(@"(\*\*[^*]+\*\*|`[^`]+`|\*[^*]+\*)", RegexOptions.Compiled);

        public static readonly DependencyProperty MarkdownTextProperty =
            DependencyProperty.RegisterAttached(
                "MarkdownText",
                typeof(string),
                typeof(MarkdownPreviewBehavior),
                new PropertyMetadata(string.Empty, OnMarkdownTextChanged));

        public static string GetMarkdownText(DependencyObject obj) => (string)obj.GetValue(MarkdownTextProperty);
        public static void SetMarkdownText(DependencyObject obj, string value) => obj.SetValue(MarkdownTextProperty, value);

        private static void OnMarkdownTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            FlowDocumentScrollViewer viewer = d as FlowDocumentScrollViewer;
            if (viewer == null)
            {
                return;
            }

            string md = e.NewValue as string ?? string.Empty;
            viewer.Document = BuildFlowDocument(md);
        }

        private static FlowDocument BuildFlowDocument(string markdown)
        {
            FlowDocument doc = new FlowDocument
            {
                PagePadding = new Thickness(18, 14, 18, 18),
                FontFamily = new FontFamily("Segoe UI, Microsoft YaHei UI"),
                FontSize = 13.5,
                LineHeight = 22
            };

            string[] lines = (markdown ?? string.Empty).Replace("\r\n", "\n").Split('\n');
            int i = 0;
            while (i < lines.Length)
            {
                string line = lines[i];
                string trimmed = line.Trim();

                // 空行
                if (string.IsNullOrEmpty(trimmed))
                {
                    i++;
                    continue;
                }

                // 围栏代码块 ```
                if (trimmed.StartsWith("```", StringComparison.Ordinal))
                {
                    List<string> codeLines = new List<string>();
                    i++;
                    while (i < lines.Length && !lines[i].Trim().StartsWith("```", StringComparison.Ordinal))
                    {
                        codeLines.Add(lines[i]);
                        i++;
                    }
                    if (i < lines.Length)
                    {
                        i++; // 跳过闭合 ```
                    }

                    Paragraph codePara = new Paragraph(new Run(string.Join(Environment.NewLine, codeLines)))
                    {
                        FontFamily = new FontFamily("Consolas"),
                        FontSize = 12,
                        LineHeight = 18,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#d4d4d4")),
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#181e27")),
                        BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2b3746")),
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(12, 10, 12, 10),
                        Margin = new Thickness(0, 6, 0, 10)
                    };
                    doc.Blocks.Add(codePara);
                    continue;
                }

                // 分割线 ---
                if (trimmed == "---" || trimmed == "***")
                {
                    BlockUIContainer hr = new BlockUIContainer(new Border
                    {
                        Height = 1,
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#44546a")),
                        Opacity = 0.4,
                        Margin = new Thickness(0, 8, 0, 8)
                    });
                    doc.Blocks.Add(hr);
                    i++;
                    continue;
                }

                // 标题 # ~ ####
                if (trimmed.StartsWith("#", StringComparison.Ordinal))
                {
                    int level = 0;
                    while (level < trimmed.Length && trimmed[level] == '#' && level < 4)
                    {
                        level++;
                    }
                    string headingText = trimmed.Substring(level).Trim();
                    double fontSize = level == 1 ? 22 : (level == 2 ? 18 : (level == 3 ? 15.5 : 14));
                    Paragraph h = new Paragraph
                    {
                        FontSize = fontSize,
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(0, level == 1 ? 4 : 12, 0, 6),
                        Padding = new Thickness(0, 0, 0, level <= 2 ? 4 : 0),
                        BorderBrush = level <= 2 ? new SolidColorBrush((Color)ColorConverter.ConvertFromString("#44546a")) : null,
                        BorderThickness = level <= 2 ? new Thickness(0, 0, 0, 1) : new Thickness(0)
                    };
                    AddFormattedInlines(h.Inlines, headingText);
                    doc.Blocks.Add(h);
                    i++;
                    continue;
                }

                // 引用块 >
                if (trimmed.StartsWith(">", StringComparison.Ordinal))
                {
                    List<string> quoteLines = new List<string>();
                    while (i < lines.Length && lines[i].Trim().StartsWith(">", StringComparison.Ordinal))
                    {
                        quoteLines.Add(lines[i].Trim().TrimStart('>').Trim());
                        i++;
                    }
                    Paragraph q = new Paragraph
                    {
                        BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#b66dff")),
                        BorderThickness = new Thickness(3, 0, 0, 0),
                        Padding = new Thickness(12, 6, 8, 6),
                        Margin = new Thickness(0, 6, 0, 10),
                        Background = new SolidColorBrush(Color.FromArgb(24, 182, 109, 255)),
                        FontStyle = FontStyles.Italic
                    };
                    AddFormattedInlines(q.Inlines, string.Join(" ", quoteLines));
                    doc.Blocks.Add(q);
                    continue;
                }

                // 简易管道表格 | a | b |
                if (trimmed.StartsWith("|", StringComparison.Ordinal) && i + 1 < lines.Length && lines[i + 1].Trim().StartsWith("|", StringComparison.Ordinal) && lines[i + 1].Contains("-"))
                {
                    Table table = ParseMarkdownTable(lines, ref i);
                    doc.Blocks.Add(table);
                    continue;
                }

                // 无序列表 - / *
                if (trimmed.StartsWith("- ", StringComparison.Ordinal) || trimmed.StartsWith("* ", StringComparison.Ordinal))
                {
                    List list = new List { MarkerStyle = TextMarkerStyle.Disc, Margin = new Thickness(0, 4, 0, 8), Padding = new Thickness(20, 0, 0, 0) };
                    while (i < lines.Length)
                    {
                        string t = lines[i].Trim();
                        if (!t.StartsWith("- ", StringComparison.Ordinal) && !t.StartsWith("* ", StringComparison.Ordinal))
                        {
                            break;
                        }
                        Paragraph p = new Paragraph { Margin = new Thickness(0, 2, 0, 2) };
                        AddFormattedInlines(p.Inlines, t.Substring(2).Trim());
                        list.ListItems.Add(new ListItem(p));
                        i++;
                    }
                    doc.Blocks.Add(list);
                    continue;
                }

                // 普通段落
                Paragraph para = new Paragraph { Margin = new Thickness(0, 4, 0, 8) };
                AddFormattedInlines(para.Inlines, trimmed);
                doc.Blocks.Add(para);
                i++;
            }

            return doc;
        }

        private static Table ParseMarkdownTable(string[] lines, ref int index)
        {
            string[] headers = SplitTableCells(lines[index]);
            index += 2; // 跳过表头与分隔行

            Table table = new Table
            {
                CellSpacing = 0,
                Margin = new Thickness(0, 6, 0, 12),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#44546a")),
                BorderThickness = new Thickness(1)
            };

            for (int c = 0; c < headers.Length; c++)
            {
                table.Columns.Add(new TableColumn());
            }

            TableRowGroup group = new TableRowGroup();

            TableRow headerRow = new TableRow
            {
                Background = new SolidColorBrush(Color.FromArgb(40, 182, 109, 255)),
                FontWeight = FontWeights.SemiBold
            };
            foreach (string h in headers)
            {
                TableCell cell = new TableCell(new Paragraph(new Run(h)) { Margin = new Thickness(0) })
                {
                    Padding = new Thickness(8, 6, 8, 6),
                    BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#44546a")),
                    BorderThickness = new Thickness(0, 0, 1, 1)
                };
                headerRow.Cells.Add(cell);
            }
            group.Rows.Add(headerRow);

            while (index < lines.Length && lines[index].Trim().StartsWith("|", StringComparison.Ordinal))
            {
                string[] cells = SplitTableCells(lines[index]);
                TableRow row = new TableRow();
                for (int c = 0; c < headers.Length; c++)
                {
                    string val = c < cells.Length ? cells[c] : string.Empty;
                    Paragraph p = new Paragraph { Margin = new Thickness(0) };
                    AddFormattedInlines(p.Inlines, val);
                    row.Cells.Add(new TableCell(p)
                    {
                        Padding = new Thickness(8, 5, 8, 5),
                        BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#44546a")),
                        BorderThickness = new Thickness(0, 0, 1, 1)
                    });
                }
                group.Rows.Add(row);
                index++;
            }

            table.RowGroups.Add(group);
            return table;
        }

        private static string[] SplitTableCells(string line)
        {
            string trimmed = line.Trim().Trim('|');
            string[] parts = trimmed.Split('|');
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }
            return parts;
        }

        private static void AddFormattedInlines(InlineCollection inlines, string text)
        {
            int lastPos = 0;
            foreach (Match m in InlineTokenRegex.Matches(text))
            {
                if (m.Index > lastPos)
                {
                    inlines.Add(new Run(text.Substring(lastPos, m.Index - lastPos)));
                }

                string token = m.Value;
                if (token.StartsWith("**", StringComparison.Ordinal) && token.EndsWith("**", StringComparison.Ordinal))
                {
                    inlines.Add(new Bold(new Run(token.Substring(2, token.Length - 4))));
                }
                else if (token.StartsWith("`", StringComparison.Ordinal) && token.EndsWith("`", StringComparison.Ordinal))
                {
                    inlines.Add(new Run(" " + token.Substring(1, token.Length - 2) + " ")
                    {
                        FontFamily = new FontFamily("Consolas"),
                        FontSize = 12,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1bcfb4")),
                        Background = new SolidColorBrush(Color.FromArgb(30, 27, 207, 180))
                    });
                }
                else if (token.StartsWith("*", StringComparison.Ordinal) && token.EndsWith("*", StringComparison.Ordinal))
                {
                    inlines.Add(new Italic(new Run(token.Substring(1, token.Length - 2))));
                }

                lastPos = m.Index + m.Length;
            }

            if (lastPos < text.Length)
            {
                inlines.Add(new Run(text.Substring(lastPos)));
            }
        }
    }
}
