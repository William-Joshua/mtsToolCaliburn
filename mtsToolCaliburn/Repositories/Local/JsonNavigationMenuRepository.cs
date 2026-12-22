using mtsToolCaliburn.Models;
using mtsToolCaliburn.Repositories.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.IO;
using System.Text;

namespace mtsToolCaliburn.Repositories.Local
{
    /// <summary>
    /// 从本地 Resources/navMenuItems.json 加载与持久化导航菜单及权限配置的默认实现。
    /// </summary>
    public class JsonNavigationMenuRepository : INavigationMenuRepository
    {
        private readonly string _menuFilePath;

        public JsonNavigationMenuRepository()
            : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "navMenuItems.json"))
        {
        }

        internal JsonNavigationMenuRepository(string menuFilePath)
        {
            _menuFilePath = menuFilePath;
        }

        public NavigateMenusRootObject LoadMenus()
        {
            if (!File.Exists(_menuFilePath))
            {
                return new NavigateMenusRootObject();
            }

            using (StreamReader reader = new StreamReader(_menuFilePath, Encoding.UTF8))
            {
                JsonSerializer serializer = new JsonSerializer();
                NavigateMenusRootObject result = (NavigateMenusRootObject)serializer.Deserialize(reader, typeof(NavigateMenusRootObject));
                return result ?? new NavigateMenusRootObject();
            }
        }

        public void SaveMenus(NavigateMenusRootObject menus)
        {
            if (menus == null)
            {
                throw new ArgumentNullException(nameof(menus));
            }

            string dir = Path.GetDirectoryName(_menuFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                NullValueHandling = NullValueHandling.Ignore
            };
            settings.Converters.Add(new StringEnumConverter());

            string json = JsonConvert.SerializeObject(menus, settings);
            File.WriteAllText(_menuFilePath, json, Encoding.UTF8);
        }
    }
}
