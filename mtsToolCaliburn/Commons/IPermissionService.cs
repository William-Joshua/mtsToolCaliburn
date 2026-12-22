using mtsToolCaliburn.Models;
using System;
using System.Collections.Generic;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 菜单与操作权限服务抽象，供导航栏与各业务页面判断可见性/读写权限。
    /// </summary>
    public interface IPermissionService
    {
        event EventHandler PermissionsChanged;

        IReadOnlyList<string> AvailableRoles { get; }

        string CurrentRole { get; set; }

        NavigateMenusRootObject GetMenusSnapshot();

        bool CanView(string menuKey);

        bool CanRead(string menuKey);

        bool CanWrite(string menuKey);

        void SaveMenus(NavigateMenusRootObject updatedMenus);
    }
}
