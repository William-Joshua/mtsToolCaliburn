using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Models;
using mtsToolCaliburn.Repositories.Abstractions;
using System;
using System.Collections.Generic;

namespace mtsToolCaliburn.ViewModels.Components
{
    public class NavigateBarViewModel : PropertyChangedBase
    {
        private readonly INavigationMenuRepository _navigationMenuRepository;
        private readonly IPermissionService _permissionService;
        private string _lastSearchKeyword = string.Empty;

        public UserBusinessCardViewModel UserBussinessCard { get; }

        public List<NavigateBarItemViewModel> NavBarItems { get; set; } = new List<NavigateBarItemViewModel>();

        public NavigateBarViewModel(
            INavigationMenuRepository navigationMenuRepository,
            UserBusinessCardViewModel userBusinessCard,
            IPermissionService permissionService)
        {
            _navigationMenuRepository = navigationMenuRepository ?? throw new ArgumentNullException(nameof(navigationMenuRepository));
            UserBussinessCard = userBusinessCard ?? throw new ArgumentNullException(nameof(userBusinessCard));
            _permissionService = permissionService ?? throw new ArgumentNullException(nameof(permissionService));

            _permissionService.PermissionsChanged += OnPermissionsChanged;
            LoadNavigationMenus();
            ApplyPermissionsAndFilter(_lastSearchKeyword, expandMatches: false);
        }

        private void OnPermissionsChanged(object sender, EventArgs e)
        {
            ApplyPermissionsAndFilter(_lastSearchKeyword, expandMatches: false);
        }

        private void LoadNavigationMenus()
        {
            NavigateMenusRootObject navigateMenus = _navigationMenuRepository.LoadMenus();
            if (navigateMenus == null || navigateMenus.menus == null || navigateMenus.menus.menu == null)
            {
                return;
            }

            foreach (NavigateMenuItem navigateMenu in navigateMenus.menus.menu)
            {
                NavBarItems.Add(new NavigateBarItemViewModel(navigateMenu));
            }
        }

        /// <summary>
        /// 按权限与搜索关键词同时过滤导航菜单；若子菜单命中且 expandMatches 为 true，则自动展开对应父菜单。
        /// </summary>
        public void FilterMenus(string keyword, bool expandMatches = false)
        {
            _lastSearchKeyword = keyword ?? string.Empty;
            ApplyPermissionsAndFilter(_lastSearchKeyword, expandMatches);
        }

        private void ApplyPermissionsAndFilter(string keyword, bool expandMatches)
        {
            string trimmed = keyword != null ? keyword.Trim() : string.Empty;
            bool hasKeyword = !string.IsNullOrEmpty(trimmed);

            foreach (NavigateBarItemViewModel item in NavBarItems)
            {
                bool parentAllowed = _permissionService.CanView(item.NavItemKey);
                bool parentMatched = !hasKeyword || (item.NavItemNameTitle != null
                    && item.NavItemNameTitle.IndexOf(trimmed, StringComparison.OrdinalIgnoreCase) >= 0);

                bool anySubVisible = false;
                bool anySubKeywordMatched = false;

                if (item.NavigateSubMenuItems != null && item.NavigateSubMenuItems.Count > 0)
                {
                    foreach (NavigateSubItemMenu sub in item.NavigateSubMenuItems)
                    {
                        bool subAllowed = _permissionService.CanView(sub.NavSubItemKey);
                        bool subMatched = !hasKeyword || (sub.NavSubItemNameTitle != null
                            && sub.NavSubItemNameTitle.IndexOf(trimmed, StringComparison.OrdinalIgnoreCase) >= 0);

                        bool visible = parentAllowed && subAllowed && (parentMatched || subMatched);
                        sub.IsVisible = visible;

                        if (visible)
                        {
                            anySubVisible = true;
                        }
                        if (hasKeyword && subAllowed && subMatched)
                        {
                            anySubKeywordMatched = true;
                        }
                    }

                    // 有子菜单的分组：只要至少有一个可见子菜单就保留显示
                    item.IsVisible = anySubVisible;
                }
                else
                {
                    item.IsVisible = parentAllowed && parentMatched;
                }

                if (expandMatches && hasKeyword && item.IsVisible && (anySubKeywordMatched || parentMatched)
                    && item.NavigateSubMenuItems != null && item.NavigateSubMenuItems.Count > 0)
                {
                    item.ExpandSubMenu();
                }
            }
        }
    }
}
