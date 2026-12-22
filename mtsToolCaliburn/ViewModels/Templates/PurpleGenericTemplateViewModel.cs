using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;

namespace mtsToolCaliburn.ViewModels.Templates
{
    public class PurpleGenericTemplateViewModel : Conductor<Screen>
    {
        private readonly IScreenFactory _screenFactory;

        private string _navPageTitle;
        public string NavPageTitle
        {
            get { return _navPageTitle; }
            set
            {
                _navPageTitle = value;
                NotifyOfPropertyChange(() => NavPageTitle);
            }
        }

        private string _navTabGroupName;
        public string NavTabGroupName
        {
            get { return _navTabGroupName; }
            set
            {
                _navTabGroupName = value;
                NotifyOfPropertyChange(() => NavTabGroupName);
            }
        }

        private string _navPageUrlPage;
        public string NavPageUrlPage
        {
            get { return _navPageUrlPage; }
            set
            {
                _navPageUrlPage = value;
                NotifyOfPropertyChange(() => NavPageUrlPage);
            }
        }

        public Screen NavTabPage
        {
            get { return ActiveItem; }
        }

        public PurpleGenericTemplateViewModel(IScreenFactory screenFactory)
        {
            _screenFactory = screenFactory ?? throw new ArgumentNullException(nameof(screenFactory));
        }

        protected override async Task OnActivatedAsync(CancellationToken cancellationToken)
        {
            await base.OnActivatedAsync(cancellationToken);
            if (ActiveItem == null && !string.IsNullOrWhiteSpace(NavPageUrlPage))
            {
                await InitializePurpleGenericTemplateAsync(cancellationToken);
            }
        }

        protected override async Task ChangeActiveItemAsync(Screen newItem, bool closePrevious, CancellationToken cancellationToken)
        {
            await base.ChangeActiveItemAsync(newItem, closePrevious, cancellationToken);
            NotifyOfPropertyChange(() => NavTabPage);
        }

        public async Task InitializePurpleGenericTemplateAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            Screen screen = _screenFactory.CreateByPageUrl(NavPageUrlPage);
            if (screen != null)
            {
                await ActivateItemAsync(screen, cancellationToken);
            }
        }
    }

    public class CornerRadiusRoundedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int originSizeEntry = System.Convert.ToInt32(Math.Round(float.Parse(value.ToString(), CultureInfo.InvariantCulture.NumberFormat)));
            return originSizeEntry / 2;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
