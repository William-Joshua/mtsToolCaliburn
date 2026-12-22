using Caliburn.Micro;
using mtsToolCaliburn.Commons;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class RegisterPageViewModel : Screen
    {
        private readonly IDialogService _dialogService;

        public ObservableCollection<string> Countries { get; } = new ObservableCollection<string>
        {
            "China",
            "United States of America",
            "United Kingdom",
            "Japan",
            "Germany",
            "Singapore"
        };

        private string _username = string.Empty;
        public string Username
        {
            get { return _username; }
            set { _username = value; NotifyOfPropertyChange(() => Username); }
        }

        private string _email = string.Empty;
        public string Email
        {
            get { return _email; }
            set { _email = value; NotifyOfPropertyChange(() => Email); }
        }

        private string _selectedCountry = "China";
        public string SelectedCountry
        {
            get { return _selectedCountry; }
            set { _selectedCountry = value; NotifyOfPropertyChange(() => SelectedCountry); }
        }

        private bool _agreeTerms;
        public bool AgreeTerms
        {
            get { return _agreeTerms; }
            set { _agreeTerms = value; NotifyOfPropertyChange(() => AgreeTerms); }
        }

        public RegisterPageViewModel(IDialogService dialogService)
        {
            _dialogService = dialogService ?? throw new ArgumentNullException(nameof(dialogService));
        }

        public async Task SignUp()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                await _dialogService.ShowMessageAsync("注册提示", "请输入用户名。", "知道了");
                return;
            }

            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@"))
            {
                await _dialogService.ShowMessageAsync("注册提示", "请输入有效的邮箱地址。", "知道了");
                return;
            }

            if (!AgreeTerms)
            {
                await _dialogService.ShowMessageAsync("注册提示", "请先勾选同意服务条款与隐私政策。", "知道了");
                return;
            }

            await _dialogService.ShowMessageAsync(
                "注册成功",
                string.Format("欢迎加入，{0}！\n注册邮箱：{1}\n地区：{2}", Username, Email, SelectedCountry),
                "完成");

            Username = string.Empty;
            Email = string.Empty;
            AgreeTerms = false;
        }
    }
}
