using mtsToolCaliburn.Models;
using mtsToolCaliburn.Repositories.Abstractions;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Repositories.Local
{
    /// <summary>
    /// DataTable 内存示例数据仓储（24 条示例数据；部分行包含子表明细，部分行无子表以验证 '>' 箭头自动隐藏）。
    /// </summary>
    public class MockDataTableRepository : IDataTableRepository
    {
        private readonly List<DataTableEntry> _entries;

        public MockDataTableRepository()
        {
            _entries = new List<DataTableEntry>
            {
                new DataTableEntry(1, "2024/08/03", "Edinburgh", "New York", "$1500", "$3200", DataTableStatus.OnHold, BuildSampleDetails(1)),
                new DataTableEntry(2, "2024/04/01", "Doe", "Brazil", "$4500", "$7500", DataTableStatus.Pending, BuildSampleDetails(2)),
                new DataTableEntry(3, "2024/11/21", "Sam", "Tokyo", "$2100", "$6300", DataTableStatus.Closed),
                new DataTableEntry(4, "2024/01/12", "Alice", "London", "$1800", "$2900", DataTableStatus.Closed, BuildSampleDetails(4)),
                new DataTableEntry(5, "2024/12/28", "Bob", "Berlin", "$3100", "$4800", DataTableStatus.Pending, BuildSampleDetails(5)),
                new DataTableEntry(6, "2024/10/30", "Sam", "Tokyo", "$2100", "$6300", DataTableStatus.OnHold),
                new DataTableEntry(7, "2024/03/11", "Cris", "Tokyo", "$2100", "$6300", DataTableStatus.Closed, BuildSampleDetails(7)),
                new DataTableEntry(8, "2024/06/25", "Cris", "Italy", "$6300", "$2100", DataTableStatus.OnHold, BuildSampleDetails(8)),
                new DataTableEntry(9, "2024/11/12", "Cris", "Tokyo", "$2100", "$6300", DataTableStatus.Closed),
                new DataTableEntry(10, "2024/12/26", "Tom", "Germany", "$1100", "$2300", DataTableStatus.Pending, BuildSampleDetails(10)),
                new DataTableEntry(11, "2025/01/05", "Grace", "Singapore", "$2700", "$3400", DataTableStatus.Closed, BuildSampleDetails(11)),
                new DataTableEntry(12, "2025/01/18", "Henry", "Sydney", "$1950", "$2600", DataTableStatus.Pending),
                new DataTableEntry(13, "2025/02/02", "Ivy", "Shanghai", "$5200", "$6800", DataTableStatus.OnHold, BuildSampleDetails(13)),
                new DataTableEntry(14, "2025/02/14", "Jack", "Toronto", "$1400", "$2100", DataTableStatus.Closed, BuildSampleDetails(14)),
                new DataTableEntry(15, "2025/03/03", "Karen", "Seoul", "$3300", "$4200", DataTableStatus.Pending),
                new DataTableEntry(16, "2025/03/19", "Leo", "Paris", "$2850", "$3900", DataTableStatus.Closed, BuildSampleDetails(16)),
                new DataTableEntry(17, "2025/04/07", "Mia", "Amsterdam", "$4100", "$5100", DataTableStatus.OnHold, BuildSampleDetails(17)),
                new DataTableEntry(18, "2025/04/22", "Noah", "Dublin", "$1600", "$2450", DataTableStatus.Closed),
                new DataTableEntry(19, "2025/05/09", "Olivia", "Zurich", "$6100", "$7900", DataTableStatus.Pending, BuildSampleDetails(19)),
                new DataTableEntry(20, "2025/05/27", "Paul", "Osaka", "$2250", "$3100", DataTableStatus.Closed, BuildSampleDetails(20)),
                new DataTableEntry(21, "2025/06/11", "Quinn", "Madrid", "$1750", "$2550", DataTableStatus.OnHold),
                new DataTableEntry(22, "2025/06/28", "Ryan", "Chicago", "$3900", "$5200", DataTableStatus.Closed, BuildSampleDetails(22)),
                new DataTableEntry(23, "2025/07/14", "Sophia", "Shenzhen", "$4700", "$6100", DataTableStatus.Pending, BuildSampleDetails(23)),
                new DataTableEntry(24, "2025/08/01", "Victor", "Boston", "$2950", "$3800", DataTableStatus.Closed)
            };
        }

        private static List<DataTableDetailItem> BuildSampleDetails(int orderNo)
        {
            return new List<DataTableDetailItem>
            {
                new DataTableDetailItem(
                    string.Format("SKU-{0:D3}-A", orderNo),
                    "工业采集模块 M100",
                    2 + (orderNo % 3),
                    "$450",
                    string.Format("${0}", (2 + (orderNo % 3)) * 450),
                    "标准出库"),
                new DataTableDetailItem(
                    string.Format("SKU-{0:D3}-B", orderNo),
                    "高精度传感器探头",
                    1 + (orderNo % 4),
                    "$280",
                    string.Format("${0}", (1 + (orderNo % 4)) * 280),
                    "含校准证书")
            };
        }

        public Task<IReadOnlyList<DataTableEntry>> GetAllAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            IReadOnlyList<DataTableEntry> snapshot = _entries.AsReadOnly();
            return Task.FromResult(snapshot);
        }
    }
}
