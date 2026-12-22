using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace mtsToolCaliburn.Commons.DataTable
{
    /// <summary>
    /// 鱼骨/树形表格节点模型：用户只需按树结构组装 Children 并直接交给 FishboneTableController 即可。
    /// </summary>
    public class FishboneNode : PropertyChangedBase
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public string Owner { get; set; }
        public double Progress { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }

        public ObservableCollection<FishboneNode> Children { get; } = new ObservableCollection<FishboneNode>();

        public bool HasChildren
        {
            get { return Children.Count > 0; }
        }

        private bool _isExpanded = true;
        public bool IsExpanded
        {
            get { return _isExpanded; }
            set
            {
                if (_isExpanded == value)
                {
                    return;
                }

                _isExpanded = value;
                NotifyOfPropertyChange(() => IsExpanded);
            }
        }

        public FishboneNode(
            string code,
            string title,
            string category,
            string owner,
            double progress,
            string status,
            string remark = "",
            bool isExpanded = true)
        {
            Code = code;
            Title = title;
            Category = category;
            Owner = owner;
            Progress = progress;
            Status = status;
            Remark = remark;
            _isExpanded = isExpanded;
        }

        public FishboneNode AddChild(FishboneNode child)
        {
            if (child != null)
            {
                Children.Add(child);
                NotifyOfPropertyChange(() => HasChildren);
            }
            return child;
        }
    }

    /// <summary>
    /// 扁平化后的鱼骨行视图项：携带层级深度与祖先分支连线状态，供 DataGrid 与 FishboneConnector 直接渲染。
    /// </summary>
    public class FishboneFlatRow : PropertyChangedBase
    {
        public FishboneNode Node { get; }
        public int Level { get; }
        public bool IsLastChild { get; }
        public bool[] AncestorHasNextSibling { get; }

        public bool HasChildren { get { return Node.HasChildren; } }

        public bool IsExpanded
        {
            get { return Node.IsExpanded; }
            set
            {
                if (Node.IsExpanded == value)
                {
                    return;
                }

                Node.IsExpanded = value;
                NotifyOfPropertyChange(() => IsExpanded);
                NotifyOfPropertyChange(() => ShowChildStub);
            }
        }

        public bool ShowChildStub
        {
            get { return Node.HasChildren && Node.IsExpanded; }
        }

        public FishboneFlatRow(FishboneNode node, int level, bool isLastChild, bool[] ancestorHasNextSibling)
        {
            Node = node;
            Level = level;
            IsLastChild = isLastChild;
            AncestorHasNextSibling = ancestorHasNextSibling ?? new bool[0];
        }
    }

    /// <summary>
    /// 鱼骨表格控制器：将树形 FishboneNode 集合自动扁平化为带分支连线信息的 VisibleRows，
    /// 支持节点展开/收起、全部展开、全部收起与动态增删子节点。
    /// </summary>
    public class FishboneTableController : PropertyChangedBase
    {
        private readonly ObservableCollection<FishboneNode> _roots;
        private readonly HashSet<FishboneNode> _subscribedNodes = new HashSet<FishboneNode>();

        public ObservableCollection<FishboneNode> Roots { get { return _roots; } }
        public ObservableCollection<FishboneFlatRow> VisibleRows { get; } = new ObservableCollection<FishboneFlatRow>();

        public FishboneTableController(ObservableCollection<FishboneNode> roots)
        {
            _roots = roots ?? new ObservableCollection<FishboneNode>();
            _roots.CollectionChanged += OnTreeCollectionChanged;
            Refresh();
        }

        public void ExpandAll()
        {
            SetExpandedRecursive(_roots, true);
            Refresh();
        }

        public void CollapseAll()
        {
            SetExpandedRecursive(_roots, false);
            Refresh();
        }

        public new void Refresh()
        {
            VisibleRows.Clear();
            FlattenNodes(_roots, 0, new bool[0]);
        }

        private void FlattenNodes(IList<FishboneNode> nodes, int level, bool[] ancestorHasNextSibling)
        {
            for (int i = 0; i < nodes.Count; i++)
            {
                FishboneNode node = nodes[i];
                bool isLast = i == nodes.Count - 1;

                SubscribeNode(node);

                VisibleRows.Add(new FishboneFlatRow(node, level, isLast, ancestorHasNextSibling));

                if (node.HasChildren && node.IsExpanded)
                {
                    bool[] childMask = new bool[ancestorHasNextSibling.Length + 1];
                    Array.Copy(ancestorHasNextSibling, childMask, ancestorHasNextSibling.Length);
                    // 当前层若还有后续兄弟节点，则下一层需要保留当前层的竖直主干线
                    childMask[ancestorHasNextSibling.Length] = level > 0 && !isLast;

                    FlattenNodes(node.Children, level + 1, childMask);
                }
            }
        }

        private void SubscribeNode(FishboneNode node)
        {
            if (node == null || !_subscribedNodes.Add(node))
            {
                return;
            }

            node.PropertyChanged += (s, e) =>
            {
                if (string.Equals(e.PropertyName, nameof(FishboneNode.IsExpanded), StringComparison.Ordinal))
                {
                    Refresh();
                }
            };

            node.Children.CollectionChanged += OnTreeCollectionChanged;
        }

        private void OnTreeCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            Refresh();
        }

        private static void SetExpandedRecursive(IList<FishboneNode> nodes, bool expanded)
        {
            foreach (FishboneNode node in nodes)
            {
                node.IsExpanded = expanded;
                if (node.HasChildren)
                {
                    SetExpandedRecursive(node.Children, expanded);
                }
            }
        }
    }
}
