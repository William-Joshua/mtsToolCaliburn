using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Commons.DataTable;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// 鱼骨头表格（Fishbone / TreeGrid）演示页：直接绑定层级数据即可自动渲染分叉连线与多级展开/折叠。
    /// </summary>
    public class FishboneTablePageViewModel : Screen
    {
        private readonly IDialogService _dialogService;
        private int _dynamicIndex = 1;

        public FishboneTableController Fishbone { get; }

        private string _statusMessage = "直接绑定树形 FishboneNode 集合，自动渲染鱼骨分叉连线并支持动态增删子节点。";
        public string StatusMessage
        {
            get { return _statusMessage; }
            set
            {
                _statusMessage = value;
                NotifyOfPropertyChange(() => StatusMessage);
            }
        }

        public FishboneTablePageViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

            ObservableCollection<FishboneNode> roots = BuildSampleFishboneData();
            Fishbone = new FishboneTableController(roots);
        }

        public void ExpandAll()
        {
            Fishbone.ExpandAll();
            StatusMessage = string.Format("已展开全部节点（当前显示 {0} 行）。", Fishbone.VisibleRows.Count);
        }

        public void CollapseAll()
        {
            Fishbone.CollapseAll();
            StatusMessage = string.Format("已折叠全部子节点（当前显示 {0} 行）。", Fishbone.VisibleRows.Count);
        }

        public void AddSampleBranch()
        {
            if (Fishbone.Roots.Count == 0)
            {
                return;
            }

            FishboneNode target = Fishbone.Roots[0];
            FishboneNode newBranch = new FishboneNode(
                string.Format("NEW-{0:D2}", _dynamicIndex),
                string.Format("新增分析分支 #{0}", _dynamicIndex),
                "Dynamic",
                "System",
                50,
                "In Progress",
                "运行时动态插入，鱼骨连线自动刷新");

            newBranch.AddChild(new FishboneNode(
                string.Format("NEW-{0:D2}-1", _dynamicIndex),
                "子原因验证项",
                "Sub",
                "QA",
                30,
                "Pending",
                "二级自动分叉"));

            target.IsExpanded = true;
            target.AddChild(newBranch);
            _dynamicIndex++;

            StatusMessage = string.Format("已在根节点【{0}】下新增分叉节点，当前共 {1} 行。", target.Title, Fishbone.VisibleRows.Count);
        }

        public async Task ViewNode(FishboneFlatRow row)
        {
            if (row == null || row.Node == null)
            {
                return;
            }

            FishboneNode n = row.Node;
            string detail = string.Format(
                "编号：{0}\n名称：{1}\n层级：第 {2} 级\n分类：{3}\n负责人：{4}\n进度：{5:F0}%\n状态：{6}\n说明：{7}",
                n.Code, n.Title, row.Level + 1, n.Category, n.Owner, n.Progress, n.Status, n.Remark);

            await _dialogService.ShowMessageAsync("鱼骨节点详情", detail, "关闭");
        }

        private static ObservableCollection<FishboneNode> BuildSampleFishboneData()
        {
            // 示例 1：产线良率波动 5M1E 鱼骨根因分析
            FishboneNode root1 = new FishboneNode("ROOT-01", "产线良率波动分析 (鱼骨主干)", "问题主干", "张工", 72, "In Progress", "核心根因拆解");

            FishboneNode machine = root1.AddChild(new FishboneNode("M-01", "设备 (Machine)", "一级骨", "李工", 80, "On Track", "关键设备检查"));
            FishboneNode spindle = machine.AddChild(new FishboneNode("M-01-1", "主轴温升异常", "二级骨", "王工", 90, "Resolved", "已加装温度巡检"));
            spindle.AddChild(new FishboneNode("M-01-1a", "冷却水泵流量偏低", "叶节点", "赵工", 100, "Resolved", "已更换叶轮"));
            spindle.AddChild(new FishboneNode("M-01-1b", "传感器零点漂移", "叶节点", "陈工", 80, "In Progress", "待复校"));
            machine.AddChild(new FishboneNode("M-01-2", "夹具定位磨损", "二级骨", "李工", 60, "Pending", "计划周末更换"));

            FishboneNode material = root1.AddChild(new FishboneNode("MAT-01", "物料 (Material)", "一级骨", "周工", 65, "In Progress", "批次来料复核"));
            material.AddChild(new FishboneNode("MAT-01-1", "批次硬度离散大", "二级骨", "周工", 70, "In Progress", "供应商整改中"));
            material.AddChild(new FishboneNode("MAT-01-2", "包装防潮不足", "二级骨", "吴工", 60, "Pending", "已增加干燥剂"));

            FishboneNode method = root1.AddChild(new FishboneNode("MET-01", "工艺 (Method)", "一级骨", "郑工", 75, "On Track", "SOP 参数固化"));
            method.AddChild(new FishboneNode("MET-01-1", "进给速度参数偏差", "二级骨", "郑工", 100, "Resolved", "已下发标准配方"));

            // 示例 2：软件系统上线 WBS 分解
            FishboneNode root2 = new FishboneNode("ROOT-02", "上位机系统 V2.0 上线分解", "项目主干", "刘经理", 58, "In Progress", "版本里程碑");
            FishboneNode api = root2.AddChild(new FishboneNode("SYS-01", "WebAPI 与 MQ 联调", "一级骨", "孙工", 70, "In Progress", "RestApiClient 接入"));
            api.AddChild(new FishboneNode("SYS-01-1", "鉴权 Token 刷新机制", "二级骨", "孙工", 85, "On Track", "已完成联调"));
            api.AddChild(new FishboneNode("SYS-01-2", "MQTT 断线重连", "二级骨", "钱工", 55, "Pending", "压力测试中"));
            root2.AddChild(new FishboneNode("SYS-02", "现场权限与菜单验收", "一级骨", "刘经理", 45, "Pending", "Admin/Operator/Viewer"));

            return new ObservableCollection<FishboneNode> { root1, root2 };
        }
    }
}
