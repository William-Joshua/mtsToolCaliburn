using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.ViewModels.Components;
using mtsToolCaliburn.ViewModels.Pages;
using mtsToolCaliburn.ViewModels.Templates;

namespace mtsToolCaliburn
{
    public class ShellViewModel : Conductor<Screen>, IShell
    {
        private readonly IScreenFactory _screenFactory;

        public NavigateBarViewModel NavBarItem { get; }
        public LoginUserCardViewModel LoginUserCardInfo { get; }

        public Screen MainWindow
        {
            get { return ActiveItem; }
        }

        private bool _isNavBarExpanded = true;
        public bool IsNavBarExpanded
        {
            get { return _isNavBarExpanded; }
            set
            {
                if (_isNavBarExpanded == value)
                {
                    return;
                }

                _isNavBarExpanded = value;
                NotifyOfPropertyChange(() => IsNavBarExpanded);
                NotifyOfPropertyChange(() => NavBarColumnWidth);
                NotifyOfPropertyChange(() => NavBarVisibility);
            }
        }

        public GridLength NavBarColumnWidth
        {
            get { return _isNavBarExpanded && !_isBigScreenFullScreen ? new GridLength(260) : new GridLength(0); }
        }

        public Visibility NavBarVisibility
        {
            get { return _isNavBarExpanded && !_isBigScreenFullScreen ? Visibility.Visible : Visibility.Collapsed; }
        }

        private bool _isBigScreenFullScreen;
        private WindowState _previousWindowState = WindowState.Normal;
        private WindowStyle _previousWindowStyle = WindowStyle.SingleBorderWindow;

        public bool IsBigScreenFullScreen
        {
            get { return _isBigScreenFullScreen; }
            private set
            {
                if (_isBigScreenFullScreen == value)
                {
                    return;
                }

                _isBigScreenFullScreen = value;
                NotifyOfPropertyChange(() => IsBigScreenFullScreen);
                NotifyOfPropertyChange(() => TopBarRowHeight);
                NotifyOfPropertyChange(() => TopBarVisibility);
                NotifyOfPropertyChange(() => NavBarColumnWidth);
                NotifyOfPropertyChange(() => NavBarVisibility);
            }
        }

        public GridLength TopBarRowHeight
        {
            get { return _isBigScreenFullScreen ? new GridLength(0) : new GridLength(70); }
        }

        public Visibility TopBarVisibility
        {
            get { return _isBigScreenFullScreen ? Visibility.Collapsed : Visibility.Visible; }
        }

        public void ToggleBigScreenFullScreen()
        {
            SetBigScreenFullScreen(!_isBigScreenFullScreen);
        }

        public void SetBigScreenFullScreen(bool enable)
        {
            Window mainWindow = Application.Current != null ? Application.Current.MainWindow : null;
            if (mainWindow == null || _isBigScreenFullScreen == enable)
            {
                return;
            }

            if (enable)
            {
                _previousWindowState = mainWindow.WindowState;
                _previousWindowStyle = mainWindow.WindowStyle;
                mainWindow.WindowStyle = WindowStyle.None;
                mainWindow.WindowState = WindowState.Maximized;
                IsBigScreenFullScreen = true;
            }
            else
            {
                mainWindow.WindowStyle = _previousWindowStyle;
                mainWindow.WindowState = _previousWindowState;
                IsBigScreenFullScreen = false;
            }
        }

        public void OnWindowPreviewKeyDown(KeyEventArgs e)
        {
            if (e == null)
            {
                return;
            }

            // WPF 中 F10 属于系统键，必须同时检查 Key.System + SystemKey.F10
            bool isF10 = e.Key == Key.F10 || (e.Key == Key.System && e.SystemKey == Key.F10);
            if (isF10)
            {
                ToggleBigScreenFullScreen();
                e.Handled = true;
            }
        }

        public void ToggleNavBar()
        {
            IsNavBarExpanded = !IsNavBarExpanded;
        }

        private string _menuSearchText = string.Empty;
        public string MenuSearchText
        {
            get { return _menuSearchText; }
            set
            {
                if (string.Equals(_menuSearchText, value, StringComparison.Ordinal))
                {
                    return;
                }

                _menuSearchText = value ?? string.Empty;
                NotifyOfPropertyChange(() => MenuSearchText);
                NavBarItem.FilterMenus(_menuSearchText, expandMatches: false);
            }
        }

        public void SearchMenuOnEnter(KeyEventArgs e)
        {
            if (e != null && e.Key == Key.Enter)
            {
                IsNavBarExpanded = true;
                NavBarItem.FilterMenus(_menuSearchText, expandMatches: true);
            }
        }

