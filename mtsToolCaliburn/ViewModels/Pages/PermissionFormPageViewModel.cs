using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace mtsToolCaliburn.ViewModels.Pages
{
    /// <summary>
    /// 字段级权限演示表单：普通业务表单，通过切换角色演示
    /// 「部分输入框仅特定权限可见」与「部分输入框仅特定权限可编辑」。
    /// </summary>
    public class PermissionFormPageViewModel : Screen
    {
        private readonly IPermissionService _permissionService;
        private readonly IDialogService _dialogService;

        public IReadOnlyList<string> AvailableRoles { get { return _permissionService.AvailableRoles; } }

        public ObservableCollection<string> ApprovalStatuses { get; } = new ObservableCollection<string>
        {
            "Draft", "Pending Review", "Approved", "Rejected"
        };

        public string CurrentRole
        {
            get { return _permissionService.CurrentRole; }
            set
            {
                if (string.Equals(_permissionService.CurrentRole, value, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                _permissionService.CurrentRole = value;
                NotifyOfPropertyChange(() => CurrentRole);
                NotifyPermissionProperties();
            }
        }

        // ====== 字段级权限状态 ======
        private bool IsAdmin { get { return string.Equals(CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase); } }
        private bool IsOperator { get { return string.Equals(CurrentRole, "Operator", StringComparison.OrdinalIgnoreCase); } }

        /// <summary>成本底价 / 内部利润率：仅 Admin 可见</summary>
        public bool CanViewConfidentialFields { get { return IsAdmin; } }

        /// <summary>内部审批备注：Admin 与 Operator 可见</summary>
        public bool CanViewInternalRemark { get { return IsAdmin || IsOperator; } }

        /// <summary>基本业务字段（项目名称/客户名称/公开备注）：Admin 与 Operator 可编辑</summary>
        public bool CanEditBasicFields { get { return IsAdmin || IsOperator; } }
        public bool IsBasicFieldReadOnly { get { return !CanEditBasicFields; } }

        /// <summary>成交折扣 / 审核状态：仅 Admin 可编辑</summary>
        public bool CanEditApprovalFields { get { return IsAdmin; } }
        public bool IsApprovalFieldReadOnly { get { return !CanEditApprovalFields; } }

        /// <summary>提交保存按钮：Admin 与 Operator 可提交</summary>
        public bool CanSaveForm { get { return IsAdmin || IsOperator; } }

        public string RoleHintText
        {
            get
            {
                if (IsAdmin) return "当前为 Admin：全部字段可见且可编辑（含机密成本与审批字段）。";
                if (IsOperator) return "当前为 Operator：基础字段可编辑；审批字段只读；机密成本字段隐藏。";
                return "当前为 Viewer：仅基础信息只读可见；内部备注与机密字段隐藏；禁止保存。";
            }
        }

        // ====== 普通业务表单字段 ======
        private string _projectCode = "PRJ-2026-0812";
        public string ProjectCode
        {
            get { return _projectCode; }
            set { _projectCode = value; NotifyOfPropertyChange(() => ProjectCode); }
        }

        private string _customerName = "Acme Automation Ltd.";
        public string CustomerName
        {
            get { return _customerName; }
            set { _customerName = value; NotifyOfPropertyChange(() => CustomerName); }
        }

        private string _quotedPrice = "$18,500";
        public string QuotedPrice
        {
            get { return _quotedPrice; }
            set { _quotedPrice = value; NotifyOfPropertyChange(() => QuotedPrice); }
        }

        private string _discountPercent = "8%";
        public string DiscountPercent
        {
            get { return _discountPercent; }
            set { _discountPercent = value; NotifyOfPropertyChange(() => DiscountPercent); }
        }

        private string _selectedApprovalStatus = "Pending Review";
        public string SelectedApprovalStatus
        {
            get { return _selectedApprovalStatus; }
            set { _selectedApprovalStatus = value; NotifyOfPropertyChange(() => SelectedApprovalStatus); }
        }

        private string _costPrice = "$11,200";
        public string CostPrice
        {
            get { return _costPrice; }
            set { _costPrice = value; NotifyOfPropertyChange(() => CostPrice); }
        }

        private string _profitMargin = "39.5%";
        public string ProfitMargin
        {
            get { return _profitMargin; }
            set { _profitMargin = value; NotifyOfPropertyChange(() => ProfitMargin); }
        }

        private string _internalRemark = "客户希望 Q3 完成现场联调与验收。";
        public string InternalRemark
        {
            get { return _internalRemark; }
            set { _internalRemark = value; NotifyOfPropertyChange(() => InternalRemark); }
        }

        private string _publicRemark = "标准交付周期 15 个工作日。";
        public string PublicRemark
        {
            get { return _publicRemark; }
            set { _publicRemark = value; NotifyOfPropertyChange(() => PublicRemark); }
        }

        public PermissionFormPageViewModel(IPermissionService permissionService, IDialogService dialogService)
        {
            _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
        }

        private void NotifyPermissionProperties()
        {
            NotifyOfPropertyChange(() => CanViewConfidentialFields);
            NotifyOfPropertyChange(() => CanViewInternalRemark);
            NotifyOfPropertyChange(() => CanEditBasicFields);
            NotifyOfPropertyChange(() => IsBasicFieldReadOnly);
            NotifyOfPropertyChange(() => CanEditApprovalFields);
            NotifyOfPropertyChange(() => IsApprovalFieldReadOnly);
            NotifyOfPropertyChange(() => CanSaveForm);
            NotifyOfPropertyChange(() => RoleHintText);
        }

        public async Task SaveOrder()
        {
            if (!CanSaveForm)
            {
                await _dialogService.ShowMessageAsync("无操作权限", "当前角色仅具备只读权限，无法保存修改。", "知道了");
                return;
            }

            await _dialogService.ShowMessageAsync(
                "保存成功",
                string.Format("角色：{0}\n项目编号：{1}\n客户：{2}\n报价：{3}\n审批状态：{4}",
                    CurrentRole, ProjectCode, CustomerName, QuotedPrice, SelectedApprovalStatus),
                "确定");
        }
    }
}
