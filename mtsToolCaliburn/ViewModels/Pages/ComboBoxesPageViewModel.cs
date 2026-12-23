using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class DeviceOptionItem
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
    }

    public class CheckableComboItem : PropertyChangedBase
    {
        private readonly System.Action _onSelectionChanged;

        public CheckableComboItem(string key, string label, string tag, bool isChecked, System.Action onSelectionChanged)
        {
            Key = key;
            Label = label;
            Tag = tag;
            _isChecked = isChecked;
            _onSelectionChanged = onSelectionChanged;
        }

        public string Key { get; private set; }
        public string Label { get; private set; }
        public string Tag { get; private set; }

        private bool _isChecked;
        public bool IsChecked
        {
            get { return _isChecked; }
            set
            {
                if (_isChecked == value)
                {
                    return;
                }
                _isChecked = value;
                NotifyOfPropertyChange(() => IsChecked);
                if (_onSelectionChanged != null)
                {
                    _onSelectionChanged();
                }
            }
        }
    }

    public class EquipmentTableRow
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Line { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
    }

    public class OrgTreeNode
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string FullPath { get; set; }
        public string NodeType { get; set; }
        public string IconKind { get; set; }
        public List<OrgTreeNode> Children { get; set; }

        public OrgTreeNode()
        {
            Children = new List<OrgTreeNode>();
        }
    }

    /// <summary>
    /// Basic UI Elements -> ComboBoxes 下拉选择框组件演示页：
    /// 单选、数据绑定、带复选框多选、多列表格下拉、树状分层下拉，每个模块均提供交互演示区与可复制代码区。
    /// </summary>
    public class ComboBoxesPageViewModel : Screen
    {
        public ComboBoxesPageViewModel()
        {
            InitializeSingleSelect();
            InitializeDataBinding();
            InitializeMultiSelect();
            InitializeTableDropDown();
            InitializeTreeDropDown();
        }

        #region 复制代码反馈
        private string _copyStatus = string.Empty;
        public string CopyStatus
        {
            get { return _copyStatus; }
            set { _copyStatus = value; NotifyOfPropertyChange(() => CopyStatus); }
        }

        public void CopyCode(string section)
        {
            string code = null;
            switch (section)
            {
                case "single": code = SingleSelectCode; break;
                case "binding": code = DataBindingCode; break;
                case "multi": code = MultiSelectCode; break;
                case "table": code = TableDropDownCode; break;
                case "tree": code = TreeDropDownCode; break;
                default: code = section; break;
            }

            if (string.IsNullOrEmpty(code))
            {
                return;
            }

            try
            {
                Clipboard.SetText(code);
                CopyStatus = "已复制到剪贴板 (" + DateTime.Now.ToString("HH:mm:ss") + ")";
            }
            catch
            {
                CopyStatus = "剪贴板繁忙，请手动选中代码 Ctrl+C 复制";
            }
        }
        #endregion

        #region 1. 基础单选 ComboBox
        public BindableCollection<string> EnvironmentOptions { get; private set; }

        private string _selectedEnvironment;
        public string SelectedEnvironment
        {
            get { return _selectedEnvironment; }
            set { _selectedEnvironment = value; NotifyOfPropertyChange(() => SelectedEnvironment); }
        }

        private void InitializeSingleSelect()
        {
            EnvironmentOptions = new BindableCollection<string>
            {
                "开发环境 (Development)",
                "集成测试 (Staging)",
                "预发布环境 (Pre-Prod)",
                "生产环境 (Production)"
            };
            SelectedEnvironment = EnvironmentOptions[0];
        }

        public string SingleSelectCode
        {
            get
            {
                return
@"<ComboBox Style=""{StaticResource select-primary}""
          commons:ComboBoxAssist.Placeholder=""请选择运行环境""
          ItemsSource=""{Binding EnvironmentOptions}""
          SelectedItem=""{Binding SelectedEnvironment, Mode=TwoWay}""/>";
            }
        }
        #endregion

        #region 2. 数据绑定（DisplayMemberPath / SelectedValuePath / 自定义模板）
        public BindableCollection<DeviceOptionItem> DeviceOptions { get; private set; }

        private string _selectedDeviceCode;
        public string SelectedDeviceCode
        {
            get { return _selectedDeviceCode; }
            set
            {
                _selectedDeviceCode = value;
                NotifyOfPropertyChange(() => SelectedDeviceCode);
                NotifyOfPropertyChange(() => SelectedDeviceSummary);
            }
        }

        private DeviceOptionItem _selectedRichDevice;
        public DeviceOptionItem SelectedRichDevice
        {
            get { return _selectedRichDevice; }
            set
            {
                _selectedRichDevice = value;
                NotifyOfPropertyChange(() => SelectedRichDevice);
                NotifyOfPropertyChange(() => SelectedDeviceSummary);
            }
        }

        public string SelectedDeviceSummary
        {
            get
            {
                string richName = SelectedRichDevice != null ? SelectedRichDevice.Name + " (" + SelectedRichDevice.Code + ")" : "未选择";
                return string.Format("SelectedValue = {0}  |  自定义模板选中 = {1}", SelectedDeviceCode ?? "null", richName);
            }
        }

        public void CycleBoundDevice()
        {
            if (DeviceOptions == null || DeviceOptions.Count == 0)
            {
                return;
            }

            int idx = 0;
            for (int i = 0; i < DeviceOptions.Count; i++)
            {
                if (DeviceOptions[i].Code == SelectedDeviceCode)
                {
                    idx = (i + 1) % DeviceOptions.Count;
                    break;
                }
            }
            SelectedDeviceCode = DeviceOptions[idx].Code;
            SelectedRichDevice = DeviceOptions[idx];
        }

        private void InitializeDataBinding()
        {
            DeviceOptions = new BindableCollection<DeviceOptionItem>
            {
                new DeviceOptionItem { Code = "PLC-S7-1500", Name = "西门子主控 PLC", Category = "控制器", Status = "在线", StatusColor = "#1bcfb4" },
                new DeviceOptionItem { Code = "GW-MQTT-02", Name = "边缘 MQTT 采集网关", Category = "通信网关", Status = "在线", StatusColor = "#1bcfb4" },
                new DeviceOptionItem { Code = "SEN-TEMP-09", Name = "高精度温湿度变送器", Category = "传感器", Status = "告警", StatusColor = "#f59e0b" },
                new DeviceOptionItem { Code = "INV-ABB-04", Name = "ABB 变频驱动器", Category = "执行器", Status = "离线", StatusColor = "#fe7c96" }
            };
            SelectedDeviceCode = DeviceOptions[0].Code;
            SelectedRichDevice = DeviceOptions[1];
        }

        public string DataBindingCode
        {
            get
            {
                return
@"<!-- 方式 A：DisplayMemberPath + SelectedValuePath 双向绑定 -->
<ComboBox Style=""{StaticResource select-primary}""
          ItemsSource=""{Binding DeviceOptions}""
          DisplayMemberPath=""Name""
          SelectedValuePath=""Code""
          SelectedValue=""{Binding SelectedDeviceCode, Mode=TwoWay}""/>

<!-- 方式 B：自定义 ItemTemplate 显示状态点与编码 -->
<ComboBox Style=""{StaticResource select-primary}""
          ItemsSource=""{Binding DeviceOptions}""
          SelectedItem=""{Binding SelectedRichDevice, Mode=TwoWay}"">
    <ComboBox.ItemTemplate>
        <DataTemplate>
            <StackPanel Orientation=""Horizontal"">
                <Ellipse Width=""8"" Height=""8"" Fill=""{Binding StatusColor}"" Margin=""0 0 8 0""/>
                <TextBlock Text=""{Binding Name}"" FontWeight=""SemiBold""/>
                <TextBlock Text=""{Binding Code, StringFormat= ({0})}"" Opacity=""0.7""/>
            </StackPanel>
        </DataTemplate>
    </ComboBox.ItemTemplate>
</ComboBox>";
            }
        }
        #endregion

        #region 3. 带复选框的多选下拉框
        public BindableCollection<CheckableComboItem> MultiSelectItems { get; private set; }

        public string MultiSelectDisplayText
        {
            get
            {
                if (MultiSelectItems == null)
                {
                    return string.Empty;
                }
                List<string> chosen = MultiSelectItems.Where(x => x.IsChecked).Select(x => x.Label).ToList();
                if (chosen.Count == 0)
                {
                    return string.Empty;
                }
                return string.Format("已选 {0} 项：{1}", chosen.Count, string.Join("、", chosen));
            }
        }

        public string MultiSelectKeysText
        {
            get
            {
                if (MultiSelectItems == null)
                {
                    return "[]";
                }
                List<string> keys = MultiSelectItems.Where(x => x.IsChecked).Select(x => x.Key).ToList();
                return keys.Count == 0 ? "[]" : "[ " + string.Join(", ", keys) + " ]";
            }
        }

        private void NotifyMultiSelectChanged()
        {
            NotifyOfPropertyChange(() => MultiSelectDisplayText);
            NotifyOfPropertyChange(() => MultiSelectKeysText);
        }

        public void SelectAllMulti()
        {
            foreach (CheckableComboItem item in MultiSelectItems)
            {
                item.IsChecked = true;
            }
        }

        public void ClearAllMulti()
        {
            foreach (CheckableComboItem item in MultiSelectItems)
            {
                item.IsChecked = false;
            }
        }

        private void InitializeMultiSelect()
        {
            MultiSelectItems = new BindableCollection<CheckableComboItem>
            {
                new CheckableComboItem("MODBUS", "Modbus TCP 采集", "协议", true, NotifyMultiSelectChanged),
                new CheckableComboItem("OPCUA", "OPC-UA 工业总线", "协议", true, NotifyMultiSelectChanged),
                new CheckableComboItem("MQTT", "MQTT 云端遥测", "物联网", false, NotifyMultiSelectChanged),
                new CheckableComboItem("KAFKA", "Kafka 实时流推送", "消息队列", false, NotifyMultiSelectChanged),
                new CheckableComboItem("REST", "RestSharp WebAPI", "接口", true, NotifyMultiSelectChanged)
            };
        }

        public string MultiSelectCode
        {
            get
            {
                return
@"<ComboBox Style=""{StaticResource select-multiselect}""
          commons:ComboBoxAssist.Placeholder=""请勾选需要启用的采集通道...""
          commons:ComboBoxAssist.DisplayText=""{Binding MultiSelectDisplayText}""
          ItemsSource=""{Binding MultiSelectItems}"">
    <ComboBox.ItemTemplate>
        <DataTemplate>
            <CheckBox IsChecked=""{Binding IsChecked, Mode=TwoWay}""
                      Margin=""6 4"" Cursor=""Hand"">
                <StackPanel Orientation=""Horizontal"">
                    <TextBlock Text=""{Binding Label}""/>
                    <TextBlock Text=""{Binding Tag, StringFormat= [{0}]}"" Opacity=""0.6""/>
                </StackPanel>
            </CheckBox>
        </DataTemplate>
    </ComboBox.ItemTemplate>
</ComboBox>";
            }
        }
        #endregion

        #region 4. 多列表格下拉框（Table-like Multi-Column）
        public BindableCollection<EquipmentTableRow> EquipmentRows { get; private set; }

        private EquipmentTableRow _selectedEquipmentRow;
        public EquipmentTableRow SelectedEquipmentRow
        {
            get { return _selectedEquipmentRow; }
            set
            {
                _selectedEquipmentRow = value;
                NotifyOfPropertyChange(() => SelectedEquipmentRow);
                NotifyOfPropertyChange(() => SelectedEquipmentDisplay);
            }
        }

        public string SelectedEquipmentDisplay
        {
            get
            {
                if (SelectedEquipmentRow == null)
                {
                    return string.Empty;
                }
                return string.Format("{0} · {1}（{2} / {3}）",
                    SelectedEquipmentRow.Code,
                    SelectedEquipmentRow.Name,
                    SelectedEquipmentRow.Line,
                    SelectedEquipmentRow.Status);
            }
        }

        private void InitializeTableDropDown()
        {
            EquipmentRows = new BindableCollection<EquipmentTableRow>
            {
                new EquipmentTableRow { Code = "EQ-1001", Name = "六轴焊接机械臂", Line = "A1 焊装线", Status = "运行中", StatusColor = "#1bcfb4" },
                new EquipmentTableRow { Code = "EQ-1002", Name = "激光视觉检测仪", Line = "A2 质检线", Status = "运行中", StatusColor = "#1bcfb4" },
                new EquipmentTableRow { Code = "EQ-1003", Name = "恒温涂装烘箱", Line = "B1 涂装线", Status = "维护中", StatusColor = "#f59e0b" },
                new EquipmentTableRow { Code = "EQ-1004", Name = "AGV 自动搬运车", Line = "C1 物流区", Status = "待机", StatusColor = "#38bdf8" },
                new EquipmentTableRow { Code = "EQ-1005", Name = "空压机主站 #2", Line = "公辅动力站", Status = "故障", StatusColor = "#fe7c96" }
            };
            SelectedEquipmentRow = EquipmentRows[0];
        }

        public string TableDropDownCode
        {
            get
            {
                return
@"<ComboBox Style=""{StaticResource select-table}""
          commons:ComboBoxAssist.DropDownWidth=""460""
          commons:ComboBoxAssist.Placeholder=""点击展开多列表格选择设备...""
          commons:ComboBoxAssist.DisplayText=""{Binding SelectedEquipmentDisplay}""
          ItemsSource=""{Binding EquipmentRows}""
          SelectedItem=""{Binding SelectedEquipmentRow, Mode=TwoWay}"">
    <commons:ComboBoxAssist.TableHeader>
        <Grid>
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width=""90"" SharedSizeGroup=""ColCode""/>
                <ColumnDefinition Width=""140"" SharedSizeGroup=""ColName""/>
                <ColumnDefinition Width=""110"" SharedSizeGroup=""ColLine""/>
                <ColumnDefinition Width=""*"" SharedSizeGroup=""ColStatus""/>
            </Grid.ColumnDefinitions>
            <TextBlock Grid.Column=""0"" Text=""设备编号"" FontWeight=""Bold""/>
            <TextBlock Grid.Column=""1"" Text=""设备名称"" FontWeight=""Bold""/>
            <TextBlock Grid.Column=""2"" Text=""所属产线"" FontWeight=""Bold""/>
            <TextBlock Grid.Column=""3"" Text=""状态"" FontWeight=""Bold""/>
        </Grid>
    </commons:ComboBoxAssist.TableHeader>
    <ComboBox.ItemTemplate>
        <DataTemplate>
            <Grid>
                <Grid.ColumnDefinitions>
                    <ColumnDefinition SharedSizeGroup=""ColCode""/>
                    <ColumnDefinition SharedSizeGroup=""ColName""/>
                    <ColumnDefinition SharedSizeGroup=""ColLine""/>
                    <ColumnDefinition SharedSizeGroup=""ColStatus""/>
                </Grid.ColumnDefinitions>
                <TextBlock Grid.Column=""0"" Text=""{Binding Code}""/>
                <TextBlock Grid.Column=""1"" Text=""{Binding Name}""/>
                <TextBlock Grid.Column=""2"" Text=""{Binding Line}""/>
                <TextBlock Grid.Column=""3"" Text=""{Binding Status}"" Foreground=""{Binding StatusColor}""/>
            </Grid>
        </DataTemplate>
    </ComboBox.ItemTemplate>
</ComboBox>";
            }
        }
        #endregion

        #region 5. 树状分层下拉框（TreeView Dropdown）
        public BindableCollection<OrgTreeNode> OrgTreeNodes { get; private set; }

        private OrgTreeNode _selectedTreeNode;
        public OrgTreeNode SelectedTreeNode
        {
            get { return _selectedTreeNode; }
            set
            {
                _selectedTreeNode = value;
                NotifyOfPropertyChange(() => SelectedTreeNode);
                NotifyOfPropertyChange(() => SelectedTreeDisplay);
            }
        }

        private bool _treeLeafOnly = false;
        public bool TreeLeafOnly
        {
            get { return _treeLeafOnly; }
            set { _treeLeafOnly = value; NotifyOfPropertyChange(() => TreeLeafOnly); }
        }

        public string SelectedTreeDisplay
        {
            get { return SelectedTreeNode != null ? SelectedTreeNode.FullPath : string.Empty; }
        }

        private void InitializeTreeDropDown()
        {
            OrgTreeNode eastBase = new OrgTreeNode
            {
                Id = "BASE-01",
                Name = "华东智能制造基地",
                FullPath = "华东智能制造基地",
                NodeType = "基地",
                IconKind = "Factory"
            };

            OrgTreeNode shop1 = new OrgTreeNode
            {
                Id = "SHOP-01",
                Name = "1号精密装配车间",
                FullPath = "华东智能制造基地 / 1号精密装配车间",
                NodeType = "车间",
                IconKind = "Domain"
            };
            shop1.Children.Add(new OrgTreeNode
            {
                Id = "ST-101",
                Name = "A线 · 机器人装配工位",
                FullPath = "华东智能制造基地 / 1号精密装配车间 / A线 · 机器人装配工位",
                NodeType = "工位",
                IconKind = "RobotIndustrial"
            });
            shop1.Children.Add(new OrgTreeNode
            {
                Id = "ST-102",
                Name = "B线 · 视觉终检工位",
                FullPath = "华东智能制造基地 / 1号精密装配车间 / B线 · 视觉终检工位",
                NodeType = "工位",
                IconKind = "EyeCheckOutline"
            });

            OrgTreeNode shop2 = new OrgTreeNode
            {
                Id = "SHOP-02",
                Name = "2号绿色能源中心",
                FullPath = "华东智能制造基地 / 2号绿色能源中心",
                NodeType = "车间",
                IconKind = "FlashOutline"
            };
            shop2.Children.Add(new OrgTreeNode
            {
                Id = "ST-201",
                Name = "光伏储能逆变站",
                FullPath = "华东智能制造基地 / 2号绿色能源中心 / 光伏储能逆变站",
                NodeType = "站点",
                IconKind = "SolarPower"
            });
            shop2.Children.Add(new OrgTreeNode
            {
                Id = "ST-202",
                Name = "冰蓄冷空调机房",
                FullPath = "华东智能制造基地 / 2号绿色能源中心 / 冰蓄冷空调机房",
                NodeType = "机房",
                IconKind = "AirConditioner"
            });

            eastBase.Children.Add(shop1);
            eastBase.Children.Add(shop2);

            OrgTreeNodes = new BindableCollection<OrgTreeNode> { eastBase };
            SelectedTreeNode = shop1.Children[0];
        }

        public string TreeDropDownCode
        {
            get
            {
                return
@"<ComboBox Style=""{StaticResource select-tree}""
          commons:ComboBoxAssist.Placeholder=""请展开树状结构选择组织/工位...""
          commons:ComboBoxAssist.DisplayText=""{Binding SelectedTreeDisplay}""
          commons:ComboBoxAssist.TreeItemsSource=""{Binding OrgTreeNodes}""
          commons:ComboBoxAssist.TreeSelectedItem=""{Binding SelectedTreeNode}""
          commons:ComboBoxAssist.TreeLeafOnly=""{Binding TreeLeafOnly}"">
    <commons:ComboBoxAssist.TreeItemTemplate>
        <HierarchicalDataTemplate ItemsSource=""{Binding Children}"">
            <StackPanel Orientation=""Horizontal"">
                <TextBlock Text=""{Binding Name}"" FontWeight=""SemiBold""/>
                <TextBlock Text=""{Binding NodeType, StringFormat= [{0}]}"" Opacity=""0.6""/>
            </StackPanel>
        </HierarchicalDataTemplate>
    </commons:ComboBoxAssist.TreeItemTemplate>
</ComboBox>";
            }
        }
        #endregion
    }
}
