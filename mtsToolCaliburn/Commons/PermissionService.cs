using mtsToolCaliburn.Models;
using mtsToolCaliburn.Repositories.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 基于 INavigationMenuRepository 的权限服务实现（后续接 WebAPI/RBAC 时替换仓储即可）。
    /// </summary>
    public class PermissionService : IPermissionService
    {
        private readonly INavigationMenuRepository _menuRepository;
        private NavigateMenusRootObject _menus;
        private readonly Dictionary<string, MenuPermissionRule> _rules =
            new Dictionary<string, MenuPermissionRule>(StringComparer.OrdinalIgnoreCase);

        public event EventHandler PermissionsChanged;

        public IReadOnlyList<string> AvailableRoles { get; } = new List<string>
        {
            "Admin",
            "Operator",
            "Viewer"
        }.AsReadOnly();

        private string _currentRole = "Admin";
        public string CurrentRole
        {
            get { return _currentRole; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || string.Equals(_currentRole, value, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                _currentRole = value;
                RaisePermissionsChanged();
            }
        }

        public PermissionService(INavigationMenuRepository menuRepository)
        {
            _menuRepository = menuRepository ?? throw new ArgumentNullException(nameof(menuRepository));
            ReloadFromRepository();
        }

        public NavigateMenusRootObject GetMenusSnapshot()
        {
            return _menuRepository.LoadMenus();
        }

        public bool CanView(string menuKey)
        {
            // 始终保留权限管理页入口，避免误操作把自己锁在外面
            if (string.Equals(menuKey, "permission_form", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            MenuPermissionRule rule = FindRule(menuKey);
            if (rule == null)
            {
                return true;
            }

            return rule.Visible && rule.CanRead && IsRoleAllowed(rule.Roles);
        }

        public bool CanRead(string menuKey)
        {
            MenuPermissionRule rule = FindRule(menuKey);
            return rule == null || (rule.CanRead && IsRoleAllowed(rule.Roles));
        }

        public bool CanWrite(string menuKey)
        {
            MenuPermissionRule rule = FindRule(menuKey);
            return rule == null || (rule.CanWrite && IsRoleAllowed(rule.Roles));
        }

        public void SaveMenus(NavigateMenusRootObject updatedMenus)
        {
            if (updatedMenus == null)
            {
                throw new ArgumentNullException(nameof(updatedMenus));
            }

            _menuRepository.SaveMenus(updatedMenus);
            _menus = updatedMenus;
            RebuildRules();
            RaisePermissionsChanged();
        }

        private void ReloadFromRepository()
        {
            _menus = _menuRepository.LoadMenus() ?? new NavigateMenusRootObject();
            RebuildRules();
        }

        private void RebuildRules()
        {
            _rules.Clear();
            if (_menus == null || _menus.menus == null || _menus.menus.menu == null)
            {
                return;
            }

            foreach (NavigateMenuItem item in _menus.menus.menu)
            {
                if (!string.IsNullOrWhiteSpace(item.name))
                {
                    _rules[item.name] = new MenuPermissionRule(item.visible, item.canRead, item.canWrite, item.roles);
                }

                if (item.submenus != null && item.submenus.submenu != null)
                {
                    foreach (NavigateSubMenuItem sub in item.submenus.submenu)
                    {
                        if (!string.IsNullOrWhiteSpace(sub.name))
                        {
                            _rules[sub.name] = new MenuPermissionRule(sub.visible, sub.canRead, sub.canWrite, sub.roles);
                        }
                    }
                }
            }
        }

        private MenuPermissionRule FindRule(string menuKey)
        {
            if (string.IsNullOrWhiteSpace(menuKey))
            {
                return null;
            }

            MenuPermissionRule rule;
            return _rules.TryGetValue(menuKey, out rule) ? rule : null;
        }

        private bool IsRoleAllowed(List<string> allowedRoles)
        {
            // 未配置角色限制时默认所有角色可见
            if (allowedRoles == null || allowedRoles.Count == 0)
            {
                return true;
            }

            return allowedRoles.Any(r => string.Equals(r, _currentRole, StringComparison.OrdinalIgnoreCase));
        }

        private void RaisePermissionsChanged()
        {
            EventHandler handler = PermissionsChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private sealed class MenuPermissionRule
        {
            public bool Visible { get; }
            public bool CanRead { get; }
            public bool CanWrite { get; }
            public List<string> Roles { get; }

            public MenuPermissionRule(bool visible, bool canRead, bool canWrite, List<string> roles)
            {
                Visible = visible;
                CanRead = canRead;
                CanWrite = canWrite;
                Roles = roles ?? new List<string>();
            }
        }
    }
}
