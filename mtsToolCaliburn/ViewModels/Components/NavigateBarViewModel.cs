using Caliburn.Micro;
using MahApps.Metro.IconPacks;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Models;
using mtsToolCaliburn.Repositories.Abstractions;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;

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
        /// 展开或折叠一级菜单下的子菜单。
        /// </summary>
        public void ToggleSubMenu(NavigateBarItemViewModel item, MouseButtonEventArgs e)
        {
            if (item == null)
            {
                return;
            }

            item.VisibleSubMenuItems();
            if (e != null)
            {
                e.Handled = true;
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

    public class NavigateBarItemViewModel : PropertyChangedBase
    {
        public string NavItemKey { get; set; }
        public string NavItemNameTitle { get; set; }
        public Visibility SubItemArrowVisibility { get; set; }
        public PackIconMaterialKind NavItemIconKind { get; set; }
        public string NavItemUrlPage { get; set; } = string.Empty;
        public bool NavPageEnableMasterTemplate { get; set; }
        public List<NavigateSubItemMenu> NavigateSubMenuItems { get; set; }

        private bool _isVisible = true;
        public bool IsVisible
        {
            get { return _isVisible; }
            set
            {
                if (_isVisible == value)
                {
                    return;
                }

                _isVisible = value;
                NotifyOfPropertyChange(() => IsVisible);
                NotifyOfPropertyChange(() => ItemVisibility);
            }
        }

        public Visibility ItemVisibility
        {
            get { return _isVisible ? Visibility.Visible : Visibility.Collapsed; }
        }

        private PackIconMaterialKind _subItemArrowKind = PackIconMaterialKind.ChevronLeft;
        public PackIconMaterialKind SubItemArrowKind
        {
            get { return _subItemArrowKind; }
            set
            {
                _subItemArrowKind = value;
                NotifyOfPropertyChange(() => SubItemArrowKind);
            }
        }

        private Visibility _subItemVisibility = Visibility.Collapsed;
        public Visibility SubItemVisibility
        {
            get { return _subItemVisibility; }
            set
            {
                _subItemVisibility = value;
                NotifyOfPropertyChange(() => SubItemVisibility);
            }
        }

        private int _subItemArrowKindSize = 6;
        public int SubItemArrowKindSize
        {
            get { return _subItemArrowKindSize; }
            set
            {
                _subItemArrowKindSize = value;
                NotifyOfPropertyChange(() => SubItemArrowKindSize);
            }
        }

        public NavigateBarItemViewModel(NavigateMenuItem navigateMenuItem)
        {
            NavItemKey = navigateMenuItem.name;
            NavItemNameTitle = navigateMenuItem.title;
            SubItemArrowVisibility = navigateMenuItem.subArrow == true ? Visibility.Visible : Visibility.Collapsed;
            NavItemIconKind = navigateMenuItem.iconType;
            NavItemUrlPage = navigateMenuItem.url;
            NavPageEnableMasterTemplate = navigateMenuItem.master;

            if (navigateMenuItem.subArrow == true)
            {
                NavigateSubMenuItems = new List<NavigateSubItemMenu>();
                foreach (NavigateSubMenuItem navigateSubMenuItem in navigateMenuItem.submenus.submenu)
                {
                    NavigateSubMenuItems.Add(new NavigateSubItemMenu(navigateMenuItem, navigateSubMenuItem));
                }
            }
        }

        public void VisibleSubMenuItems()
        {
            if (SubItemArrowKind == PackIconMaterialKind.ChevronLeft)
            {
                ExpandSubMenu();
            }
            else
            {
                CollapseSubMenu();
            }
        }

        public void ExpandSubMenu()
        {
            if (NavigateSubMenuItems == null || NavigateSubMenuItems.Count == 0)
            {
                return;
            }

            SubItemArrowKind = PackIconMaterialKind.ChevronDown;
            SubItemArrowKindSize = 10;
            SubItemVisibility = Visibility.Visible;
        }

        public void CollapseSubMenu()
        {
            SubItemArrowKind = PackIconMaterialKind.ChevronLeft;
            SubItemArrowKindSize = 6;
            SubItemVisibility = Visibility.Collapsed;
        }
    }

    public class NavigateSubItemMenu : PropertyChangedBase
    {
        public string NavSubItemKey { get; set; }
        public string NavSubItemNameTitle { get; set; }
        public string NavParentGroupName { get; set; }
        public string NavSubItemUrlPage { get; set; } = string.Empty;
        public bool NavPageEnableMasterTemplate { get; set; }

        private bool _isVisible = true;
        public bool IsVisible
        {
            get { return _isVisible; }
            set
            {
                if (_isVisible == value)
                {
                    return;
                }

                _isVisible = value;
                NotifyOfPropertyChange(() => IsVisible);
                NotifyOfPropertyChange(() => ItemVisibility);
            }
        }

        public Visibility ItemVisibility
        {
            get { return _isVisible ? Visibility.Visible : Visibility.Collapsed; }
        }

        public NavigateSubItemMenu(NavigateMenuItem navigateMenuItem, NavigateSubMenuItem navigateSubMenuItem)
        {
            NavSubItemKey = navigateSubMenuItem.name;
            NavSubItemNameTitle = navigateSubMenuItem.title;
            NavParentGroupName = navigateMenuItem.title;
            NavSubItemUrlPage = navigateSubMenuItem.url;
            NavPageEnableMasterTemplate = navigateSubMenuItem.master;
        }
    }
}
