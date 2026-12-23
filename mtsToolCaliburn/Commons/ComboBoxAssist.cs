using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 通用 ComboBox 附加属性与行为：
    /// 支持占位水印、多选展示文本、表格列头模板、树状下拉数据源与节点回写联动。
    /// </summary>
    public static class ComboBoxAssist
    {
        #region Placeholder / DisplayText
        public static readonly DependencyProperty PlaceholderProperty =
            DependencyProperty.RegisterAttached(
                "Placeholder",
                typeof(string),
                typeof(ComboBoxAssist),
                new PropertyMetadata("请选择..."));

        public static string GetPlaceholder(DependencyObject obj) => (string)obj.GetValue(PlaceholderProperty);
        public static void SetPlaceholder(DependencyObject obj, string value) => obj.SetValue(PlaceholderProperty, value);

        public static readonly DependencyProperty DisplayTextProperty =
            DependencyProperty.RegisterAttached(
                "DisplayText",
                typeof(string),
                typeof(ComboBoxAssist),
                new PropertyMetadata(string.Empty));

        public static string GetDisplayText(DependencyObject obj) => (string)obj.GetValue(DisplayTextProperty);
        public static void SetDisplayText(DependencyObject obj, string value) => obj.SetValue(DisplayTextProperty, value);
        #endregion

        #region Table Dropdown Header
        public static readonly DependencyProperty TableHeaderProperty =
            DependencyProperty.RegisterAttached(
                "TableHeader",
                typeof(object),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static object GetTableHeader(DependencyObject obj) => obj.GetValue(TableHeaderProperty);
        public static void SetTableHeader(DependencyObject obj, object value) => obj.SetValue(TableHeaderProperty, value);

        public static readonly DependencyProperty DropDownWidthProperty =
            DependencyProperty.RegisterAttached(
                "DropDownWidth",
                typeof(double),
                typeof(ComboBoxAssist),
                new PropertyMetadata(double.NaN));

        public static double GetDropDownWidth(DependencyObject obj) => (double)obj.GetValue(DropDownWidthProperty);
        public static void SetDropDownWidth(DependencyObject obj, double value) => obj.SetValue(DropDownWidthProperty, value);
        #endregion

        #region Tree Dropdown Support
        public static readonly DependencyProperty TreeItemsSourceProperty =
            DependencyProperty.RegisterAttached(
                "TreeItemsSource",
                typeof(IEnumerable),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static IEnumerable GetTreeItemsSource(DependencyObject obj) => (IEnumerable)obj.GetValue(TreeItemsSourceProperty);
        public static void SetTreeItemsSource(DependencyObject obj, IEnumerable value) => obj.SetValue(TreeItemsSourceProperty, value);

        public static readonly DependencyProperty TreeSelectedItemProperty =
            DependencyProperty.RegisterAttached(
                "TreeSelectedItem",
                typeof(object),
                typeof(ComboBoxAssist),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public static object GetTreeSelectedItem(DependencyObject obj) => obj.GetValue(TreeSelectedItemProperty);
        public static void SetTreeSelectedItem(DependencyObject obj, object value) => obj.SetValue(TreeSelectedItemProperty, value);

        public static readonly DependencyProperty TreeItemTemplateProperty =
            DependencyProperty.RegisterAttached(
                "TreeItemTemplate",
                typeof(DataTemplate),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null));

        public static DataTemplate GetTreeItemTemplate(DependencyObject obj) => (DataTemplate)obj.GetValue(TreeItemTemplateProperty);
        public static void SetTreeItemTemplate(DependencyObject obj, DataTemplate value) => obj.SetValue(TreeItemTemplateProperty, value);

        public static readonly DependencyProperty TreeLeafOnlyProperty =
            DependencyProperty.RegisterAttached(
                "TreeLeafOnly",
                typeof(bool),
                typeof(ComboBoxAssist),
                new PropertyMetadata(false));

        public static bool GetTreeLeafOnly(DependencyObject obj) => (bool)obj.GetValue(TreeLeafOnlyProperty);
        public static void SetTreeLeafOnly(DependencyObject obj, bool value) => obj.SetValue(TreeLeafOnlyProperty, value);

        /// <summary>
        /// 挂载在 select-tree 模板内部 TreeView 上，选中节点后回写到宿主 ComboBox 并自动关闭下拉。
        /// </summary>
        public static readonly DependencyProperty AttachTreeHostProperty =
            DependencyProperty.RegisterAttached(
                "AttachTreeHost",
                typeof(ComboBox),
                typeof(ComboBoxAssist),
                new PropertyMetadata(null, OnAttachTreeHostChanged));

        public static ComboBox GetAttachTreeHost(DependencyObject obj) => (ComboBox)obj.GetValue(AttachTreeHostProperty);
        public static void SetAttachTreeHost(DependencyObject obj, ComboBox value) => obj.SetValue(AttachTreeHostProperty, value);

        private static void OnAttachTreeHostChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            TreeView treeView = d as TreeView;
            if (treeView == null)
            {
                return;
            }

            treeView.PreviewMouseLeftButtonUp -= OnTreeViewPreviewMouseLeftButtonUp;
            if (e.NewValue is ComboBox)
            {
                treeView.PreviewMouseLeftButtonUp += OnTreeViewPreviewMouseLeftButtonUp;
            }
        }

        private static void OnTreeViewPreviewMouseLeftButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            TreeView treeView = sender as TreeView;
            if (treeView == null)
            {
                return;
            }

            ComboBox host = GetAttachTreeHost(treeView);
            if (host == null)
            {
                return;
            }

            DependencyObject src = e.OriginalSource as DependencyObject;
            if (src == null)
            {
                return;
            }

            // 如果点击的是展开/折叠小箭头 ToggleButton，交由 TreeView 自身展开/折叠，不触发选中与关闭
            if (FindVisualParent<System.Windows.Controls.Primitives.ToggleButton>(src, treeView) != null)
            {
                return;
            }

            // 查找被点击的最内层 TreeViewItem（确保点子节点时精准命中子节点而非父节点）
            TreeViewItem item = FindVisualParent<TreeViewItem>(src, treeView);
            if (item == null)
            {
                return;
            }

            object clickedNode = item.DataContext;
            if (clickedNode == null)
            {
                return;
            }

            if (GetTreeLeafOnly(host) && HasChildItems(clickedNode))
            {
                // 仅允许选择叶子节点时，点击父节点仅切换展开/折叠
                item.IsExpanded = !item.IsExpanded;
                e.Handled = true;
                return;
            }

            item.IsSelected = true;
            SetTreeSelectedItem(host, clickedNode);
            host.IsDropDownOpen = false;
            e.Handled = true;
        }

        private static T FindVisualParent<T>(DependencyObject current, DependencyObject stopAt) where T : DependencyObject
        {
            while (current != null && !ReferenceEquals(current, stopAt))
            {
                T match = current as T;
                if (match != null)
                {
                    return match;
                }

                current = current is Visual || current is System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            return null;
        }

        private static bool HasChildItems(object node)
        {
            if (node == null)
            {
                return false;
            }

            var prop = node.GetType().GetProperty("Children");
            if (prop == null)
            {
                return false;
            }

            IEnumerable children = prop.GetValue(node, null) as IEnumerable;
            if (children == null)
            {
                return false;
            }

            IEnumerator enumerator = children.GetEnumerator();
            try
            {
                return enumerator.MoveNext();
            }
            finally
            {
                IDisposable disposable = enumerator as IDisposable;
                if (disposable != null)
                {
                    disposable.Dispose();
                }
            }
        }
        #endregion
    }
}
