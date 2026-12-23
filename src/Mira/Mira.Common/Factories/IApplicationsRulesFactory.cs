using Mira.Models;
using Mira.Models.Enums;

namespace Mira.Common.Factories
{
    public interface IApplicationsRulesFactory
    {
        ApplicationRulesModel CreateAppPauseRule(string appPath, AppRules rule);

        AppMusicExclusionRuleModel CreateAppMusicExclusionRule(string appPath);
    }
}