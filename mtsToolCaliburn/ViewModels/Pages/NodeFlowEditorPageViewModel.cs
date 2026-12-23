using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Commons.Drawing;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class FlowConnectorViewModel : PropertyChangedBase
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public bool IsInput { get; set; }
        public int PortIndex { get; set; }
        public FlowNodeViewModel Owner { get; set; }

        private Point _anchor;
        public Point Anchor
        {
            get { return _anchor; }
            set { _anchor = value; NotifyOfPropertyChange(() => Anchor); }
        }

        private bool _isConnected;
        public bool IsConnected
        {
            get { return _isConnected; }
            set { _isConnected = value; NotifyOfPropertyChange(() => IsConnected); }
        }

        private bool _isPendingSource;
        public bool IsPendingSource
        {
            get { return _isPendingSource; }
            set { _isPendingSource = value; NotifyOfPropertyChange(() => IsPendingSource); }
        }
    }

    public class FlowNodeViewModel : PropertyChangedBase, IScadaDraggableItem
    {
        public const double NodeWidth = 204;
        private const double HeaderHeight = 32;
        private const double PortRowHeight = 26;

        private readonly System.Action _onMoved;

        public string Id { get; set; }
        public string Category { get; set; }
        public string HeaderColorHex { get; set; }

        private string _title;
        public string Title
        {
            get { return _title; }
            set { _title = value; NotifyOfPropertyChange(() => Title); }
        }

        private double _x;
        public double X
        {
            get { return _x; }
            set
            {
                if (Math.Abs(_x - value) < 0.01) return;
                _x = value;
                NotifyOfPropertyChange(() => X);
                RecalculateAnchors();
                if (_onMoved != null) _onMoved();
            }
        }

        private double _y;
        public double Y
        {
            get { return _y; }
            set
            {
                if (Math.Abs(_y - value) < 0.01) return;
                _y = value;
                NotifyOfPropertyChange(() => Y);
                RecalculateAnchors();
                if (_onMoved != null) _onMoved();
            }
        }

        public ObservableCollection<FlowConnectorViewModel> Inputs { get; private set; }
        public ObservableCollection<FlowConnectorViewModel> Outputs { get; private set; }

        public FlowNodeViewModel(System.Action onMoved)
        {
            _onMoved = onMoved;
            Inputs = new ObservableCollection<FlowConnectorViewModel>();
            Outputs = new ObservableCollection<FlowConnectorViewModel>();
        }

        public void RecalculateAnchors()
        {
            for (int i = 0; i < Inputs.Count; i++)
            {
                Inputs[i].Anchor = new Point(X, Y + HeaderHeight + 13 + i * PortRowHeight);
            }
            for (int i = 0; i < Outputs.Count; i++)
            {
                Outputs[i].Anchor = new Point(X + NodeWidth, Y + HeaderHeight + 13 + i * PortRowHeight);
            }
        }
    }

    public class FlowConnectionViewModel : PropertyChangedBase
    {
        public FlowConnectorViewModel Source { get; private set; }
        public FlowConnectorViewModel Target { get; private set; }

        public FlowConnectionViewModel(FlowConnectorViewModel source, FlowConnectorViewModel target)
        {
            Source = source;
            Target = target;
            RefreshCurve();
        }

        private string _pathData;
        public string PathData
        {
            get { return _pathData; }
            private set { _pathData = value; NotifyOfPropertyChange(() => PathData); }
        }

        public void RefreshCurve()
        {
            Point p1 = Source.Anchor;
            Point p2 = Target.Anchor;
            double dx = Math.Max(48, Math.Abs(p2.X - p1.X) * 0.5);

            Point c1 = new Point(p1.X + dx, p1.Y);
            Point c2 = new Point(p2.X - dx, p2.Y);

            // 贝塞尔曲线 + 终点小箭头
            PathData = string.Format(
                CultureInfo.InvariantCulture,
                "M {0:F1},{1:F1} C {2:F1},{3:F1} {4:F1},{5:F1} {6:F1},{7:F1} M {8:F1},{9:F1} L {6:F1},{7:F1} L {8:F1},{10:F1}",
                p1.X, p1.Y,
                c1.X, c1.Y,
                c2.X, c2.Y,
                p2.X, p2.Y,
                p2.X - 8, p2.Y - 4.5, p2.Y + 4.5);
        }
    }

    /// <summary>
    /// User Pages -> Node Flow Editor（原生 WPF 贝塞尔节点流编排画布，100% 兼容 .NET Framework 4.6.2 零外部依赖）：
    /// 支持节点自由拖拽、实时贝塞尔曲线连线、点击输出/输入端口创建连线、右键端口断开、画布缩放与导出拓扑 JSON。
    /// </summary>
    public class NodeFlowEditorPageViewModel : Screen, IScadaCanvasHost
    {
        private readonly IToastService _toastService;
        private FlowConnectorViewModel _pendingSource;
        private int _nodeSeq = 1;

        public ObservableCollection<FlowNodeViewModel> Nodes { get; private set; }
        public ObservableCollection<FlowConnectionViewModel> Connections { get; private set; }

        public bool SnapToGrid { get { return false; } }

        public NodeFlowEditorPageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));
            Nodes = new ObservableCollection<FlowNodeViewModel>();
            Connections = new ObservableCollection<FlowConnectionViewModel>();

            LoadDefaultGraph();
        }

        private double _zoom = 1.0;
        public double Zoom
        {
            get { return _zoom; }
            set { _zoom = value; NotifyOfPropertyChange(() => Zoom); NotifyOfPropertyChange(() => GraphSummary); }
        }

        public string GraphSummary
        {
            get
            {
                string pendingTip = _pendingSource != null
                    ? string.Format("正在从 [{0}.{1}] 连线，请点击目标端口...", _pendingSource.Owner.Title, _pendingSource.Title)
                    : "操作：拖动节点标题栏移动 · 依次点击输出/输入端口连线 · 右键端口断开连线";
                return string.Format("节点：{0}  |  连线：{1}  |  缩放：{2:P0}  |  {3}",
                    Nodes.Count, Connections.Count, Zoom, pendingTip);
            }
        }

        public void OnPaletteItemDropped(object paletteItem, double x, double y) { }
        public void SelectWidget(object widget) { }

        public void ClickConnector(FlowConnectorViewModel connector)
        {
            if (connector == null) return;

            if (_pendingSource == null)
            {
                _pendingSource = connector;
                _pendingSource.IsPendingSource = true;
                NotifyOfPropertyChange(() => GraphSummary);
                return;
            }

            if (ReferenceEquals(_pendingSource, connector))
            {
                _pendingSource.IsPendingSource = false;
                _pendingSource = null;
                NotifyOfPropertyChange(() => GraphSummary);
                return;
            }

            FlowConnectorViewModel first = _pendingSource;
            first.IsPendingSource = false;
            _pendingSource = null;

            TryConnect(first, connector);
            NotifyOfPropertyChange(() => GraphSummary);
        }

        public void DisconnectConnector(FlowConnectorViewModel connector)
        {
            if (connector == null) return;

            List<FlowConnectionViewModel> toRemove = Connections
                .Where(c => ReferenceEquals(c.Source, connector) || ReferenceEquals(c.Target, connector))
                .ToList();

            foreach (FlowConnectionViewModel conn in toRemove)
            {
                Connections.Remove(conn);
                RefreshConnectorState(conn.Source);
                RefreshConnectorState(conn.Target);
            }

            if (toRemove.Count > 0)
            {
                _toastService.Show("已断开端口「" + connector.Title + "」的连线", null, ToastType.Info, ToastStyleVariant.CompactPill, 1800);
            }
            NotifyOfPropertyChange(() => GraphSummary);
        }

        public void TryConnect(FlowConnectorViewModel a, FlowConnectorViewModel b)
        {
            if (a == null || b == null || ReferenceEquals(a, b) || ReferenceEquals(a.Owner, b.Owner))
            {
                return;
            }

            if (a.IsInput == b.IsInput)
            {
                _toastService.Warning("只能从输出端口（右侧绿点）连接到输入端口（左侧青点）。", "连线规则");
                return;
            }

            FlowConnectorViewModel source = a.IsInput ? b : a;
            FlowConnectorViewModel target = a.IsInput ? a : b;

            if (Connections.Any(c => ReferenceEquals(c.Source, source) && ReferenceEquals(c.Target, target)))
            {
                return;
            }

            Connections.Add(new FlowConnectionViewModel(source, target));
            source.IsConnected = true;
            target.IsConnected = true;
            NotifyOfPropertyChange(() => GraphSummary);
        }

        private void RefreshAllCurves()
        {
            foreach (FlowConnectionViewModel conn in Connections)
            {
                conn.RefreshCurve();
            }
        }

        private void RefreshConnectorState(FlowConnectorViewModel connector)
        {
            if (connector == null) return;
            connector.IsConnected = Connections.Any(c => ReferenceEquals(c.Source, connector) || ReferenceEquals(c.Target, connector));
        }

        public void AddSourceNode()
        {
            int seq = _nodeSeq++;
            Nodes.Add(CreateNode("SRC-" + seq, "PLC 采集源 #" + seq, "Source", "#1bcfb4",
                50 + (seq % 4) * 28, 70 + (seq % 4) * 28,
                new string[0], new[] { "遥测数据", "心跳信号" }));
            NotifyOfPropertyChange(() => GraphSummary);
        }

        public void AddLogicNode()
        {
            int seq = _nodeSeq++;
            Nodes.Add(CreateNode("LOGIC-" + seq, "规则引擎节点 #" + seq, "Logic", "#b66dff",
                330 + (seq % 4) * 28, 90 + (seq % 4) * 28,
                new[] { "数据输入", "阈值参数" }, new[] { "触发告警", "正常放行" }));
            NotifyOfPropertyChange(() => GraphSummary);
        }

        public void AddActionNode()
        {
            int seq = _nodeSeq++;
            Nodes.Add(CreateNode("ACT-" + seq, "执行 / 推送节点 #" + seq, "Action", "#f59e0b",
                620 + (seq % 4) * 28, 80 + (seq % 4) * 28,
                new[] { "触发信号", "负载报文" }, new string[0]));
            NotifyOfPropertyChange(() => GraphSummary);
        }

        public void ClearConnections()
        {
            Connections.Clear();
            foreach (FlowNodeViewModel n in Nodes)
            {
                foreach (FlowConnectorViewModel c in n.Inputs) c.IsConnected = false;
                foreach (FlowConnectorViewModel c in n.Outputs) c.IsConnected = false;
            }
            NotifyOfPropertyChange(() => GraphSummary);
            _toastService.Show("已清空所有节点连线", null, ToastType.Info, ToastStyleVariant.CompactPill, 1800);
        }

        public void ResetGraph()
        {
            Zoom = 1.0;
            LoadDefaultGraph();
            _toastService.Show("已恢复默认工业流程拓扑", null, ToastType.Info, ToastStyleVariant.CompactPill, 2000);
        }

        public void ExportTopologyJson()
        {
            var payload = new
            {
                Nodes = Nodes.Select(n => new
                {
                    n.Id,
                    n.Title,
                    n.Category,
                    X = Math.Round(n.X),
                    Y = Math.Round(n.Y)
                }).ToList(),
                Connections = Connections.Select(c => new
                {
                    FromNode = c.Source.Owner.Title,
                    FromPort = c.Source.Title,
                    ToNode = c.Target.Owner.Title,
                    ToPort = c.Target.Title
                }).ToList()
            };

            string json = JsonConvert.SerializeObject(payload, Formatting.Indented);
            try
            {
                Clipboard.SetText(json);
                _toastService.Success(string.Format("已复制拓扑 JSON（{0} 节点，{1} 连线）到剪贴板。", Nodes.Count, Connections.Count), "导出拓扑");
            }
            catch
            {
                _toastService.Warning("剪贴板繁忙，请重试。", "复制失败");
            }
        }

        private void LoadDefaultGraph()
        {
            Nodes.Clear();
            Connections.Clear();
            _pendingSource = null;
            _nodeSeq = 1;

            FlowNodeViewModel plc = CreateNode("N-1", "西门子 PLC 温度采集", "Source", "#1bcfb4",
                50, 120, new string[0], new[] { "温度值 (℃)", "设备心跳" });

            FlowNodeViewModel rule = CreateNode("N-2", "越限规则判断 (>80℃)", "Logic", "#b66dff",
                340, 100, new[] { "采集输入", "心跳监测" }, new[] { "告警触发", "归档数据" });

            FlowNodeViewModel alarm = CreateNode("N-3", "声光急停 & 告警推送", "Action", "#fe7c96",
                650, 50, new[] { "告警信号" }, new string[0]);

            FlowNodeViewModel mqtt = CreateNode("N-4", "MQTT 时序库归档", "Action", "#38bdf8",
                650, 210, new[] { "数据报文" }, new string[0]);

            Nodes.Add(plc);
            Nodes.Add(rule);
            Nodes.Add(alarm);
            Nodes.Add(mqtt);
            _nodeSeq = 5;

            TryConnect(plc.Outputs[0], rule.Inputs[0]);
            TryConnect(plc.Outputs[1], rule.Inputs[1]);
            TryConnect(rule.Outputs[0], alarm.Inputs[0]);
            TryConnect(rule.Outputs[1], mqtt.Inputs[0]);

            NotifyOfPropertyChange(() => GraphSummary);
        }

        private FlowNodeViewModel CreateNode(
            string id,
            string title,
            string category,
            string colorHex,
            double x,
            double y,
            string[] inputs,
            string[] outputs)
        {
            FlowNodeViewModel node = new FlowNodeViewModel(RefreshAllCurves)
            {
                Id = id,
                Title = title,
                Category = category,
                HeaderColorHex = colorHex
            };

            for (int i = 0; i < inputs.Length; i++)
            {
                node.Inputs.Add(new FlowConnectorViewModel { Id = id + "_in_" + i, Title = inputs[i], IsInput = true, PortIndex = i, Owner = node });
            }
            for (int i = 0; i < outputs.Length; i++)
            {
                node.Outputs.Add(new FlowConnectorViewModel { Id = id + "_out_" + i, Title = outputs[i], IsInput = false, PortIndex = i, Owner = node });
            }

            node.X = x;
            node.Y = y;
            node.RecalculateAnchors();
            return node;
        }
    }
}
