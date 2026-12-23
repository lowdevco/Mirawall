using CommunityToolkit.Mvvm.ComponentModel;
using Mira.Models.Enums;

namespace Mira.Models.UserControls
{
    public partial class MainNavigationItem : ObservableObject
    {
        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string glyph;

        [ObservableProperty]
        private ContentPageType pageType;
    }
}
