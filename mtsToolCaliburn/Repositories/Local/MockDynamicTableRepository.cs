using mtsToolCaliburn.Commons.DataTable;
using mtsToolCaliburn.Repositories.Abstractions;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace mtsToolCaliburn.Repositories.Local
{
    /// <summary>
    /// 模拟数据库多表元数据与数据仓储（同时下发主表与子表的列元数据；每第 3 行无子表数据以验证 '>' 箭头隐藏）。
    /// </summary>
    public class MockDynamicTableRepository : IDynamicTableRepository
    {
        private readonly Dictionary<string, DynamicTableSchemaResult> _tables;

        public MockDynamicTableRepository()
        {
            _tables = new Dictionary<string, DynamicTableSchemaResult>(StringComparer.OrdinalIgnoreCase)
            {
                { "DeviceMonitor", BuildDeviceMonitorTable() },
                { "OrderRecords", BuildOrderRecordsTable() },
                { "SystemLogs", BuildSystemLogsTable() }
            };
        }

        public Task<IReadOnlyList<string>> GetAvailableTablesAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            IReadOnlyList<string> names = new List<string>(_tables.Keys).AsReadOnly();
            return Task.FromResult(names);
        }

        public Task<DynamicTableSchemaResult> LoadTableAsync(string tableName, CancellationToken cancellationToken = default(CancellationToken))
        {
            DynamicTableSchemaResult result;
            if (!string.IsNullOrWhiteSpace(tableName) && _tables.TryGetValue(tableName, out result))
            {
                return Task.FromResult(result);
            }

            return Task.FromResult(_tables["DeviceMonitor"]);
        }

        private static DynamicTableSchemaResult BuildDeviceMonitorTable()
        {
            List<DynamicColumnSchema> columns = new List<DynamicColumnSchema>
            {
                new DynamicColumnSchema("DeviceId", "设备编号", 110, FilterOperator.Contains),
                new DynamicColumnSchema("Line", "产线", 110, FilterOperator.Equals),
                new DynamicColumnSchema("Temperature", "温度 (℃)", null, FilterOperator.GreaterOrEqual),
                new DynamicColumnSchema("Pressure", "压力 (kPa)", null, FilterOperator.GreaterOrEqual),
                new DynamicColumnSchema("Status", "运行状态", 120, FilterOperator.Equals),
                new DynamicColumnSchema("UpdatedAt", "最后上报时间", null, FilterOperator.GreaterOrEqual)
            };

            List<DynamicColumnSchema> detailColumns = new List<DynamicColumnSchema>
            {
                new DynamicColumnSchema("Channel", "传感器通道", 120),
                new DynamicColumnSchema("Metric", "监测项", null),
                new DynamicColumnSchema("CurrentValue", "实时读数", 120),
                new DynamicColumnSchema("Threshold", "告警阈值", 120),
                new DynamicColumnSchema("Health", "健康状态", 100)
            };

            string[] lines = { "Line-A", "Line-B", "Line-C" };
            string[] statuses = { "Running", "Idle", "Warning", "Offline" };
            List<DynamicTableRow> rows = new List<DynamicTableRow>();

            for (int i = 1; i <= 18; i++)
            {
                List<DynamicTableRow> detailRows = null;
                if (i % 3 != 0)
                {
                    detailRows = new List<DynamicTableRow>
                    {
                        new DynamicTableRow(new Dictionary<string, object>
                        {
                            { "Channel", "CH-01" },
                            { "Metric", "主轴温度" },
                            { "CurrentValue", string.Format("{0:F1} ℃", 40.0 + (i * 2.3) % 35.0) },
                            { "Threshold", "80.0 ℃" },
                            { "Health", "Normal" }
                        }),
                        new DynamicTableRow(new Dictionary<string, object>
                        {
                            { "Channel", "CH-02" },
                            { "Metric", "腔体气压" },
                            { "CurrentValue", string.Format("{0:F1} kPa", 100.5 + (i * 4.1) % 25.0) },
                            { "Threshold", "130.0 kPa" },
                            { "Health", i % 4 == 0 ? "Warning" : "Normal" }
                        })
                    };
                }

                rows.Add(new DynamicTableRow(
                    new Dictionary<string, object>
                    {
                        { "DeviceId", string.Format("DEV-{0:D3}", i) },
                        { "Line", lines[i % lines.Length] },
                        { "Temperature", Math.Round(42.5 + (i * 3.7) % 45.0, 1) },
                        { "Pressure", Math.Round(101.2 + (i * 5.3) % 30.0, 1) },
                        { "Status", statuses[i % statuses.Length] },
                        { "UpdatedAt", string.Format("2025/05/{0:D2} 10:{1:D2}:00", (i % 28) + 1, (i * 3) % 60) }
                    },
                    detailRows != null ? detailColumns : null,
                    detailRows));
            }

            return new DynamicTableSchemaResult("DeviceMonitor", columns, rows);
        }

        private static DynamicTableSchemaResult BuildOrderRecordsTable()
        {
            List<DynamicColumnSchema> columns = new List<DynamicColumnSchema>
            {
                new DynamicColumnSchema("OrderNo", "订单号", 130, FilterOperator.Contains),
                new DynamicColumnSchema("Customer", "客户名称", null, FilterOperator.Contains),
                new DynamicColumnSchema("Category", "产品类别", null, FilterOperator.Equals),
                new DynamicColumnSchema("Qty", "数量", 90, FilterOperator.GreaterOrEqual),
                new DynamicColumnSchema("Amount", "金额", null, FilterOperator.GreaterOrEqual),
                new DynamicColumnSchema("OrderDate", "下单日期", null, FilterOperator.GreaterOrEqual)
            };

            List<DynamicColumnSchema> detailColumns = new List<DynamicColumnSchema>
            {
                new DynamicColumnSchema("LineNo", "行号", 70),
                new DynamicColumnSchema("PartCode", "物料编码", 130),
                new DynamicColumnSchema("Spec", "规格型号", null),
                new DynamicColumnSchema("BatchQty", "发货数量", 100),
                new DynamicColumnSchema("Warehouse", "发货仓库", 120)
            };

            string[] customers = { "Acme Corp", "Globex", "Initech", "Umbrella", "Stark Tech", "Wayne Ind" };
            string[] categories = { "Sensor", "Controller", "Gateway", "License" };
            List<DynamicTableRow> rows = new List<DynamicTableRow>();

            for (int i = 1; i <= 16; i++)
            {
                int qty = 5 + (i * 7) % 50;
                int amount = qty * (120 + (i * 35) % 200);

                List<DynamicTableRow> detailRows = null;
                if (i % 3 != 0)
                {
                    detailRows = new List<DynamicTableRow>
                    {
                        new DynamicTableRow(new Dictionary<string, object>
                        {
                            { "LineNo", 1 },
                            { "PartCode", string.Format("PT-{0:D4}-X", i) },
                            { "Spec", categories[i % categories.Length] + " Standard v2" },
                            { "BatchQty", qty },
                            { "Warehouse", i % 2 == 0 ? "上海一号仓" : "深圳保税仓" }
                        })
                    };
                }

                rows.Add(new DynamicTableRow(
                    new Dictionary<string, object>
                    {
                        { "OrderNo", string.Format("ORD-2025-{0:D4}", 1000 + i) },
                        { "Customer", customers[i % customers.Length] },
                        { "Category", categories[i % categories.Length] },
                        { "Qty", qty },
                        { "Amount", "$" + amount },
                        { "OrderDate", string.Format("2025/{0:D2}/{1:D2}", (i % 12) + 1, (i * 2) % 28 + 1) }
                    },
                    detailRows != null ? detailColumns : null,
                    detailRows));
            }

            return new DynamicTableSchemaResult("OrderRecords", columns, rows);
        }

        private static DynamicTableSchemaResult BuildSystemLogsTable()
        {
            List<DynamicColumnSchema> columns = new List<DynamicColumnSchema>
            {
                new DynamicColumnSchema("LogId", "日志 ID", 90, FilterOperator.GreaterOrEqual),
                new DynamicColumnSchema("Module", "模块", 120, FilterOperator.Equals),
                new DynamicColumnSchema("Level", "级别", 100, FilterOperator.Equals),
                new DynamicColumnSchema("ElapsedMs", "耗时 (ms)", 110, FilterOperator.GreaterOrEqual),
                new DynamicColumnSchema("Message", "消息内容", null, FilterOperator.Contains)
            };

            List<DynamicColumnSchema> detailColumns = new List<DynamicColumnSchema>
            {
                new DynamicColumnSchema("Step", "执行阶段", 120),
                new DynamicColumnSchema("SpanMs", "阶段耗时(ms)", 120),
                new DynamicColumnSchema("Detail", "上下文详情", null)
            };

            string[] modules = { "Auth", "SyncAPI", "MQConsumer", "Scheduler" };
            string[] levels = { "INFO", "WARN", "ERROR" };
            List<DynamicTableRow> rows = new List<DynamicTableRow>();

            for (int i = 1; i <= 15; i++)
            {
                string level = levels[i % levels.Length];
                List<DynamicTableRow> detailRows = null;
                if (i % 3 != 0)
                {
                    detailRows = new List<DynamicTableRow>
                    {
                        new DynamicTableRow(new Dictionary<string, object>
                        {
                            { "Step", "Receive" },
                            { "SpanMs", 8 + i },
                            { "Detail", "Deserialized payload from broker." }
                        }),
                        new DynamicTableRow(new Dictionary<string, object>
                        {
                            { "Step", "Persist" },
                            { "SpanMs", 20 + i * 3 },
                            { "Detail", "Committed transaction to database." }
                        })
                    };
                }

                rows.Add(new DynamicTableRow(
                    new Dictionary<string, object>
                    {
                        { "LogId", 10000 + i },
                        { "Module", modules[i % modules.Length] },
                        { "Level", level },
                        { "ElapsedMs", 15 + (i * 47) % 600 },
                        { "Message", string.Format("[{0}] Task batch #{1} processed from queue.", level, i) }
                    },
                    detailRows != null ? detailColumns : null,
                    detailRows));
            }

            return new DynamicTableSchemaResult("SystemLogs", columns, rows);
        }
    }
}
