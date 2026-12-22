using Caliburn.Micro;
using System.Collections.Generic;

namespace mtsToolCaliburn.Models
{
    /// <summary>
    /// DataTable 子表明细项（供 DataTablePage 自定义子表表头绑定）。
    /// </summary>
    public class DataTableDetailItem
    {
        public string Sku { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public string UnitPrice { get; set; }
        public string Subtotal { get; set; }
        public string Remark { get; set; }

        public DataTableDetailItem(string sku, string productName, int quantity, string unitPrice, string subtotal, string remark)
        {
            Sku = sku;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            Subtotal = subtotal;
            Remark = remark;
        }
    }

    public class DataTableEntry : PropertyChangedBase
    {
        public DataTableEntry(
            int order,
            string purchasedOn,
            string customer,
            string shipTo,
            string basePrice,
            string purchasedPrice,
            DataTableStatus status,
            List<DataTableDetailItem> details = null)
        {
            Order = order;
            PurchasedOn = purchasedOn;
            Customer = customer;
            ShipTo = shipTo;
            BasePrice = basePrice;
            PurchasedPrice = purchasedPrice;
            Status = status;
            Details = details ?? new List<DataTableDetailItem>();
        }

        public int Order { get; set; }

        public string PurchasedOn { get; set; }

        public string Customer { get; set; }

        public string ShipTo { get; set; }

        public string BasePrice { get; set; }

        public string PurchasedPrice { get; set; }

        public DataTableStatus Status { get; set; }

        public List<DataTableDetailItem> Details { get; set; }

        public bool HasDetails
        {
            get { return Details != null && Details.Count > 0; }
        }

        private bool _isExpanded;
        public bool IsExpanded
        {
            get { return _isExpanded; }
            set
            {
                if (_isExpanded == value)
                {
                    return;
                }

                _isExpanded = value;
                NotifyOfPropertyChange(() => IsExpanded);
            }
        }
    }

    public enum DataTableStatus
    {
        Pending,
        OnHold,
        Closed
    }
}
