using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.Projections;
using System;

namespace mtsToolCaliburn.Commons.Charts
{
    /// <summary>
    /// 高德地图矢量瓦片提供器（XYZ 瓦片，无需 Key，仅用于开发测试）。
    /// </summary>
    public class AmapVectorProvider : GMapProvider
    {
        public static readonly AmapVectorProvider Instance = new AmapVectorProvider();

        private readonly Guid _id = new Guid("7E6D5A11-4B2C-4F9A-9E12-8A01B2C3D401");
        private readonly string _name = "AmapVector";

        public override Guid Id { get { return _id; } }
        public override string Name { get { return _name; } }
        public override PureProjection Projection { get { return MercatorProjection.Instance; } }

        private GMapProvider[] _overlays;
        public override GMapProvider[] Overlays
        {
            get
            {
                if (_overlays == null)
                {
                    _overlays = new GMapProvider[] { this };
                }
                return _overlays;
            }
        }

        private AmapVectorProvider()
        {
            MaxZoom = 18;
            MinZoom = 3;
        }

        public override PureImage GetTileImage(GPoint pos, int zoom)
        {
            int server = ((int)(pos.X + pos.Y) & 3) + 1;
            string url = string.Format(
                "https://webrd0{0}.is.autonavi.com/appmaptile?lang=zh_cn&size=1&scale=1&style=8&x={1}&y={2}&z={3}",
                server, pos.X, pos.Y, zoom);
            return GetTileImageUsingHttp(url);
        }
    }

    /// <summary>
    /// 高德地图卫星影像瓦片提供器（XYZ 瓦片，无需 Key，仅用于开发测试）。
    /// </summary>
    public class AmapSatelliteProvider : GMapProvider
    {
        public static readonly AmapSatelliteProvider Instance = new AmapSatelliteProvider();

        private readonly Guid _id = new Guid("7E6D5A11-4B2C-4F9A-9E12-8A01B2C3D402");
        private readonly string _name = "AmapSatellite";

        public override Guid Id { get { return _id; } }
        public override string Name { get { return _name; } }
        public override PureProjection Projection { get { return MercatorProjection.Instance; } }

        private GMapProvider[] _overlays;
        public override GMapProvider[] Overlays
        {
            get
            {
                if (_overlays == null)
                {
                    _overlays = new GMapProvider[] { this };
                }
                return _overlays;
            }
        }

        private AmapSatelliteProvider()
        {
            MaxZoom = 18;
            MinZoom = 3;
        }

        public override PureImage GetTileImage(GPoint pos, int zoom)
        {
            int server = ((int)(pos.X + pos.Y) & 3) + 1;
            string url = string.Format(
                "https://webst0{0}.is.autonavi.com/appmaptile?style=6&x={1}&y={2}&z={3}",
                server, pos.X, pos.Y, zoom);
            return GetTileImageUsingHttp(url);
        }
    }
}
