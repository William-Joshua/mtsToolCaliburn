using Newtonsoft.Json;
using System.Collections.Generic;

namespace mtsToolCaliburn.Models
{
    /// <summary>
    /// SCADA 组态元件库 JSON 根对象（对应 Resources/scadaPalette.json）。
    /// 扩展元件属性时只需在此 Model 与 JSON 中新增字段，无需修改 ViewModel 结构。
    /// </summary>
    public class ScadaPaletteRootObject
    {
        [JsonProperty("version")]
        public string Version { get; set; } = "1.0";

        [JsonProperty("components")]
        public List<ScadaPaletteItemModel> Components { get; set; } = new List<ScadaPaletteItemModel>();

        [JsonProperty("defaultLayout")]
        public List<ScadaInitialPlacementModel> DefaultLayout { get; set; } = new List<ScadaInitialPlacementModel>();
    }

    /// <summary>
    /// 单个 SCADA 工业元件元数据定义：
    /// 支持内置特种外形（Tank/Pump/Valve/Sensor/PLC/Alarm）或任意自定义 SVG/WPF PathData（ShapeTemplate = "CustomPath"）。
    /// </summary>
    public class ScadaPaletteItemModel
    {
        [JsonProperty("kind")]
        public string Kind { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; } = "通用设备";

        [JsonProperty("shapeLabel")]
        public string ShapeLabel { get; set; } = "自定义异形";

        [JsonProperty("shapeTemplate")]
        public string ShapeTemplate { get; set; } = "CustomPath";

        /// <summary>
        /// 标准 SVG / WPF Path 几何路径字符串，当 ShapeTemplate 为 CustomPath 时直接用于绘制异形外框。
        /// </summary>
        [JsonProperty("pathData")]
        public string PathData { get; set; } = "M 12,0 L 108,0 L 120,12 L 120,76 L 108,88 L 12,88 L 0,76 L 0,12 Z";

        [JsonProperty("iconKind")]
        public string IconKind { get; set; } = "CubeOutline";

        [JsonProperty("accentHex")]
        public string AccentHex { get; set; } = "#00e5ff";

        [JsonProperty("defaultValue")]
        public string DefaultValue { get; set; } = "0";

        [JsonProperty("unit")]
        public string Unit { get; set; } = string.Empty;

        [JsonProperty("width")]
        public double Width { get; set; } = 136;

        [JsonProperty("height")]
        public double Height { get; set; } = 116;

        /// <summary>
        /// 可扩展自定义属性键值对（如通信协议、点位地址、额定功率等），在 JSON 中自由追加即可展示。
        /// </summary>
        [JsonProperty("extraProperties")]
        public Dictionary<string, string> ExtraProperties { get; set; } = new Dictionary<string, string>();
    }

    /// <summary>
    /// 画布初始化默认摆放位置定义。
    /// </summary>
    public class ScadaInitialPlacementModel
    {
        [JsonProperty("kind")]
        public string Kind { get; set; }

        [JsonProperty("x")]
        public double X { get; set; }

        [JsonProperty("y")]
        public double Y { get; set; }
    }
}
