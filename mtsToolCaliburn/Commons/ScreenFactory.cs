using Caliburn.Micro;
using System;

namespace mtsToolCaliburn.Commons
{
    public class ScreenFactory : IScreenFactory
    {
        private readonly SimpleContainer _container;

        public ScreenFactory(SimpleContainer container)
        {
            _container = container ?? throw new ArgumentNullException(nameof(container));
        }

        public Screen CreateByPageUrl(string viewModelPageUrl)
        {
            if (string.IsNullOrWhiteSpace(viewModelPageUrl))
            {
                return null;
            }

            string fullTypeName = GlobalSolutionCenter.GetScreenFullPageUrlClass(viewModelPageUrl);
            Type targetType = Type.GetType(fullTypeName);
            if (targetType == null)
            {
                return null;
            }

            return _container.GetInstance(targetType, null) as Screen;
        }

        public T Create<T>() where T : class
        {
            return _container.GetInstance(typeof(T), null) as T;
        }
    }
}
