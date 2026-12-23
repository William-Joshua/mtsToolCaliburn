using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class FlowConnectorViewModel : PropertyChangedBase
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public bool IsInput { get; set; }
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
    }

    public class FlowNodeViewModel : PropertyChangedBase
    {
        public string Id { get; set; }
        public string Category { get; set; }
        public string HeaderColorHex { get; set; }

        private string _title;
        public string Title
        {
            get { return _title; }
            set { _title = value; NotifyOfPropertyChange(() => Title); }
        }

        private Point _location;
        public Point Location
        {
            get { return _location; }
            set { _location = value; NotifyOfPropertyChange(() => Location); }
        }

        public ObservableCollection<FlowConnectorViewModel> Inputs { get; private set; }
        public ObservableCollection<FlowConnectorViewModel> Outputs { get; private set; }

        public FlowNodeViewModel()
        {
            Inputs = new ObservableCollection<FlowConnectorViewModel>();
            Outputs = new ObservableCollection<FlowConnectorViewModel>();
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
        }
    }

    public class PendingFlowConnectionViewModel
    {
        private readonly NodeFlowEditorPageViewModel _editor;
        private FlowConnectorViewModel _source;

        public ICommand StartCommand { get; private set; }
        public ICommand FinishCommand { get; private set; }

        public PendingFlowConnectionViewModel(NodeFlowEditorPageViewModel editor)
        {
            _editor = editor;
            StartCommand = new RelayParamCommand(param => _source = param as FlowConnectorViewModel);
            FinishCommand = new RelayParamCommand(param =>
            {
                FlowConnectorViewModel target = param as FlowConnectorViewModel;
                if (_source != null && target != null)
                {
                    _editor.TryConnect(_source, target);
                }
                _source = null;
            });
        }
    }

    internal sealed class RelayParamCommand : ICommand
    {
        private readonly Action<object> _execute;
        public RelayParamCommand(Action<object> execute) { _execute = execute; }
        public event EventHandler CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object parameter) { return true; }
        public void Execute(object parameter) { if (_execute != null) _execute(parameter); }
    }

    /// <summary>
    /// User Pages -> Node Flow Editor（基于 Nodify 6.5.0 MIT 开源节点流画布）：
    /// 演示无限画布缩放平移、节点拖拽、端口拖拽连线、Alt+点击断开与拓扑 JSON 导出。
    /// </summary>
    public class NodeFlowEditorPageViewModel : Screen
    {
        private readonly IToastService _toastService;
        private int _nodeSeq = 1;

        public ObservableCollection<FlowNodeViewModel> Nodes { get; private set; }
        public ObservableCollection<FlowConnectionViewModel> Connections { get; private set; }
        public PendingFlowConnectionViewModel PendingConnection { get; private set; }
        public ICommand DisconnectConnectorCommand { get; private set; }

        public NodeFlowEditorPageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));

            Nodes = new ObservableCollection<FlowNodeViewModel>();
            Connections = new ObservableCollection<FlowConnectionViewModel>();
            PendingConnection = new PendingFlowConnectionViewModel(this);
            DisconnectConnectorCommand = new RelayParamCommand(param => DisconnectConnector(param as FlowConnectorViewModel));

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
                return string.Format("节点数：{0}  |  连线数：{1}  |  缩放：{2:P0}  |  操作：左键拖节点/端口连线 · 右键拖画布 · 滚轮缩放 · Alt+点端口断开",
                    Nodes.Count, Connections.Count, Zoom);
            }
        }

        public void TryConnect(FlowConnectorViewModel a, FlowConnectorViewModel b)
        {
            if (a == null || b == null || ReferenceEquals(a, b) || ReferenceEquals(a.Owner, b.Owner))
            {
                return;
            }

            if (a.IsInput == b.IsInput)
            {
                _toastService.Warning("只能从输出端口（右侧）连接到输入端口（左侧）。", "连线规则");
                return;
            }

            FlowConnectorViewModel source = a.IsInput ? b : a;
            FlowConnectorViewModel target = a.IsInput ? a : b;

            bool exists = Connections.Any(c => ReferenceEquals(c.Source, source) && ReferenceEquals(c.Target, target));
            if (exists)
            {
                return;
            }

            Connections.Add(new FlowConnectionViewModel(source, target));
            source.IsConnected = true;
            target.IsConnected = true;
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

            NotifyOfPropertyChange(() => GraphSummary);
        }

        private void RefreshConnectorState(FlowConnectorViewModel connector)
        {
            if (connector == null) return;
            connector.IsConnected = Connections.Any(c => ReferenceEquals(c.Source, connector) || ReferenceEquals(c.Target, connector));
        }

        public void AddSourceNode()
        {
            int seq = _nodeSeq++;
            FlowNodeViewModel node = CreateNode("SRC-" + seq, "PLC 采集源 #" + seq, "Source", "#1bcfb4",
                new Point(60 + (seq % 4) * 30, 80 + (seq % 4) * 30),
                new string[0],
                new[] { "遥测数据", "心跳信号" });
            Nodes.Add(node);
            NotifyOfPropertyChange(() => GraphSummary);
        }

        public void AddLogicNode()
        {
            int seq = _nodeSeq++;
            FlowNodeViewModel node = CreateNode("LOGIC-" + seq, "规则引擎节点 #" + seq, "Logic", "#b66dff",
                new Point(320 + (seq % 4) * 30, 120 + (seq % 4) * 30),
                new[] { "数据输入", "阈值参数" },
                new[] { "触发告警", "正常放行" });
            Nodes.Add(node);
            NotifyOfPropertyChange(() => GraphSummary);
        }

        public void AddActionNode()
        {
            int seq = _nodeSeq++;
            FlowNodeViewModel node = CreateNode("ACT-" + seq, "执行 / 推送节点 #" + seq, "Action", "#f59e0b",
                new Point(600 + (seq % 4) * 30, 100 + (seq % 4) * 30),
                new[] { "触发信号", "负载报文" },
                new string[0]);
            Nodes.Add(node);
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
                    X = Math.Round(n.Location.X),
                    Y = Math.Round(n.Location.Y)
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
            _nodeSeq = 1;

            FlowNodeViewModel plc = CreateNode("N-1", "西门子 PLC 温度采集", "Source", "#1bcfb4",
                new Point(60, 100),
                new string[0],
                new[] { "温度值 (℃)", "设备心跳" });

            FlowNodeViewModel rule = CreateNode("N-2", "越限规则判断 (>80℃)", "Logic", "#b66dff",
                new Point(340, 80),
                new[] { "采集输入", "心跳监测" },
                new[] { "告警触发", "归档数据" });

            FlowNodeViewModel alarm = CreateNode("N-3", "声光急停 & 告警推送", "Action", "#fe7c96",
                new Point(640, 40),
                new[] { "告警信号" },
                new string[0]);

            FlowNodeViewModel mqtt = CreateNode("N-4", "MQTT 时序库归档", "Action", "#38bdf8",
                new Point(640, 190),
                new[] { "数据报文" },
                new string[0]);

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

        private static FlowNodeViewModel CreateNode(
            string id,
            string title,
            string category,
            string colorHex,
            Point location,
            string[] inputs,
            string[] outputs)
        {
            FlowNodeViewModel node = new FlowNodeViewModel
            {
                Id = id,
                Title = title,
                Category = category,
                HeaderColorHex = colorHex,
                Location = location
            };

            foreach (string name in inputs)
            {
                node.Inputs.Add(new FlowConnectorViewModel { Id = id + "_in_" + name, Title = name, IsInput = true, Owner = node });
            }
            foreach (string name in outputs)
            {
                node.Outputs.Add(new FlowConnectorViewModel { Id = id + "_out_" + name, Title = name, IsInput = false, Owner = node });
            }

            return node;
        }
    }
}
