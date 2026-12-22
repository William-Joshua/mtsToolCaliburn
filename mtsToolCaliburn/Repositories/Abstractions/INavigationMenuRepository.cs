using mtsToolCaliburn.Models;

namespace mtsToolCaliburn.Repositories.Abstractions
{
    /// <summary>
    /// 导航菜单数据仓储接口，可由本地 JSON、数据库或后端权限接口提供实现。
    /// </summary>
    public interface INavigationMenuRepository
    {
        NavigateMenusRootObject LoadMenus();

        void SaveMenus(NavigateMenusRootObject menus);
    }
}
