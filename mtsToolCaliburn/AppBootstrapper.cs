using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Commons.Config;
using mtsToolCaliburn.Commons.Logging;
using mtsToolCaliburn.Models;
using mtsToolCaliburn.Repositories.Abstractions;
using mtsToolCaliburn.Repositories.Api;
using mtsToolCaliburn.Repositories.Local;
using mtsToolCaliburn.Repositories.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace mtsToolCaliburn
{
    public class AppBootstrapper : BootstrapperBase
    {
        private SimpleContainer _container;

        public AppBootstrapper()
        {
            Initialize();
        }

        protected override void Configure()
        {
            // .NET Framework 4.6.2 默认不启用 TLS 1.2，必须显式开启以确保 HTTPS WebAPI 与高德地图瓦片正常访问
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            _container = new SimpleContainer();

            ConfigureCoreServices();
            ConfigureRepositories();
            ConfigureViewModels();

            AppDomain.CurrentDomain.UnhandledException += OnAppDomainUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        }

        private void ConfigureCoreServices()
        {
            _container.Instance(_container);
            _container.Singleton<IWindowManager, WindowManager>();
            _container.Singleton<IEventAggregator, EventAggregator>();
            _container.Singleton<ILogService, RollingFileLogService>();
            _container.Singleton<IConfigService, JsonConfigService>();
            _container.Singleton<IScreenFactory, ScreenFactory>();
            _container.Singleton<IDialogService, MahAppsDialogService>();
            _container.Singleton<IPermissionService, PermissionService>();
            _container.Singleton<IThemeService, ThemeService>();
            _container.Singleton<IToastService, ToastService>();
            _container.Singleton<ILoadingService, LoadingService>();
        }

        private void ConfigureRepositories()
        {
            // WebAPI / MQ 基础设施抽象（后续对接真实服务时替换此处注册即可）
            _container.Singleton<IApiClient, RestApiClient>();
            _container.Singleton<IMessageQueueClient, InMemoryMessageQueueClient>();

            // 业务数据仓储
            _container.Singleton<INavigationMenuRepository, JsonNavigationMenuRepository>();
            _container.Singleton<IDataTableRepository, MockDataTableRepository>();
            _container.Singleton<IDynamicTableRepository, MockDynamicTableRepository>();
        }

        private void ConfigureViewModels()
        {
            _container.Singleton<IShell, ShellViewModel>();

            // 自动扫描并按 PerRequest 注册所有 ViewModel，新增页面无需手动重复注册
            IEnumerable<Type> viewModelTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => t.IsClass
                            && !t.IsAbstract
                            && t.Namespace != null
                            && t.Namespace.StartsWith("mtsToolCaliburn.ViewModels", StringComparison.Ordinal)
                            && t.Name.EndsWith("ViewModel", StringComparison.Ordinal));

            foreach (Type vmType in viewModelTypes)
            {
                _container.RegisterPerRequest(vmType, null, vmType);
            }
        }

        protected override object GetInstance(Type service, string key)
        {
            return _container.GetInstance(service, key);
        }

        protected override IEnumerable<object> GetAllInstances(Type service)
        {
            return _container.GetAllInstances(service);
        }

        protected override void BuildUp(object instance)
        {
            _container.BuildUp(instance);
        }

        protected override async void OnStartup(object sender, StartupEventArgs e)
        {
            ILogService logService = _container.GetInstance<ILogService>();
            IConfigService configService = _container.GetInstance<IConfigService>();
            IThemeService themeService = _container.GetInstance<IThemeService>();

            logService.Info("mtsToolCaliburn 启动中...", "Startup");

            // 应用本地持久化主题偏好（Purple / MetroBlue / Industrial）
            AppSettingsModel settings = configService.Current;
            AppThemeKind savedTheme;
            if (settings != null
                && !string.IsNullOrWhiteSpace(settings.DefaultTheme)
                && Enum.TryParse(settings.DefaultTheme, true, out savedTheme)
                && savedTheme != AppThemeKind.Purple)
            {
                themeService.ApplyTheme(savedTheme);
            }

            await DisplayRootViewForAsync<IShell>();

            // 恢复上次窗口尺寸与位置
            RestoreWindowBounds(settings);
            logService.Info("主窗口初始化完成。", "Startup");
        }

        protected override void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            ILogService logService = _container != null ? _container.GetInstance<ILogService>() : null;
            if (logService != null)
            {
                logService.Error("捕获到未处理的 UI 线程异常（已兜底防止闪退）。", e.Exception, "GlobalException");
            }

            IToastService toastService = _container != null ? _container.GetInstance<IToastService>() : null;
            if (toastService != null && e.Exception != null)
            {
                toastService.Error(
                    e.Exception.Message + "（详细堆栈已写入 logs 目录）",
                    "系统异常已拦截",
                    5500);
            }

            e.Handled = true;
        }

        private void OnAppDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            ILogService logService = _container != null ? _container.GetInstance<ILogService>() : null;
            if (logService != null)
            {
                logService.Fatal("捕获到 AppDomain 级未处理异常 (IsTerminating=" + e.IsTerminating + ")。", ex, "GlobalException");
            }
        }

        private void OnUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            ILogService logService = _container != null ? _container.GetInstance<ILogService>() : null;
            if (logService != null)
            {
                logService.Error("捕获到后台 Task 未观察异常（已标记 Observed）。", e.Exception, "GlobalException");
            }
            e.SetObserved();
        }

        private static void RestoreWindowBounds(AppSettingsModel settings)
        {
            Window mainWindow = Application.Current != null ? Application.Current.MainWindow : null;
            if (mainWindow == null || settings == null)
            {
                return;
            }

            if (settings.WindowWidth >= 800 && settings.WindowWidth <= SystemParameters.VirtualScreenWidth)
            {
                mainWindow.Width = settings.WindowWidth;
            }
            if (settings.WindowHeight >= 540 && settings.WindowHeight <= SystemParameters.VirtualScreenHeight)
            {
                mainWindow.Height = settings.WindowHeight;
            }
            if (settings.WindowLeft.HasValue && settings.WindowTop.HasValue
                && settings.WindowLeft.Value >= SystemParameters.VirtualScreenLeft - 40
                && settings.WindowLeft.Value <= SystemParameters.VirtualScreenWidth - 120
                && settings.WindowTop.Value >= SystemParameters.VirtualScreenTop - 20
                && settings.WindowTop.Value <= SystemParameters.VirtualScreenHeight - 120)
            {
                mainWindow.WindowStartupLocation = WindowStartupLocation.Manual;
                mainWindow.Left = settings.WindowLeft.Value;
                mainWindow.Top = settings.WindowTop.Value;
            }
            if (settings.IsWindowMaximized)
            {
                mainWindow.WindowState = WindowState.Maximized;
            }
        }

        private void SaveWindowBounds()
        {
            Window mainWindow = Application.Current != null ? Application.Current.MainWindow : null;
            IConfigService configService = _container != null ? _container.GetInstance<IConfigService>() : null;
            if (mainWindow == null || configService == null)
            {
                return;
            }

            Rect bounds = mainWindow.WindowState == WindowState.Normal
                ? new Rect(mainWindow.Left, mainWindow.Top, mainWindow.Width, mainWindow.Height)
                : mainWindow.RestoreBounds;

            configService.UpdateAndSave(s =>
            {
                s.IsWindowMaximized = mainWindow.WindowState == WindowState.Maximized;
                if (bounds.Width >= 800 && bounds.Height >= 540)
                {
                    s.WindowWidth = Math.Round(bounds.Width);
                    s.WindowHeight = Math.Round(bounds.Height);
                    s.WindowLeft = Math.Round(bounds.Left);
                    s.WindowTop = Math.Round(bounds.Top);
                }
            });
        }

        protected override void OnExit(object sender, EventArgs e)
        {
            SaveWindowBounds();

            AppDomain.CurrentDomain.UnhandledException -= OnAppDomainUnhandledException;
            TaskScheduler.UnobservedTaskException -= OnUnobservedTaskException;

            ILogService logService = _container != null ? _container.GetInstance<ILogService>() : null;
            if (logService != null)
            {
                logService.Info("mtsToolCaliburn 正常退出。", "Shutdown");
            }

            IDisposable apiClient = _container.GetInstance<IApiClient>() as IDisposable;
            if (apiClient != null)
            {
                apiClient.Dispose();
            }

            IMessageQueueClient mqClient = _container.GetInstance<IMessageQueueClient>();
            if (mqClient != null)
            {
                mqClient.Dispose();
            }

            base.OnExit(sender, e);
        }
    }
}