        public ShellViewModel(
            NavigateBarViewModel navBarItem,
            LoginUserCardViewModel loginUserCardInfo,
            IScreenFactory screenFactory)
        {
            NavBarItem = navBarItem ?? throw new ArgumentNullException(nameof(navBarItem));
            LoginUserCardInfo = loginUserCardInfo ?? throw new ArgumentNullException(nameof(loginUserCardInfo));
            _screenFactory = screenFactory ?? throw new ArgumentNullException(nameof(screenFactory));
        }

        protected override async Task OnInitializedAsync(CancellationToken cancellationToken)
        {
            await base.OnInitializedAsync(cancellationToken);
            await InitializeHomePageAsync(cancellationToken);
        }

        public async Task InitializeHomePageAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            DashboardPageViewModel homePage = _screenFactory.Create<DashboardPageViewModel>();
            if (homePage != null)
            {
                await ActivateItemAsync(homePage, cancellationToken);
            }
        }

        protected override async Task ChangeActiveItemAsync(Screen newItem, bool closePrevious, CancellationToken cancellationToken)
        {
            await base.ChangeActiveItemAsync(newItem, closePrevious, cancellationToken);
            NotifyOfPropertyChange(() => MainWindow);
        }

        public async Task Navigate2Screen(object sender)
        {
            NavigateBarItemViewModel navigateBarItemViewModel = sender as NavigateBarItemViewModel;
            if (navigateBarItemViewModel != null)
            {
                await NavigateToTargetAsync(
                    navigateBarItemViewModel.NavItemUrlPage,
                    navigateBarItemViewModel.NavPageEnableMasterTemplate,
                    navigateBarItemViewModel.NavItemNameTitle,
                    navigateBarItemViewModel.NavItemNameTitle);
                return;
            }

            NavigateSubItemMenu navigateSubItemMenu = sender as NavigateSubItemMenu;
            if (navigateSubItemMenu != null)
            {
                await NavigateToTargetAsync(
                    navigateSubItemMenu.NavSubItemUrlPage,
                    navigateSubItemMenu.NavPageEnableMasterTemplate,
                    navigateSubItemMenu.NavSubItemNameTitle,
                    navigateSubItemMenu.NavParentGroupName);
            }
        }

        private async Task NavigateToTargetAsync(string pageUrl, bool enableMasterTemplate, string pageTitle, string groupName)
        {
            if (string.IsNullOrWhiteSpace(pageUrl))
            {
                return;
            }

            if (!enableMasterTemplate)
            {
                Screen screen = _screenFactory.CreateByPageUrl(pageUrl);
                if (screen != null)
                {
                    await ActivateItemAsync(screen, CancellationToken.None);
                }
                return;
            }

            PurpleGenericTemplateViewModel templateViewModel = _screenFactory.Create<PurpleGenericTemplateViewModel>();
            if (templateViewModel == null)
            {
                return;
            }

            templateViewModel.NavPageTitle = pageTitle;
            templateViewModel.NavTabGroupName = groupName;
            templateViewModel.NavPageUrlPage = pageUrl;
            await ActivateItemAsync(templateViewModel, CancellationToken.None);
        }

        public void PowerOff()
        {
            Application.Current.Shutdown();
        }

        /// <summary>
        /// 返回页面顶部：复位主内容区及子页面内所有滚动容器到顶部。
        /// </summary>
        public void ScrollToTop()
        {
            FrameworkElement view = GetView() as FrameworkElement;
            if (view == null)
            {
                return;
            }

            ScrollViewer mainScrollViewer = view.FindName("MainScrollViewer") as ScrollViewer;
            if (mainScrollViewer != null)
            {
                mainScrollViewer.ScrollToTop();
                ResetInnerScrollViewers(mainScrollViewer);
            }
        }

        private static void ResetInnerScrollViewers(DependencyObject parent)
        {
            int count = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < count; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                ScrollViewer sv = child as ScrollViewer;
                if (sv != null)
                {
                    sv.ScrollToTop();
                }

                ResetInnerScrollViewers(child);
            }
        }

        #region 主窗体缩放
        public void WindowFullScreen()
        {
            if (_fullScreenState != ScreenState.Max)
            {
                Application.Current.MainWindow.WindowState = WindowState.Maximized;
                _fullScreenState = ScreenState.Max;
            }
            else
            {
                Application.Current.MainWindow.WindowState = WindowState.Normal;
                _fullScreenState = ScreenState.Normal;
            }
        }

        public void WindowMinimizeScreen()
        {
            Application.Current.MainWindow.WindowState = WindowState.Minimized;
        }

        private ScreenState _fullScreenState = ScreenState.Normal;
        public ScreenState FullScreenState
        {
            get { return _fullScreenState; }
            set { _fullScreenState = value; }
        }

        public enum ScreenState
        {
            Max,
            Normal
        }
        #endregion
    }
}
