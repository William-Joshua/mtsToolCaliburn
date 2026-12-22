using Caliburn.Micro;

namespace mtsToolCaliburn.Commons
{
    /// <summary>
    /// 基于 DI 容器的页面与视图模型解析工厂，用于替代反射 Activator.CreateInstance。
    /// </summary>
    public interface IScreenFactory
    {
        /// <summary>
        /// 按导航配置中的相对路径（如 "Pages.DataTablePageViewModel"）从容器创建页面实例。
        /// </summary>
        Screen CreateByPageUrl(string viewModelPageUrl);

        /// <summary>
        /// 从 DI 容器解析指定类型的实例。
        /// </summary>
        T Create<T>() where T : class;
    }
}
