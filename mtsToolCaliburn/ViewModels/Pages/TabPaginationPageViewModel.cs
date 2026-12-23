using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.ViewModels.Components;
using System;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class DynamicTabItem : PropertyChangedBase
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Badge { get; set; }
        public string Description { get; set; }

        private string _note;
        public string Note
        {
            get { return _note; }
            set { _note = value; NotifyOfPropertyChange(() => Note); }
        }
    }

    /// <summary>
    /// Forms -> Tab Pagination 标签页分页表单演示：
    /// 包含：1) 底部下划线表单分页 Tab（支持上/下页翻页）；2) 动态可增删工作台 Tab；3) 左侧竖向设置 Tab；4) 页码分页与快速跳转。
    /// </summary>
    public class TabPaginationPageViewModel : Screen
    {
        private readonly IToastService _toastService;
        private int _nextTabSeq = 4;

        public TabPaginationPageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));

            // 初始化动态标签页
            DynamicTabs = new BindableCollection<DynamicTabItem>
            {
                new DynamicTabItem
                {
                    Id = 1,
                    Title = "设备巡检 #1",
                    Badge = "在线",
                    Description = "实时查看 1 号装配线 PLC 与传感器心跳状态。",
                    Note = "当前 12/12 节点正常，平均延迟 18ms。"
                },
                new DynamicTabItem
                {
                    Id = 2,
                    Title = "配方参数 #2",
                    Badge = "编辑中",
                    Description = "编辑工艺温度曲线、压力阈值与步进时长。",
                    Note = "预设温度 185℃，保温时间 45s。"
                },
                new DynamicTabItem
                {
                    Id = 3,
                    Title = "告警日志 #3",
                    Badge = "2 条",
                    Description = "查看最近 24 小时设备预警与异常恢复记录。",
                    Note = "08:15 2号冷却塔温度短暂越限，已自动回落。"
                }
            };
            SelectedDynamicTab = DynamicTabs[0];

            // 初始化页码分页演示（128 条记录，每页 10 条共 13 页）
            DemoPagination = new PaginationBarViewModel();
            DemoPagination.Update(128, 10, 1);
            DemoPagination.PageChanged += (s, e) =>
            {
                DemoPagination.Update(128, 10, DemoPagination.CurrentPage);
                NotifyOfPropertyChange(() => DemoPaginationSummary);
            };
        }

        #region 1. 底部下划线 Tab 分页表单
        private int _activeFormTabIndex = 0;
        public int ActiveFormTabIndex
        {
            get { return _activeFormTabIndex; }
            set
            {
                if (_activeFormTabIndex == value)
                {
                    return;
                }
                _activeFormTabIndex = value;
                NotifyOfPropertyChange(() => ActiveFormTabIndex);
                NotifyOfPropertyChange(() => CanPreviousFormTab);
                NotifyOfPropertyChange(() => CanNextFormTab);
                NotifyOfPropertyChange(() => FormTabProgressText);
            }
        }

        public bool CanPreviousFormTab { get { return ActiveFormTabIndex > 0; } }
        public bool CanNextFormTab { get { return ActiveFormTabIndex < 3; } }

        public string FormTabProgressText
        {
            get { return string.Format("当前第 {0} / 4 页", ActiveFormTabIndex + 1); }
        }

        public void PreviousFormTab()
        {
            if (ActiveFormTabIndex > 0)
            {
                ActiveFormTabIndex--;
            }
        }

        public void NextFormTab()
        {
            if (ActiveFormTabIndex < 3)
            {
                ActiveFormTabIndex++;
            }
        }

        // 表单字段
        private string _projectName = "华东基地智能采集一期";
        public string ProjectName
        {
            get { return _projectName; }
            set { _projectName = value; NotifyOfPropertyChange(() => ProjectName); NotifyOfPropertyChange(() => FormSummaryText); }
        }

        private string _ownerName = "张工";
        public string OwnerName
        {
            get { return _ownerName; }
            set { _ownerName = value; NotifyOfPropertyChange(() => OwnerName); NotifyOfPropertyChange(() => FormSummaryText); }
        }

        private string _apiEndpoint = "https://api.mts-internal.local/v2/telemetry";
        public string ApiEndpoint
        {
            get { return _apiEndpoint; }
            set { _apiEndpoint = value; NotifyOfPropertyChange(() => ApiEndpoint); NotifyOfPropertyChange(() => FormSummaryText); }
        }

        private string _timeoutMs = "5000";
        public string TimeoutMs
        {
            get { return _timeoutMs; }
            set { _timeoutMs = value; NotifyOfPropertyChange(() => TimeoutMs); NotifyOfPropertyChange(() => FormSummaryText); }
        }

        private bool _enableAutoRetry = true;
        public bool EnableAutoRetry
        {
            get { return _enableAutoRetry; }
            set { _enableAutoRetry = value; NotifyOfPropertyChange(() => EnableAutoRetry); NotifyOfPropertyChange(() => FormSummaryText); }
        }

        private string _tempLimit = "85";
        public string TempLimit
        {
            get { return _tempLimit; }
            set { _tempLimit = value; NotifyOfPropertyChange(() => TempLimit); NotifyOfPropertyChange(() => FormSummaryText); }
        }

        private bool _enableEmailNotify = true;
        public bool EnableEmailNotify
        {
            get { return _enableEmailNotify; }
            set { _enableEmailNotify = value; NotifyOfPropertyChange(() => EnableEmailNotify); NotifyOfPropertyChange(() => FormSummaryText); }
        }

        public string FormSummaryText
        {
            get
            {
                return string.Format(
                    "项目：{0}（负责人：{1}）\r\n接口：{2}（超时 {3}ms，自动重试：{4}）\r\n告警：温度阈值 {5}℃，邮件推送：{6}",
                    ProjectName,
                    OwnerName,
                    ApiEndpoint,
                    TimeoutMs,
                    EnableAutoRetry ? "开启" : "关闭",
                    TempLimit,
                    EnableEmailNotify ? "开启" : "关闭");
            }
        }

        public void SubmitTabbedForm()
        {
            _toastService.Success("分页表单「" + ProjectName + "」已提交并生效！", "提交成功");
        }
        #endregion

        #region 2. 动态可增删工作台 Tab
        public BindableCollection<DynamicTabItem> DynamicTabs { get; private set; }

        private DynamicTabItem _selectedDynamicTab;
        public DynamicTabItem SelectedDynamicTab
        {
            get { return _selectedDynamicTab; }
            set { _selectedDynamicTab = value; NotifyOfPropertyChange(() => SelectedDynamicTab); }
        }

        public void AddDynamicTab()
        {
            int seq = _nextTabSeq++;
            DynamicTabItem tab = new DynamicTabItem
            {
                Id = seq,
                Title = "新建标签 #" + seq,
                Badge = "草稿",
                Description = "动态创建的工作台标签页，可独立编辑内容或点击 × 关闭。",
                Note = "创建时间：" + DateTime.Now.ToString("HH:mm:ss")
            };
            DynamicTabs.Add(tab);
            SelectedDynamicTab = tab;
        }

        public void CloseDynamicTab(DynamicTabItem tab)
        {
            if (tab == null)
            {
                return;
            }
            if (DynamicTabs.Count <= 1)
            {
                _toastService.Warning("至少需要保留 1 个标签页。", "无法关闭");
                return;
            }

            int idx = DynamicTabs.IndexOf(tab);
            DynamicTabs.Remove(tab);
            if (SelectedDynamicTab == tab || SelectedDynamicTab == null)
            {
                SelectedDynamicTab = DynamicTabs[Math.Max(0, idx - 1)];
            }
        }
        #endregion

        #region 3. 页码分页与快速跳转
        public PaginationBarViewModel DemoPagination { get; private set; }

        private string _jumpPageInput = "5";
        public string JumpPageInput
        {
            get { return _jumpPageInput; }
            set { _jumpPageInput = value; NotifyOfPropertyChange(() => JumpPageInput); }
        }

        public string DemoPaginationSummary
        {
            get
            {
                return string.Format("当前位于第 {0} / {1} 页（显示第 {2} ~ {3} 条，共 {4} 条）",
                    DemoPagination.CurrentPage,
                    DemoPagination.TotalPages,
                    DemoPagination.StartEntry,
                    DemoPagination.EndEntry,
                    DemoPagination.TotalCount);
            }
        }

        public void JumpToPage()
        {
            int target;
            if (!int.TryParse(_jumpPageInput, out target) || target < 1 || target > DemoPagination.TotalPages)
            {
                _toastService.Warning(string.Format("请输入 1 ~ {0} 之间的有效页码。", DemoPagination.TotalPages), "页码无效");
                return;
            }

            DemoPagination.Update(128, 10, target);
            NotifyOfPropertyChange(() => DemoPaginationSummary);
            _toastService.Show("已跳转至第 " + target + " 页", null, ToastType.Success, ToastStyleVariant.CompactPill, 1800);
        }
        #endregion
    }
}
