using Mira.Common.Services;
using Mira.Models;
using Mira.Models.Enums;

namespace Mira.Factories
{
    public interface ILivelyPropertyFactory
    {
        string CreateLivelyPropertyFolder(LibraryModel model, DisplayMonitor display, WallpaperArrangement arrangement, IUserSettingsService userSettings);
    }
}