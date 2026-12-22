using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using mtsToolCaliburn.Repositories.Abstractions;
using mtsToolCaliburn.Repositories.Api;
using mtsToolCaliburn.Repositories.Local;
using mtsToolCaliburn.Repositories.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;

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
            _container = new SimpleContainer();

            ConfigureCoreServices();
            ConfigureRepositories();
            ConfigureViewModels();
        }

        private void ConfigureCoreServices()
        {
            _container.Instance(_container);
            _container.Singleton<IWindowManager, WindowManager>();
            _container.Singleton<IEventAggregator, EventAggregator>();
            _container.Singleton<IScreenFactory, ScreenFactory>();
            _container.Singleton<IDialogService, MahAppsDialogService>();
            _container.Singleton<IPermissionService, PermissionService>();
            _container.Singleton<IThemeService, ThemeService>();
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
            await DisplayRootViewForAsync<IShell>();
        }

        protected override void OnExit(object sender, EventArgs e)
        {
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
