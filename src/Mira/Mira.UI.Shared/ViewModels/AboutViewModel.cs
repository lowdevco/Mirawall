using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mira.Common;

namespace Mira.UI.Shared.ViewModels
{
    public partial class AboutViewModel : ObservableObject
    {
        [RelayCommand]
        private void OpenWebsite()
        {
            LinkUtil.OpenBrowser("https://github.com/lowdevco-core/Mirawall");
        }
    }
}
