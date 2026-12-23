using CommunityToolkit.Mvvm.ComponentModel;
using Mira.Models.Enums;

namespace Mira.Models
{
    public partial class ApplicationRulesModel : ObservableObject
    {
        public ApplicationRulesModel(string appName, AppRules rule)
        {
            AppName = appName;
            Rule = rule;
        }

        [ObservableProperty]
        private string appName;

        [ObservableProperty]
        private AppRules rule;
    }
}
