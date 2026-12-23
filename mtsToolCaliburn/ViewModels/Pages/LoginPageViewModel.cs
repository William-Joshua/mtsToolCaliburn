using Caliburn.Micro;
using MahApps.Metro.IconPacks;
using mtsToolCaliburn.Commons;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class LoginPageViewModel : Screen
    {
        private readonly IToastService _toastService;

        private string _userName = "David Greymaax";
        public string UserName
        {
            get { return _userName; }
            set { _userName = value; NotifyOfPropertyChange(() => UserName); }
        }

        private PackIconMaterialKind _loginKeepSigned = PackIconMaterialKind.CheckboxBlankOutline;
        public PackIconMaterialKind LoginKeepSigned
        {
            get { return _loginKeepSigned; }
            set { _loginKeepSigned = value; NotifyOfPropertyChange(() => LoginKeepSigned); }
        }

        private bool _isRealLoginMode;
        public bool IsRealLoginMode
        {
            get { return _isRealLoginMode; }
            private set
            {
                if (_isRealLoginMode == value) return;
                _isRealLoginMode = value;
                NotifyOfPropertyChange(() => IsRealLoginMode);
                NotifyOfPropertyChange(() => DemoModeButtonText);
                NotifyOfPropertyChange(() => DemoModeHintText);
            }
        }

        public string DemoModeButtonText
        {
            get { return IsRealLoginMode ? "退出真实登录演示" : "体验真实登录页（隐藏框架栏）"; }
        }

        public string DemoModeHintText
        {
            get
            {
                return IsRealLoginMode
                    ? "当前为独立登录页演示模式（无需验证密码，点击 SIGN IN 即可直接进入首页）"
                    : "当前为样式预览模式 · 点击右侧按钮可切换为真实独立登录页";
            }
        }

        public LoginPageViewModel(IToastService toastService)
        {
            _toastService = toastService ?? throw new ArgumentNullException(nameof(toastService));
        }

        public void ToggleRealLoginDemo()
        {
            ShellViewModel shell = IoC.Get<IShell>() as ShellViewModel;
            if (shell == null) return;

            bool target = !IsRealLoginMode;
            shell.SetStandalonePageMode(target);
            IsRealLoginMode = target;
        }

        public async Task SignInAsync()
        {
            ShellViewModel shell = IoC.Get<IShell>() as ShellViewModel;
            if (shell != null)
            {
                shell.SetStandalonePageMode(false);
                IsRealLoginMode = false;
                await shell.InitializeHomePageAsync();
            }

            string displayUser = string.IsNullOrWhiteSpace(UserName) ? "David Greymaax" : UserName.Trim();
            _toastService.Success("欢迎回来，" + displayUser + "！已进入系统首页。", "登录成功");
        }

        public void KeepAccoutSigned()
        {
            if (LoginKeepSigned == PackIconMaterialKind.CheckboxBlankOutline)
                LoginKeepSigned = PackIconMaterialKind.CheckboxMarked;
            else
                LoginKeepSigned = PackIconMaterialKind.CheckboxBlankOutline;
        }

        public void LoginCancel()
        {
            Application.Current.Shutdown();
        }

        protected override Task OnDeactivateAsync(bool close, CancellationToken cancellationToken)
        {
            if (IsRealLoginMode)
            {
                ShellViewModel shell = IoC.Get<IShell>() as ShellViewModel;
                if (shell != null)
                {
                    shell.SetStandalonePageMode(false);
                }
                IsRealLoginMode = false;
            }
            return base.OnDeactivateAsync(close, cancellationToken);
        }
    }
}
