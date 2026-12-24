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
        private readonly IThemeService _themeService;

        public NavigateBarViewModel NavBarItem { get; }
        public LoginUserCardViewModel LoginUserCardInfo { get; }
        public IToastService ToastService { get; }
        public ILoadingService LoadingService { get; }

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
                if (NavBarItem != null)
                {
                    NavBarItem.IsExpanded = value;
                }
                NotifyOfPropertyChange(() => IsNavBarExpanded);
                NotifyOfPropertyChange(() => NavBarColumnWidth);
                NotifyOfPropertyChange(() => NavBarVisibility);
                NotifyOfPropertyChange(() => FullLogoVisibility);
                NotifyOfPropertyChange(() => MiniLogoVisibility);
            }
        }

        public GridLength NavBarColumnWidth
        {
            get
            {
                if (IsChromeHidden) return new GridLength(0);
                return _isNavBarExpanded ? new GridLength(260) : new GridLength(68);
            }
        }

        public Visibility NavBarVisibility
        {
            get { return !IsChromeHidden ? Visibility.Visible : Visibility.Collapsed; }
        }

        public Visibility FullLogoVisibility
        {
            get { return _isNavBarExpanded && !IsChromeHidden ? Visibility.Visible : Visibility.Collapsed; }
        }

        public Visibility MiniLogoVisibility
        {
            get { return !_isNavBarExpanded && !IsChromeHidden ? Visibility.Visible : Visibility.Collapsed; }
        }

        private bool _isStandalonePageMode;
        private bool _isBigScreenFullScreen;
        private WindowState _previousWindowState = WindowState.Normal;
        private WindowStyle _previousWindowStyle = WindowStyle.SingleBorderWindow;

        public bool IsChromeHidden
        {
            get { return _isBigScreenFullScreen || _isStandalonePageMode; }
        }

        public bool IsStandalonePageMode
        {
            get { return _isStandalonePageMode; }
            private set
            {
                if (_isStandalonePageMode == value)
                {
                    return;
                }
                _isStandalonePageMode = value;
                NotifyOfPropertyChange(() => IsStandalonePageMode);
                NotifyOfPropertyChange(() => IsChromeHidden);
                NotifyOfPropertyChange(() => TopBarRowHeight);
                NotifyOfPropertyChange(() => TopBarVisibility);
                NotifyOfPropertyChange(() => NavBarColumnWidth);
                NotifyOfPropertyChange(() => NavBarVisibility);
            }
        }

        public void SetStandalonePageMode(bool enable)
        {
            IsStandalonePageMode = enable;
        }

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
                NotifyOfPropertyChange(() => IsChromeHidden);
                NotifyOfPropertyChange(() => TopBarRowHeight);
                NotifyOfPropertyChange(() => TopBarVisibility);
                NotifyOfPropertyChange(() => NavBarColumnWidth);
                NotifyOfPropertyChange(() => NavBarVisibility);
            }
        }

        public GridLength TopBarRowHeight
        {
            get { return IsChromeHidden ? new GridLength(0) : new GridLength(70); }
        }

        public Visibility TopBarVisibility
        {
            get { return IsChromeHidden ? Visibility.Collapsed : Visibility.Visible; }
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
            IScreenFactory screenFactory,
            IThemeService themeService,
            IToastService toastService,
            ILoadingService loadingService)
        {
            NavBarItem = navBarItem ?? throw new ArgumentNullException(nameof(navBarItem));
            LoginUserCardInfo = loginUserCardInfo ?? throw new ArgumentNullException(nameof(loginUserCardInfo));
            _screenFactory = screenFactory ?? throw new ArgumentNullException(nameof(screenFactory));
            _themeService = themeService ?? throw new ArgumentNullException(nameof(themeService));
            ToastService = toastService ?? throw new ArgumentNullException(nameof(toastService));
            LoadingService = loadingService ?? throw new ArgumentNullException(nameof(loadingService));
        }

        public bool IsIndustrialTheme
        {
            get { return _themeService.CurrentTheme == AppThemeKind.Industrial; }
        }

        public string ThemeToggleText
        {
            get
            {
                switch (_themeService.CurrentTheme)
                {
                    case AppThemeKind.MetroBlue: return "蓝白 Metro · 切工业风";
                    case AppThemeKind.Industrial: return "工业风 · 切 Purple";
                    default: return "Purple · 切蓝白 Metro";
                }
            }
        }

        public void ToggleTheme()
        {
            _themeService.ToggleTheme();
            NotifyOfPropertyChange(() => IsIndustrialTheme);
            NotifyOfPropertyChange(() => ThemeToggleText);
        }

        private int _bellDemoIndex;

        /// <summary>
        /// 顶栏铃铛图标点击：在右下角弹出自定义交互式 Toast 演示通知。
        /// </summary>
        public void ShowBellNotification()
        {
            ToastService.Position = ToastPosition.BottomRight;

            int index = _bellDemoIndex++ % 3;
            if (index == 0)
            {
                ToastService.Show(
                    "您有 3 条未读系统消息：1 号车间 PLC 节点巡检已全部通过。",
                    "系统消息提醒",
                    ToastType.Accent,
                    ToastStyleVariant.Actionable,
                    5000,
                    "查看演示",
                    () =>
                    {
                        var _ = NavigateToTargetAsync("Pages.ToastPageViewModel", true, "Toast", "Basic UI Elements");
                    });
            }
            else if (index == 1)
            {
                ToastService.Show(
                    "2 号绿色能源中心光伏逆变站发电效率提升至 96.8%。",
                    "运行态推送",
                    ToastType.Success,
                    ToastStyleVariant.Actionable,
                    5000,
                    "标为已读",
                    () => ToastService.Show("已标记为已读", null, ToastType.Success, ToastStyleVariant.CompactPill, 2000));
            }
            else
            {
                ToastService.Show(
                    "边缘网关 GW-MQTT-02 延迟达到 185ms，建议检查网络链路。",
                    "链路延迟预警",
                    ToastType.Warning,
                    ToastStyleVariant.Actionable,
                    5500,
                    "知道了",
                    () => ToastService.Show("已忽略本次预警", null, ToastType.Info, ToastStyleVariant.CompactPill, 2000));
            }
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
                NavBarItem.SetActiveByPageUrl("Pages.DashboardPageViewModel");
            }
        }

        /// <summary>
        /// 导航栏处于收起（仅 ICON）状态时，点击任意图标：自动展开导航栏，若有子菜单则同步展开子菜单，否则直接跳转到对应页面。
        /// </summary>
        public async Task ExpandAndSelectIcon(NavigateBarItemViewModel item)
        {
            if (item == null)
            {
                return;
            }

            IsNavBarExpanded = true;

            if (item.HasSubMenus)
            {
                item.ExpandSubMenu();
            }
            else if (!string.IsNullOrWhiteSpace(item.NavItemUrlPage))
            {
                await NavigateToTargetAsync(
                    item.NavItemUrlPage,
                    item.NavPageEnableMasterTemplate,
                    item.NavItemNameTitle,
                    item.NavItemNameTitle);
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
                if (navigateBarItemViewModel.HasSubMenus && string.IsNullOrWhiteSpace(navigateBarItemViewModel.NavItemUrlPage))
                {
                    navigateBarItemViewModel.VisibleSubMenuItems();
                    return;
                }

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

            NavBarItem.SetActiveByPageUrl(pageUrl);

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

        #region 主窗体缩放与拖拽
        public void DragWindow(object sender, MouseButtonEventArgs e)
        {
            if (e == null || e.Handled || e.ChangedButton != MouseButton.Left)
            {
                return;
            }

            // 注意：必须用 sender（顶栏 Grid 本身）作为 stopAt，不能用 e.Source（e.Source 是被点中的子元素）
            DependencyObject topBar = sender as DependencyObject;
            if (e.OriginalSource is DependencyObject src && IsInsideInteractiveControl(src, topBar))
            {
                return;
            }

            if (e.ClickCount == 2)
            {
                WindowFullScreen();
                return;
            }

            Window mainWindow = Application.Current != null ? Application.Current.MainWindow : null;
            if (mainWindow != null && e.LeftButton == MouseButtonState.Pressed)
            {
                if (mainWindow.WindowState == WindowState.Maximized)
                {
                    mainWindow.WindowState = WindowState.Normal;
                    _fullScreenState = ScreenState.Normal;
                }
                mainWindow.DragMove();
            }
        }

        private static bool IsInsideInteractiveControl(DependencyObject current, DependencyObject stopAt)
        {
            while (current != null)
            {
                if (ReferenceEquals(current, stopAt))
                {
                    // 沿视觉树正常回到顶栏本身，且途中未命中任何交互控件 -> 允许拖拽
                    return false;
                }

                if (current is System.Windows.Controls.Primitives.ButtonBase
                    || current is TextBox
                    || current is ComboBox
                    || current is System.Windows.Controls.Primitives.Popup
                    || !string.IsNullOrEmpty(Message.GetAttach(current)))
                {
                    return true;
                }

                current = current is Visual || current is System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(current)
                    : LogicalTreeHelper.GetParent(current);
            }

            // 未能在视觉树中回到顶栏本身（如点击来自 Popup 浮层经逻辑树冒泡），禁止触发窗体拖拽
            return true;
        }

        public void WindowFullScreen()
        {
            Window mainWindow = Application.Current != null ? Application.Current.MainWindow : null;
            if (mainWindow == null)
            {
                return;
            }

            if (mainWindow.WindowState != WindowState.Maximized)
            {
                mainWindow.WindowState = WindowState.Maximized;
                _fullScreenState = ScreenState.Max;
            }
            else
            {
                mainWindow.WindowState = WindowState.Normal;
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
