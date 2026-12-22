using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Models;
using mtsToolCaliburn.ViewModels.Dialogs;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class BasicTablePageViewModel : Screen
    {
        private readonly IDialogService _dialogService;
        private readonly IScreenFactory _screenFactory;

        public ObservableCollection<BasicTableEntry> BasicTableEntries { get; set; }
        public ObservableCollection<HoverableTableEntry> HoverableTableEntries { get; set; }

        private string _lastActionMessage = "点击表格行按钮或右侧演示按钮体验 MahApps 弹窗与自定义 Dialog。";
        public string LastActionMessage
        {
            get { return _lastActionMessage; }
            set
            {
                _lastActionMessage = value;
                NotifyOfPropertyChange(() => LastActionMessage);
            }
        }

        public BasicTablePageViewModel(IDialogService dialogService, IScreenFactory screenFactory)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _screenFactory = screenFactory ?? throw new ArgumentNullException(nameof(screenFactory));

            BasicTableEntries = new ObservableCollection<BasicTableEntry>
            {
                new BasicTableEntry("Jacob", "53275531", "12 May 2025", "Pending"),
                new BasicTableEntry("Messsy", "53275532", "15 May 2025", "In progress"),
                new BasicTableEntry("John", "53275533", "14 May 2025", "Fixed"),
                new BasicTableEntry("Peter", "53275534", "16 May 2025", "Completed"),
                new BasicTableEntry("Dave", "53275535", "20 May 2025", "In progress")
            };

            HoverableTableEntries = new ObservableCollection<HoverableTableEntry>();
        }

        public async Task ViewEntry(BasicTableEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            string message = string.Format(
                "Profile：{0}\nVatNo.：{1}\nCreated：{2}\nStatus：{3}",
                entry.Profile, entry.VatNo, entry.Created, entry.Status);

            await _dialogService.ShowMessageAsync("Basic Table 详情", message, "关闭");
            LastActionMessage = string.Format("已查看 {0} ({1}) 的详情。", entry.Profile, entry.VatNo);
        }

        public async Task EditWithCustomDialog(BasicTableEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            OrderDetailDialogViewModel dialogVm = _screenFactory.Create<OrderDetailDialogViewModel>()
                ?? new OrderDetailDialogViewModel();

            DataTableEntry tempEntry = new DataTableEntry(
                100,
                entry.Created,
                entry.Profile,
                "VAT-" + entry.VatNo,
                "$1200",
                "$1500",
                DataTableStatus.Pending);

            dialogVm.LoadFrom(tempEntry);
            dialogVm.DialogTitle = string.Format("自定义弹窗 - {0} ({1})", entry.Profile, entry.VatNo);

            bool saved = await _dialogService.ShowCustomDialogAsync(dialogVm);
            if (saved)
            {
                entry.Profile = dialogVm.Customer;
                LastActionMessage = string.Format("已通过自定义 Dialog 保存 {0}。", entry.Profile);
            }
            else
            {
                LastActionMessage = string.Format("已取消编辑 {0}。", entry.Profile);
            }
        }

        public async Task ConfirmRemove(BasicTableEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            bool confirmed = await _dialogService.ShowConfirmAsync(
                "确认删除",
                string.Format("确定要移除 {0} (VatNo: {1}) 吗？", entry.Profile, entry.VatNo),
                "确定",
                "取消");

            if (confirmed)
            {
                BasicTableEntries.Remove(entry);
                LastActionMessage = string.Format("已移除 {0}。", entry.Profile);
            }
        }

        public async Task ShowSampleMessageDialog()
        {
            await _dialogService.ShowMessageAsync("MahApps 提示弹窗", "这是一个通过 IDialogService 弹出的基础消息提示框。", "知道了");
            LastActionMessage = "已演示基础消息弹窗。";
        }

        public async Task ShowSampleConfirmDialog()
        {
            bool confirmed = await _dialogService.ShowConfirmAsync("MahApps 确认弹窗", "是否继续执行当前示例操作？", "继续", "取消");
            LastActionMessage = confirmed ? "用户点击了【继续】。" : "用户点击了【取消】。";
        }

        public async Task ShowSampleCustomDialog()
        {
            OrderDetailDialogViewModel dialogVm = _screenFactory.Create<OrderDetailDialogViewModel>()
                ?? new OrderDetailDialogViewModel();

            DataTableEntry sample = new DataTableEntry(
                1001,
                "2025/05/20",
                "Sample Customer",
                "Shanghai",
                "$1000",
                "$1280",
                DataTableStatus.OnHold);

            dialogVm.LoadFrom(sample);
            bool saved = await _dialogService.ShowCustomDialogAsync(dialogVm);
            LastActionMessage = saved ? "用户保存了自定义 Dialog。" : "用户关闭了自定义 Dialog。";
        }
    }

    public class BasicTableEntry : PropertyChangedBase
    {
        private string _profile;
        public string Profile
        {
            get { return _profile; }
            set
            {
                _profile = value;
                NotifyOfPropertyChange(() => Profile);
            }
        }

        public string VatNo { get; set; }
        public string Created { get; set; }
        public string Status { get; set; }

        public BasicTableEntry()
        {
        }

        public BasicTableEntry(string profile, string vatNo, string created, string status)
        {
            _profile = profile;
            VatNo = vatNo;
            Created = created;
            Status = status;
        }
    }

    public class HoverableTableEntry
    {
        public HoverableTableEntry()
        {
        }
    }
}
