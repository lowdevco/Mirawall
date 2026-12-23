using Mira.Models;
using Mira.Models.Enums;
using System.IO;

namespace Mira.Common.Factories
{
    public class ApplicationsRulesFactory : IApplicationsRulesFactory
    {
        public ApplicationRulesModel CreateAppPauseRule(string appPath, AppRules rule)
        {
            var fileName = Path.GetFileNameWithoutExtension(appPath);
            return new ApplicationRulesModel(fileName, rule);
        }

        public AppMusicExclusionRuleModel CreateAppMusicExclusionRule(string appPath)
        {
            var fileName = Path.GetFileNameWithoutExtension(appPath);
            return new AppMusicExclusionRuleModel(fileName, appPath);
        }
    }
}
