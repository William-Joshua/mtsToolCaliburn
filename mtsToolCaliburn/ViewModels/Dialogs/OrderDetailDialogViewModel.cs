using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Models;
using System;
using System.Collections.Generic;

namespace mtsToolCaliburn.ViewModels.Dialogs
{
    /// <summary>
    /// 独立自定义弹窗 ViewModel（对应 Views/Dialogs/OrderDetailDialogView.xaml）。
    /// </summary>
    public class OrderDetailDialogViewModel : PropertyChangedBase, IDialogAware
    {
        public event Action<bool> RequestClose;

        private string _dialogTitle = "订单编辑";
        public string DialogTitle
        {
            get { return _dialogTitle; }
            set
            {
                _dialogTitle = value;
                NotifyOfPropertyChange(() => DialogTitle);
            }
        }

        public int Order { get; set; }
        public string PurchasedOn { get; set; }

        private string _customer;
        public string Customer
        {
            get { return _customer; }
            set
            {
                _customer = value;
                NotifyOfPropertyChange(() => Customer);
            }
        }

        private string _shipTo;
        public string ShipTo
        {
            get { return _shipTo; }
            set
            {
                _shipTo = value;
                NotifyOfPropertyChange(() => ShipTo);
            }
        }

        private string _basePrice;
        public string BasePrice
        {
            get { return _basePrice; }
            set
            {
                _basePrice = value;
                NotifyOfPropertyChange(() => BasePrice);
            }
        }

        private string _purchasedPrice;
        public string PurchasedPrice
        {
            get { return _purchasedPrice; }
            set
            {
                _purchasedPrice = value;
                NotifyOfPropertyChange(() => PurchasedPrice);
            }
        }

        private DataTableStatus _status;
        public DataTableStatus Status
        {
            get { return _status; }
            set
            {
                _status = value;
                NotifyOfPropertyChange(() => Status);
            }
        }

        public Array StatusOptions
        {
            get { return Enum.GetValues(typeof(DataTableStatus)); }
        }

        public List<DataTableDetailItem> Details { get; set; } = new List<DataTableDetailItem>();

        public bool HasDetails
        {
            get { return Details != null && Details.Count > 0; }
        }

        public void LoadFrom(DataTableEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            DialogTitle = string.Format("订单详情 / 编辑 - #{0}", entry.Order);
            Order = entry.Order;
            PurchasedOn = entry.PurchasedOn;
            Customer = entry.Customer;
            ShipTo = entry.ShipTo;
            BasePrice = entry.BasePrice;
            PurchasedPrice = entry.PurchasedPrice;
            Status = entry.Status;
            Details = entry.Details ?? new List<DataTableDetailItem>();

            NotifyOfPropertyChange(() => Order);
            NotifyOfPropertyChange(() => PurchasedOn);
            NotifyOfPropertyChange(() => Details);
            NotifyOfPropertyChange(() => HasDetails);
        }

        public void ApplyTo(DataTableEntry entry)
        {
            if (entry == null)
            {
                return;
            }

            entry.Customer = Customer;
            entry.ShipTo = ShipTo;
            entry.BasePrice = BasePrice;
            entry.PurchasedPrice = PurchasedPrice;
            entry.Status = Status;
        }

        public void Save()
        {
            Action<bool> handler = RequestClose;
            if (handler != null)
            {
                handler(true);
            }
        }

        public void Cancel()
        {
            Action<bool> handler = RequestClose;
            if (handler != null)
            {
                handler(false);
            }
        }
    }
}
