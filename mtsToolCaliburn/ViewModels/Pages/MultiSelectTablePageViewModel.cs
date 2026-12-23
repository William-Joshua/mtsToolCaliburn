using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Commons.DataTable;
using mtsToolCaliburn.ViewModels.Components;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class WorkOrderRecord
    {
        public int Id { get; set; }
        public string OrderNo { get; set; }
        public string Equipment { get; set; }
        public string Workshop { get; set; }
        public string Operator { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public string CreatedDate { get; set; }
    }

    /// <summary>
    /// Tables -> MultiSelect Table 跨页多选表格演示页：
    /// 演示基于 CrossPageSelectionTracker 的跨页勾选记忆、三态表头全选、搜索过滤保留选中、单标签移除与完整行数据提取。
    /// </summary>
    public class MultiSelectTablePageViewModel : Screen
    {
        private readonly IToastService _toastService;
        private readonly List<WorkOrderRecord> _allRecords;
        private List<WorkOrderRecord> _filteredRecords;

        public CrossPageSelectionTracker<WorkOrderRecord, int> Selection { get; private set; }
        public TableFilterBarViewModel FilterBar { get; private set; }
        public PaginationBarViewModel Pagination { get; private set; }
        public BindableCollection<SelectableRow<WorkOrderRecord>> PageRows { get; private set; }

        public MultiSelectTablePageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));
            _allRecords = BuildDemoRecords();
            _filteredRecords = _allRecords.ToList();

            Selection = new CrossPageSelectionTracker<WorkOrderRecord, int>(r => r.Id);
            Selection.PropertyChanged += (s, e) =>
            {
                NotifyOfPropertyChange(() => IsCurrentPageAllSelected);
                NotifyOfPropertyChange(() => SelectionStatusText);
                NotifyOfPropertyChange(() => HasSelectedItems);
            };

            FilterBar = new TableFilterBarViewModel();
            FilterBar.PageSizeOptions.Clear();
            FilterBar.PageSizeOptions.Add(new PageSizeOption("5", 5));
            FilterBar.PageSizeOptions.Add(new PageSizeOption("8", 8));
            FilterBar.PageSizeOptions.Add(new PageSizeOption("10", 10));
            FilterBar.PageSizeOptions.Add(new PageSizeOption("20", 20));
            FilterBar.SelectedPageSizeOption = FilterBar.PageSizeOptions[1]; // 默认每页 8 条，共 5 页方便测试跨页多选
            FilterBar.FilterChanged += OnFilterChanged;

            Pagination = new PaginationBarViewModel();
            Pagination.PageChanged += OnPageChanged;

            PageRows = new BindableCollection<SelectableRow<WorkOrderRecord>>();

            // 预勾选第 1 页与第 2 页各 1 条，打开即可直观体验跨页多选效果
            Selection.SelectAllAcrossPages(new[] { _allRecords[0], _allRecords[1], _allRecords[9] });
            LoadCurrentPage(1);
        }

        /// <summary>
        /// 绑定到 DataGrid 表头三态 CheckBox：点击时在“全选当前页”和“取消当前页”间切换，不影响其他页选中状态。
        /// </summary>
        public bool? IsCurrentPageAllSelected
        {
            get { return Selection.IsCurrentPageAllSelected; }
            set
            {
                bool selectAll = value == true;
                Selection.SetCurrentPageSelection(selectAll);
                NotifyOfPropertyChange(() => IsCurrentPageAllSelected);
            }
        }

        public bool HasSelectedItems
        {
            get { return Selection.TotalSelectedCount > 0; }
        }

        public string SelectionStatusText
        {
            get
            {
                return string.Format(
                    "总记录 {0} 条（筛选后 {1} 条）  |  已跨页选中 {2} 条（当前页 {3} 条 / 其他页 {4} 条）",
                    _allRecords.Count,
                    _filteredRecords.Count,
                    Selection.TotalSelectedCount,
                    Selection.CurrentPageSelectedCount,
                    Selection.OtherPagesSelectedCount);
            }
        }

        private string _extractedOutput = "点击上方「获取选中行数据」按钮，即可在此提取并展示所有分页中被选中的完整数据行（含合计金额与 JSON 数据）。";
        public string ExtractedOutput
        {
            get { return _extractedOutput; }
            set { _extractedOutput = value; NotifyOfPropertyChange(() => ExtractedOutput); }
        }

        private void OnFilterChanged(object sender, EventArgs e)
        {
            string keyword = FilterBar.SearchText != null ? FilterBar.SearchText.Trim() : string.Empty;
            if (string.IsNullOrEmpty(keyword))
            {
                _filteredRecords = _allRecords.ToList();
            }
            else
            {
                _filteredRecords = _allRecords.Where(r =>
                    (r.OrderNo != null && r.OrderNo.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (r.Equipment != null && r.Equipment.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (r.Workshop != null && r.Workshop.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (r.Operator != null && r.Operator.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (r.Status != null && r.Status.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            }

            LoadCurrentPage(1);
        }

        private void OnPageChanged(object sender, EventArgs e)
        {
            LoadCurrentPage(Pagination.CurrentPage);
        }

        private void LoadCurrentPage(int targetPage)
        {
            int pageSize = FilterBar.SelectedPageSizeValue;
            Pagination.Update(_filteredRecords.Count, pageSize, targetPage);

            int skip = (Pagination.CurrentPage - 1) * pageSize;
            List<WorkOrderRecord> slice = _filteredRecords.Skip(skip).Take(pageSize).ToList();

            List<SelectableRow<WorkOrderRecord>> wrapped = Selection.WrapAndSyncPage(slice);

            PageRows.IsNotifying = false;
            PageRows.Clear();
            PageRows.AddRange(wrapped);
            PageRows.IsNotifying = true;
            PageRows.Refresh();

            NotifyOfPropertyChange(() => SelectionStatusText);
            NotifyOfPropertyChange(() => IsCurrentPageAllSelected);
        }

        /// <summary>
        /// 获取全部跨页选中行数据并输出结构化摘要与 JSON。
        /// </summary>
        public void ExtractSelectedRows()
        {
            List<WorkOrderRecord> selected = Selection.GetSelectedSnapshot();
            if (selected.Count == 0)
            {
                ExtractedOutput = "当前未选中任何数据行，请先在不同分页中勾选若干行。";
                _toastService.Warning("请先至少勾选 1 条数据行。", "未选择数据");
                return;
            }

            decimal totalAmount = selected.Sum(x => x.Amount);
            var payload = new
            {
                SelectedCount = selected.Count,
                TotalAmount = totalAmount,
                OrderNos = selected.Select(x => x.OrderNo).ToList(),
                Rows = selected.Select(x => new
                {
                    x.Id,
                    x.OrderNo,
                    x.Equipment,
                    x.Workshop,
                    x.Operator,
                    x.Amount,
                    x.Status
                }).ToList()
            };

            ExtractedOutput = JsonConvert.SerializeObject(payload, Formatting.Indented);
            _toastService.Success(
                string.Format("已提取跨页选中的 {0} 条行数据，合计金额 ¥{1:N2}。", selected.Count, totalAmount),
                "提取成功");
        }

        public void SelectAllPages()
        {
            Selection.SelectAllAcrossPages(_filteredRecords);
            _toastService.Info(string.Format("已跨页全选当前筛选结果共 {0} 条记录。", _filteredRecords.Count), "跨页全选");
        }

        public void ClearAllSelection()
        {
            Selection.ClearAll();
            ExtractedOutput = "已清空全部跨页选中记录。";
            _toastService.Show("已清空全部选中项", null, ToastType.Info, ToastStyleVariant.CompactPill, 2000);
        }

        public void RemoveSelectedChip(WorkOrderRecord item)
        {
            if (item == null)
            {
                return;
            }
            Selection.RemoveItem(item);
        }

        private static List<WorkOrderRecord> BuildDemoRecords()
        {
            string[] equipments =
            {
                "六轴焊接机械臂", "激光视觉检测仪", "恒温涂装烘箱", "AGV 自动搬运车",
                "空压机主站", "西门子主控 PLC", "边缘 MQTT 采集网关", "冰蓄冷空调机组"
            };
            string[] workshops = { "1号精密装配车间", "2号绿色能源中心", "A1 焊装车间", "B2 涂装车间", "C1 智慧物流区" };
            string[] operators = { "张伟", "李娜", "王强", "赵敏", "陈杰", "周婷" };
            string[] statuses = { "待派单", "执行中", "已完成", "需复核" };
            string[] statusColors = { "#38bdf8", "#f59e0b", "#1bcfb4", "#fe7c96" };

            List<WorkOrderRecord> list = new List<WorkOrderRecord>();
            DateTime baseDate = new DateTime(2026, 12, 1);

            for (int i = 1; i <= 38; i++)
            {
                int statusIdx = (i - 1) % statuses.Length;
                list.Add(new WorkOrderRecord
                {
                    Id = 1000 + i,
                    OrderNo = "WO-2026-" + i.ToString("D3"),
                    Equipment = equipments[(i - 1) % equipments.Length] + " #" + ((i % 6) + 1),
                    Workshop = workshops[(i - 1) % workshops.Length],
                    Operator = operators[(i - 1) % operators.Length],
                    Amount = 1200 + (i * 375.5m) % 9800,
                    Status = statuses[statusIdx],
                    StatusColor = statusColors[statusIdx],
                    CreatedDate = baseDate.AddDays(i % 22).ToString("yyyy-MM-dd")
                });
            }

            return list;
        }
    }
}
