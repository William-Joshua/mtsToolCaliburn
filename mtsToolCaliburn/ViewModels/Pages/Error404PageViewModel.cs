using Caliburn.Micro;
using System.Threading.Tasks;

namespace mtsToolCaliburn.ViewModels.Pages
{
    public class Error404PageViewModel : Screen
    {
        private readonly IShell _shell;

        public Error404PageViewModel(IShell shell)
        {
            _shell = shell;
        }

        public async Task BackToHome()
        {
            ShellViewModel shellVm = _shell as ShellViewModel;
            if (shellVm != null)
            {
                await shellVm.InitializeHomePageAsync();
            }
        }
    }
}
