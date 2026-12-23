using Mira.Models;
using Mira.Models.Enums;
using System.Threading.Tasks;

namespace Mira.Common.Factories
{
    public interface IWallpaperLibraryFactory
    {
        LivelyInfoModel GetMetadata(string folderPath);
        LibraryModel CreateFromDirectory(string folderPath);
        LibraryModel CreateFromMetadata(LivelyInfoModel metadata);
        LivelyInfoModel CreateWallpaperPackage(string filePath, string destDirectory, WallpaperType type, string arguments = null);
        Task<LivelyInfoModel> CreateMediaWallpaperPackageAsync(string filePath, string destDirectory, bool copyFileToDest);
        Task ConvertAbsoluteToRelativePathAsync(LivelyInfoModel metadata, string folderPath);
    }
}