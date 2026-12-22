using Caliburn.Micro;
using MahApps.Metro.IconPacks;
using mtsToolCaliburn.Models;
using System;
using System.Collections.Generic;
using System.Windows;

namespace mtsToolCaliburn.ViewModels.Components
{
    public class NavigateBarItemViewModel : PropertyChangedBase
    {
        public string NavItemKey { get; set; }
        public string NavItemNameTitle { get; set; }
        public Visibility SubItemArrowVisibility { get; set; }
        public PackIconMaterialKind NavItemIconKind { get; set; }
        public string NavItemUrlPage { get; set; } = string.Empty; // 转换为Pages
        public Boolean NavPageEnableMasterTemplate { get; set; }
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

        public PackIconMaterialKind _subItemArrowKind = PackIconMaterialKind.ChevronLeft;
        public PackIconMaterialKind SubItemArrowKind
        {
            get { return _subItemArrowKind; }
            set
            {
                _subItemArrowKind = value;
                NotifyOfPropertyChange(() => SubItemArrowKind);
            }
        }

        public Visibility _subItemVisibility = Visibility.Collapsed;
        public Visibility SubItemVisibility
        {
            get { return _subItemVisibility; }
            set
            {
                _subItemVisibility = value;
                NotifyOfPropertyChange(() => SubItemVisibility);
            }
        }

        public int _subItemArrowKindSize = 6;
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
        public string NavSubItemUrlPage { get; set; } = string.Empty; // 转换为Pages
        public Boolean NavPageEnableMasterTemplate { get; set; }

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
