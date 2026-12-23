using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using ICSharpCode.AvalonEdit.Search;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Xml;

namespace mtsToolCaliburn.Commons.Editor
{
    /// <summary>
    /// AvalonEdit MVVM 附加行为：
    /// 1) 双向绑定 TextEditor.Text（不重置光标）；
    /// 2) 切换语法高亮（内置 C#/XML + 自定义 Python/Markdown/JSON/SQL .xshd）；
    /// 3) 安装 Ctrl+F 搜索面板并回写当前光标行/列号。
    /// </summary>
    public static class AvalonEditBehavior
    {
        private static readonly Dictionary<string, IHighlightingDefinition> CustomHighlightings
            = new Dictionary<string, IHighlightingDefinition>(StringComparer.OrdinalIgnoreCase);

        private static bool _isUpdatingFromEditor;

        #region BoundText
        public static readonly DependencyProperty BoundTextProperty =
            DependencyProperty.RegisterAttached(
                "BoundText",
                typeof(string),
                typeof(AvalonEditBehavior),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnBoundTextChanged));

        public static string GetBoundText(DependencyObject obj) => (string)obj.GetValue(BoundTextProperty);
        public static void SetBoundText(DependencyObject obj, string value) => obj.SetValue(BoundTextProperty, value);

        private static void OnBoundTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TextEditor editor = d as TextEditor;
            if (editor == null)
            {
                return;
            }

            editor.TextChanged -= OnEditorTextChanged;
            editor.TextChanged += OnEditorTextChanged;

