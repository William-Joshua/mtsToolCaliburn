using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Commons.DataTable;
using mtsToolCaliburn.Models;
using mtsToolCaliburn.Repositories.Abstractions;
using mtsToolCaliburn.ViewModels.Dialogs;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class DataTablePageViewModel : Screen
    {
        private readonly InMemoryDataTableProvider<DataTableEntry> _provider;
        private readonly IDialogService _dialogService;
        private readonly IScreenFactory _screenFactory;

        public DataTableController<DataTableEntry> Table { get; }

        private string _actionFeedback = "提示：首行独立过滤行支持选择运算符（包含/等于/大于/小于等）并自动与底部分页联动。";
        public string ActionFeedback
        {
            get { return _actionFeedback; }
            set
            {
                _actionFeedback = value;
                NotifyOfPropertyChange(() => ActionFeedback);
            }
        }

        public DataTablePageViewModel(
            IDataTableRepository dataTableRepository,
            IDialogService dialogService,
            IScreenFactory screenFactory)
        {
            if (dataTableRepository == null)
            {
                throw new ArgumentNullException(nameof(dataTableRepository));
            }
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
            _screenFactory = screenFactory ?? throw new ArgumentNullException(nameof(screenFactory));

            _provider = new InMemoryDataTableProvider<DataTableEntry>(ct => dataTableRepository.GetAllAsync(ct));
            Table = new DataTableController<DataTableEntry>(_provider);
        }

        protected override async Task OnActivatedAsync(CancellationToken cancellationToken)
        {
            await base.OnActivatedAsync(cancellationToken);
            await Table.RefreshAsync(cancellationToken);
        }

        public async Task ViewEntry(DataTableEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            ActionFeedback = string.Format(
                "已选中订单 #{0} | 客户：{1} | 目的地：{2} | 价格：{3} -> {4} | 状态：{5}",
                entry.Order, entry.Customer, entry.ShipTo, entry.BasePrice, entry.PurchasedPrice, entry.Status);

            StringBuilder detailText = new StringBuilder();
            detailText.AppendLine(string.Format("订单编号：#{0}", entry.Order));
            detailText.AppendLine(string.Format("下单日期：{0}", entry.PurchasedOn));
            detailText.AppendLine(string.Format("客户名称：{0}", entry.Customer));
            detailText.AppendLine(string.Format("收货地址：{0}", entry.ShipTo));
            detailText.AppendLine(string.Format("基准价格：{0}    成交价格：{1}", entry.BasePrice, entry.PurchasedPrice));
            detailText.AppendLine(string.Format("当前状态：{0}", entry.Status));
            detailText.AppendLine(string.Format("子表明细：{0} 条", entry.Details != null ? entry.Details.Count : 0));

            if (entry.HasDetails)
            {
                detailText.AppendLine();
                detailText.AppendLine("明细列表：");
                foreach (DataTableDetailItem item in entry.Details)
                {
                    detailText.AppendLine(string.Format("  • [{0}] {1} x {2} = {3}",
                        item.Sku, item.ProductName, item.Quantity, item.Subtotal));
                }
            }

            await _dialogService.ShowMessageAsync(
                string.Format("订单详情 - #{0}", entry.Order),
                detailText.ToString().TrimEnd(),
                "关闭");
        }

        public async Task OpenCustomDialog(DataTableEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            OrderDetailDialogViewModel dialogVm = _screenFactory.Create<OrderDetailDialogViewModel>()
                ?? new OrderDetailDialogViewModel();
            dialogVm.LoadFrom(entry);

            bool saved = await _dialogService.ShowCustomDialogAsync(dialogVm);
            if (saved)
            {
                dialogVm.ApplyTo(entry);
                ActionFeedback = string.Format("已通过自定义弹窗保存订单 #{0} 的修改。", entry.Order);
                await Table.RefreshAsync();
            }
            else
            {
                ActionFeedback = string.Format("已取消编辑订单 #{0}。", entry.Order);
            }
        }

        public async Task CycleStatus(DataTableEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            switch (entry.Status)
            {
                case DataTableStatus.Pending:
                    entry.Status = DataTableStatus.OnHold;
                    break;
                case DataTableStatus.OnHold:
                    entry.Status = DataTableStatus.Closed;
                    break;
                default:
                    entry.Status = DataTableStatus.Pending;
                    break;
            }

            ActionFeedback = string.Format("订单 #{0} 状态已更新为：{1}", entry.Order, entry.Status);
            await Table.RefreshAsync();
        }
    }
}
