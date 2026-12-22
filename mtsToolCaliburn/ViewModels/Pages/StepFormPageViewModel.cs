using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public enum StepItemState
    {
        Completed, // 已经经过 -> 灰色
        Current,   // 当前步骤 -> 黄色高亮
        Pending    // 尚未执行 -> 绿色
    }

    public class FormStepItem : PropertyChangedBase
    {
        public int Number { get; }
        public string Title { get; }
        public string Subtitle { get; }

        private StepItemState _state;
        public StepItemState State
        {
            get { return _state; }
            set
            {
                if (_state == value)
                {
                    return;
                }

                _state = value;
                NotifyOfPropertyChange(() => State);
            }
        }

        public bool IsLast { get; set; }

        public FormStepItem(int number, string title, string subtitle, bool isLast = false)
        {
            Number = number;
            Title = title;
            Subtitle = subtitle;
            IsLast = isLast;
        }
    }

    /// <summary>
    /// 分步表单（StepForm）演示页：包含步骤进度条（已过灰色、当前黄色、未执行绿色）与多步表单联动提交。
    /// </summary>
    public class StepFormPageViewModel : Screen
    {
        private readonly IDialogService _dialogService;

        public ObservableCollection<FormStepItem> Steps { get; } = new ObservableCollection<FormStepItem>();

        public ObservableCollection<string> Departments { get; } = new ObservableCollection<string>
        {
            "研发部", "自动化工程部", "测试部", "运维部", "产品部"
        };

        public ObservableCollection<string> Environments { get; } = new ObservableCollection<string>
        {
            "Development", "Staging", "Production"
        };

        public ObservableCollection<string> Roles { get; } = new ObservableCollection<string>
        {
            "Administrator", "Operator", "Viewer"
        };

        private int _currentStep = 1;
        public int CurrentStep
        {
            get { return _currentStep; }
            private set
            {
                _currentStep = value;
                NotifyOfPropertyChange(() => CurrentStep);
                NotifyOfPropertyChange(() => IsStep1);
                NotifyOfPropertyChange(() => IsStep2);
                NotifyOfPropertyChange(() => IsStep3);
                NotifyOfPropertyChange(() => IsStep4);
                NotifyOfPropertyChange(() => CanPreviousStep);
                NotifyOfPropertyChange(() => IsLastStep);
                NotifyOfPropertyChange(() => NextButtonText);
                NotifyOfPropertyChange(() => ProgressPercent);
                NotifyOfPropertyChange(() => StepSummaryText);
                UpdateStepStates();
            }
        }

        public bool IsStep1 { get { return CurrentStep == 1; } }
        public bool IsStep2 { get { return CurrentStep == 2; } }
        public bool IsStep3 { get { return CurrentStep == 3; } }
        public bool IsStep4 { get { return CurrentStep == 4; } }

        public bool CanPreviousStep { get { return CurrentStep > 1; } }
        public bool IsLastStep { get { return CurrentStep >= Steps.Count; } }

        public string NextButtonText
        {
            get { return IsLastStep ? "Submit" : "Next"; }
        }

        public double ProgressPercent
        {
            get
            {
                if (Steps.Count <= 1)
                {
                    return 100;
                }

                return (double)(CurrentStep - 1) / (Steps.Count - 1) * 100.0;
            }
        }

        public string StepSummaryText
        {
            get
            {
                return string.Format("Step {0} of {1}", CurrentStep, Steps.Count);
            }
        }

        #region Step 1: 基本信息
        private string _projectName = "MTS Automation Console";
        public string ProjectName
        {
            get { return _projectName; }
            set { _projectName = value; NotifyOfPropertyChange(() => ProjectName); }
        }

        private string _ownerName = "David Grey";
        public string OwnerName
        {
            get { return _ownerName; }
            set { _ownerName = value; NotifyOfPropertyChange(() => OwnerName); }
        }

        private string _contactEmail = "david@example.com";
        public string ContactEmail
        {
            get { return _contactEmail; }
            set { _contactEmail = value; NotifyOfPropertyChange(() => ContactEmail); }
        }

        private string _selectedDepartment = "研发部";
        public string SelectedDepartment
        {
            get { return _selectedDepartment; }
            set { _selectedDepartment = value; NotifyOfPropertyChange(() => SelectedDepartment); }
        }
        #endregion

        #region Step 2: 连接与配置
        private string _selectedEnvironment = "Development";
        public string SelectedEnvironment
        {
            get { return _selectedEnvironment; }
            set { _selectedEnvironment = value; NotifyOfPropertyChange(() => SelectedEnvironment); }
        }

        private string _apiBaseUrl = "https://api.example.com/v1";
        public string ApiBaseUrl
        {
            get { return _apiBaseUrl; }
            set { _apiBaseUrl = value; NotifyOfPropertyChange(() => ApiBaseUrl); }
        }

        private string _timeoutSeconds = "30";
        public string TimeoutSeconds
        {
            get { return _timeoutSeconds; }
            set { _timeoutSeconds = value; NotifyOfPropertyChange(() => TimeoutSeconds); }
        }

        private bool _enableMq = true;
        public bool EnableMq
        {
            get { return _enableMq; }
            set { _enableMq = value; NotifyOfPropertyChange(() => EnableMq); NotifyOfPropertyChange(() => EnableMqText); }
        }

        public string EnableMqText
        {
            get { return EnableMq ? "已启用" : "未启用"; }
        }
        #endregion

        #region Step 3: 权限与通知
        private string _selectedRole = "Administrator";
        public string SelectedRole
        {
            get { return _selectedRole; }
            set { _selectedRole = value; NotifyOfPropertyChange(() => SelectedRole); }
        }

        private bool _notifyEmail = true;
        public bool NotifyEmail
        {
            get { return _notifyEmail; }
            set { _notifyEmail = value; NotifyOfPropertyChange(() => NotifyEmail); NotifyOfPropertyChange(() => NotifySummary); }
        }

        private bool _notifySms;
        public bool NotifySms
        {
            get { return _notifySms; }
            set { _notifySms = value; NotifyOfPropertyChange(() => NotifySms); NotifyOfPropertyChange(() => NotifySummary); }
        }

        private string _remark = "初始化项目基础配置与告警通知。";
        public string Remark
        {
            get { return _remark; }
            set { _remark = value; NotifyOfPropertyChange(() => Remark); }
        }

        public string NotifySummary
        {
            get
            {
                if (NotifyEmail && NotifySms) return "邮件 + 短信";
                if (NotifyEmail) return "邮件";
                if (NotifySms) return "短信";
                return "不通知";
            }
        }
        #endregion

        public StepFormPageViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));

            Steps.Add(new FormStepItem(1, "基本信息", "填写项目与负责人"));
            Steps.Add(new FormStepItem(2, "连接配置", "API 与消息队列设置"));
            Steps.Add(new FormStepItem(3, "权限通知", "角色与告警策略"));
            Steps.Add(new FormStepItem(4, "确认提交", "核对信息并完成", isLast: true));

            UpdateStepStates();
        }

        public void PreviousStep()
        {
            if (CanPreviousStep)
            {
                CurrentStep--;
            }
        }

        public async Task NextOrSubmit()
        {
            if (!IsLastStep)
            {
                CurrentStep++;
                return;
            }

            string summary = string.Format(
                "项目：{0}\n负责人：{1}（{2}）\n环境：{3}\nAPI 地址：{4}\nMQ 推送：{5}\n权限角色：{6}\n通知方式：{7}",
                ProjectName, OwnerName, SelectedDepartment, SelectedEnvironment, ApiBaseUrl, EnableMqText, SelectedRole, NotifySummary);

            await _dialogService.ShowMessageAsync("提交成功", "分步表单已提交：\n\n" + summary, "完成");
            CurrentStep = 1;
        }

        public void ResetForm()
        {
            CurrentStep = 1;
        }

        private void UpdateStepStates()
        {
            foreach (FormStepItem step in Steps)
            {
                if (step.Number < _currentStep)
                {
                    step.State = StepItemState.Completed; // 已过：灰色
                }
                else if (step.Number == _currentStep)
                {
                    step.State = StepItemState.Current;   // 当前：黄色高亮
                }
                else
                {
                    step.State = StepItemState.Pending;   // 未执行：绿色
                }
            }
        }
    }
}