            if (!_isUpdatingFromEditor)
            {
                string newText = e.NewValue as string ?? string.Empty;
                if (!string.Equals(editor.Text, newText, StringComparison.Ordinal))
                {
                    int caretOffset = editor.CaretOffset;
                    editor.Text = newText;
                    editor.CaretOffset = Math.Min(caretOffset, newText.Length);
                }
            }
        }

        private static void OnEditorTextChanged(object sender, EventArgs e)
        {
            TextEditor editor = sender as TextEditor;
            if (editor == null)
            {
                return;
            }

            _isUpdatingFromEditor = true;
            try
            {
                SetBoundText(editor, editor.Text);
            }
            finally
            {
                _isUpdatingFromEditor = false;
            }
        }
        #endregion

        #region SyntaxLanguage
        public static readonly DependencyProperty SyntaxLanguageProperty =
            DependencyProperty.RegisterAttached(
                "SyntaxLanguage",
                typeof(string),
                typeof(AvalonEditBehavior),
                new PropertyMetadata(string.Empty, OnSyntaxLanguageChanged));

        public static string GetSyntaxLanguage(DependencyObject obj) => (string)obj.GetValue(SyntaxLanguageProperty);
        public static void SetSyntaxLanguage(DependencyObject obj, string value) => obj.SetValue(SyntaxLanguageProperty, value);

        private static void OnSyntaxLanguageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TextEditor editor = d as TextEditor;
            if (editor == null)
            {
                return;
            }

            string lang = e.NewValue as string ?? string.Empty;
            editor.SyntaxHighlighting = ResolveHighlighting(lang);
        }

        private static IHighlightingDefinition ResolveHighlighting(string lang)
        {
            if (string.IsNullOrWhiteSpace(lang))
            {
                return null;
            }

            if (lang.IndexOf("Python", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return GetOrLoadCustom("Python", PythonXshd);
            }
            if (lang.IndexOf("Markdown", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return GetOrLoadCustom("Markdown", MarkdownXshd);
            }
            if (lang.IndexOf("JSON", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return GetOrLoadCustom("JSON", JsonXshd);
            }
            if (lang.IndexOf("SQL", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return GetOrLoadCustom("SQL", SqlXshd);
            }
            if (lang.IndexOf("C#", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return HighlightingManager.Instance.GetDefinition("C#");
            }
            if (lang.IndexOf("XML", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return HighlightingManager.Instance.GetDefinition("XML");
            }

            return HighlightingManager.Instance.GetDefinition(lang);
        }

        private static IHighlightingDefinition GetOrLoadCustom(string key, string xshdXml)
        {
            IHighlightingDefinition def;
            if (CustomHighlightings.TryGetValue(key, out def))
            {
                return def;
            }

            using (StringReader sr = new StringReader(xshdXml))
            using (XmlTextReader reader = new XmlTextReader(sr))
            {
                def = HighlightingLoader.Load(reader, HighlightingManager.Instance);
                CustomHighlightings[key] = def;
                return def;
            }
        }
        #endregion

        #region EnableSearchPanel & Caret Position Tracking
        public static readonly DependencyProperty EnableFeaturesProperty =
            DependencyProperty.RegisterAttached(
                "EnableFeatures",
                typeof(bool),
                typeof(AvalonEditBehavior),
                new PropertyMetadata(false, OnEnableFeaturesChanged));

        public static bool GetEnableFeatures(DependencyObject obj) => (bool)obj.GetValue(EnableFeaturesProperty);
        public static void SetEnableFeatures(DependencyObject obj, bool value) => obj.SetValue(EnableFeaturesProperty, value);

        public static readonly DependencyProperty CaretLineProperty =
            DependencyProperty.RegisterAttached(
                "CaretLine",
                typeof(int),
                typeof(AvalonEditBehavior),
                new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static int GetCaretLine(DependencyObject obj) => (int)obj.GetValue(CaretLineProperty);
        public static void SetCaretLine(DependencyObject obj, int value) => obj.SetValue(CaretLineProperty, value);

        public static readonly DependencyProperty CaretColumnProperty =
            DependencyProperty.RegisterAttached(
                "CaretColumn",
                typeof(int),
                typeof(AvalonEditBehavior),
                new FrameworkPropertyMetadata(1, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static int GetCaretColumn(DependencyObject obj) => (int)obj.GetValue(CaretColumnProperty);
        public static void SetCaretColumn(DependencyObject obj, int value) => obj.SetValue(CaretColumnProperty, value);

        private static void OnEnableFeaturesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TextEditor editor = d as TextEditor;
            if (editor == null || !(bool)e.NewValue)
            {
                return;
            }

            SearchPanel.Install(editor);
            editor.TextArea.Caret.PositionChanged += (s, args) =>
            {
                SetCaretLine(editor, editor.TextArea.Caret.Line);
                SetCaretColumn(editor, editor.TextArea.Caret.Column);
            };
        }
        #endregion

        #region Custom XSHD Definitions (Python / Markdown / JSON / SQL)
        private const string PythonXshd = @"<?xml version=""1.0""?>
<SyntaxDefinition name=""Python"" extensions="".py"" xmlns=""http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008"">
  <Color name=""Comment"" foreground=""#6A9955"" fontStyle=""italic"" />
  <Color name=""String"" foreground=""#CE9178"" />
  <Color name=""Keyword"" foreground=""#C586C0"" fontWeight=""bold"" />
  <Color name=""Builtin"" foreground=""#4EC9B0"" />
  <Color name=""Number"" foreground=""#B5CEA8"" />
  <Color name=""Decorator"" foreground=""#DCDCAA"" />
  <RuleSet>
    <Span color=""Comment"" begin=""#"" />
    <Span color=""String"" multiline=""true"" begin=""&quot;&quot;&quot;"" end=""&quot;&quot;&quot;"" />
    <Span color=""String"" multiline=""true"" begin=""'''"" end=""'''"" />
    <Span color=""String"" begin=""&quot;"" end=""&quot;"">
      <RuleSet><Span begin=""\\"" end=""."" /></RuleSet>
    </Span>
    <Span color=""String"" begin=""'"" end=""'"">
      <RuleSet><Span begin=""\\"" end=""."" /></RuleSet>
    </Span>
    <Rule color=""Decorator"">@[A-Za-z_][A-Za-z0-9_\.]*</Rule>
    <Rule color=""Number"">\b0[xX][0-9a-fA-F]+\b|\b\d+(\.\d+)?([eE][+-]?\d+)?\b</Rule>
    <Keywords color=""Keyword"">
      <Word>and</Word><Word>as</Word><Word>assert</Word><Word>async</Word><Word>await</Word>
      <Word>break</Word><Word>class</Word><Word>continue</Word><Word>def</Word><Word>del</Word>
      <Word>elif</Word><Word>else</Word><Word>except</Word><Word>False</Word><Word>finally</Word>
      <Word>for</Word><Word>from</Word><Word>global</Word><Word>if</Word><Word>import</Word>
      <Word>in</Word><Word>is</Word><Word>lambda</Word><Word>None</Word><Word>nonlocal</Word>
      <Word>not</Word><Word>or</Word><Word>pass</Word><Word>raise</Word><Word>return</Word>
      <Word>True</Word><Word>try</Word><Word>while</Word><Word>with</Word><Word>yield</Word>
    </Keywords>
    <Keywords color=""Builtin"">
      <Word>print</Word><Word>len</Word><Word>range</Word><Word>dict</Word><Word>list</Word>
      <Word>set</Word><Word>tuple</Word><Word>str</Word><Word>int</Word><Word>float</Word>
      <Word>bool</Word><Word>open</Word><Word>enumerate</Word><Word>zip</Word><Word>sum</Word>
      <Word>min</Word><Word>max</Word><Word>self</Word><Word>super</Word><Word>Exception</Word>
    </Keywords>
  </RuleSet>
</SyntaxDefinition>";

        private const string MarkdownXshd = @"<?xml version=""1.0""?>
<SyntaxDefinition name=""Markdown"" extensions="".md"" xmlns=""http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008"">
  <Color name=""Heading"" foreground=""#569CD6"" fontWeight=""bold"" />
  <Color name=""CodeBlock"" foreground=""#CE9178"" />
  <Color name=""InlineCode"" foreground=""#4EC9B0"" />
  <Color name=""Bold"" foreground=""#DCDCAA"" fontWeight=""bold"" />
  <Color name=""Quote"" foreground=""#6A9955"" fontStyle=""italic"" />
  <Color name=""ListMarker"" foreground=""#C586C0"" fontWeight=""bold"" />
  <RuleSet>
    <Span color=""CodeBlock"" multiline=""true"" begin=""```"" end=""```"" />
    <Span color=""InlineCode"" begin=""`"" end=""`"" />
    <Span color=""Heading"" begin=""^\s*#{1,6}\s+"" />
    <Span color=""Quote"" begin=""^\s*&gt;"" />
    <Rule color=""Bold"">\*\*[^*]+\*\*</Rule>
    <Rule color=""ListMarker"">(?&lt;=^\s*)(?:[-*+]|\d+\.)(?=\s)</Rule>
  </RuleSet>
</SyntaxDefinition>";

        private const string JsonXshd = @"<?xml version=""1.0""?>
<SyntaxDefinition name=""JSON"" extensions="".json"" xmlns=""http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008"">
  <Color name=""String"" foreground=""#CE9178"" />
  <Color name=""Key"" foreground=""#9CDCFE"" />
  <Color name=""Number"" foreground=""#B5CEA8"" />
  <Color name=""Literal"" foreground=""#569CD6"" fontWeight=""bold"" />
  <RuleSet>
    <Rule color=""Key"">&quot;[^&quot;\\]*&quot;(?=\s*:)</Rule>
    <Span color=""String"" begin=""&quot;"" end=""&quot;"">
      <RuleSet><Span begin=""\\"" end=""."" /></RuleSet>
    </Span>
    <Rule color=""Number"">-?\b\d+(\.\d+)?([eE][+-]?\d+)?\b</Rule>
    <Keywords color=""Literal"">
      <Word>true</Word><Word>false</Word><Word>null</Word>
    </Keywords>
  </RuleSet>
</SyntaxDefinition>";

        private const string SqlXshd = @"<?xml version=""1.0""?>
<SyntaxDefinition name=""SQL"" extensions="".sql"" xmlns=""http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008"">
  <Color name=""Comment"" foreground=""#6A9955"" fontStyle=""italic"" />
  <Color name=""String"" foreground=""#CE9178"" />
  <Color name=""Keyword"" foreground=""#569CD6"" fontWeight=""bold"" />
  <Color name=""Number"" foreground=""#B5CEA8"" />
  <RuleSet ignoreCase=""true"">
    <Span color=""Comment"" begin=""--"" />
    <Span color=""Comment"" multiline=""true"" begin=""/\*"" end=""\*/"" />
    <Span color=""String"" begin=""'"" end=""'"" />
    <Rule color=""Number"">\b\d+(\.\d+)?\b</Rule>
    <Keywords color=""Keyword"">
      <Word>SELECT</Word><Word>FROM</Word><Word>WHERE</Word><Word>INNER</Word><Word>LEFT</Word>
      <Word>RIGHT</Word><Word>JOIN</Word><Word>ON</Word><Word>GROUP</Word><Word>BY</Word>
      <Word>ORDER</Word><Word>ASC</Word><Word>DESC</Word><Word>INSERT</Word><Word>INTO</Word>
      <Word>VALUES</Word><Word>UPDATE</Word><Word>SET</Word><Word>DELETE</Word><Word>AS</Word>
      <Word>AND</Word><Word>OR</Word><Word>NOT</Word><Word>IN</Word><Word>TOP</Word>
      <Word>LIMIT</Word><Word>COUNT</Word><Word>SUM</Word><Word>AVG</Word><Word>HAVING</Word>
      <Word>CASE</Word><Word>WHEN</Word><Word>THEN</Word><Word>ELSE</Word><Word>END</Word>
    </Keywords>
  </RuleSet>
</SyntaxDefinition>";
        #endregion
    }
}
