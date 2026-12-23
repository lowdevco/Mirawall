using Mira.Common.Extensions;
using Mira.Common.Helpers.Files;
using Mira.Common.Helpers.Shell;
using Mira.Common.Helpers.Storage;
using Mira.Models;
using Mira.Models.Enums;
using System;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;

namespace Mira.Common.Factories
{
    public class WallpaperLibraryFactory : IWallpaperLibraryFactory
    {
        public LivelyInfoModel GetMetadata(string folderPath)
        {
            if (!WallpaperFormat.IsPackage(folderPath))
                throw new FileNotFoundException("MiraInfo.json or LivelyInfo.json not found");

            return JsonStorage<LivelyInfoModel>.LoadData(WallpaperFormat.GetPath(folderPath, WallpaperFormat.Info)) ?? throw new FileNotFoundException("Corrupted wallpaper metadata");
        }

        public LibraryModel CreateFromDirectory(string folderPath)
        {
            var metadata = GetMetadata(folderPath);
            var result = new LibraryModel
            {
                LivelyInfo = metadata,
                LivelyInfoFolderPath = folderPath,
                LivelyInfoLocalizationPath = WallpaperFormat.GetPath(folderPath, WallpaperFormat.InfoLocalization),
                LivelyPropertyLocalizationPath = WallpaperFormat.GetPath(folderPath, WallpaperFormat.PropertiesLocalization),
                Title = metadata.Title,
                Desc = metadata.Desc,
                Author = metadata.Author
            };
            if (metadata.IsAbsolutePath)
            {
                //Full filepath is stored in Livelyinfo.json metadata file.
                result.FilePath = metadata.FileName;
                //This is to keep backward compatibility with older wallpaper files.
                //When I originally made the property all the paths where made absolute, not just wallpaper path.
                //But previewgif and thumb are always inside the temporary lively created folder.
                result.PreviewClipPath = TryPathCombine(folderPath, Path.GetFileName(metadata.Preview));
                result.ThumbnailPath = TryPathCombine(folderPath, Path.GetFileName(metadata.Thumbnail));

                try
                {
                    result.LivelyPropertyPath = WallpaperFormat.GetPath(Directory.GetParent(metadata.FileName).FullName, WallpaperFormat.Properties);
                }
                catch
                {
                    result.LivelyPropertyPath = null;
                }
            }
            else
            {
                //Only relative path is stored, this will be inside the appdata folder
                if (metadata.Type.IsOnlineWallpaper())
                    result.FilePath = metadata.FileName;
                else
                {
                    result.FilePath = TryPathCombine(folderPath, metadata.FileName);
                    result.LivelyPropertyPath = WallpaperFormat.GetPath(folderPath, WallpaperFormat.Properties);
                }
                result.PreviewClipPath = TryPathCombine(folderPath, metadata.Preview);
                result.ThumbnailPath = TryPathCombine(folderPath, metadata.Thumbnail);
            }

            //Verify
            result.ThumbnailPath = File.Exists(result.ThumbnailPath) ? result.ThumbnailPath : null;
            result.PreviewClipPath = File.Exists(result.PreviewClipPath) ? result.PreviewClipPath : null;
            //Use preview if available
            result.ImagePath = result.PreviewClipPath ?? result.ThumbnailPath;
            //Default video player property, otherwise verify if wallpaper is customisable
            if (metadata.Type.IsMediaWallpaper())
            {
                result.LivelyPropertyPath = File.Exists(result.LivelyPropertyPath) ?
                    result.LivelyPropertyPath : Path.Combine(Constants.CommonPaths.TempVideoDir, WallpaperFormat.Properties);

                result.LivelyPropertyLocalizationPath = File.Exists(result.LivelyPropertyLocalizationPath) ?
                    result.LivelyPropertyLocalizationPath : Path.Combine(Constants.CommonPaths.TempVideoDir, WallpaperFormat.PropertiesLocalization);
            }
            else
                result.LivelyPropertyPath = File.Exists(result.LivelyPropertyPath) ? result.LivelyPropertyPath : null;

            return result;
        }

        private static string TryPathCombine(string path1, string path2)
        {
            try
            {
                return Path.Combine(path1, path2);
            }
            catch
            {
                return null;
            }
        }

        public LibraryModel CreateFromMetadata(LivelyInfoModel metadata)
        {
            return new LibraryModel()
            {
                LivelyInfo = metadata,
                Title = metadata.Title,
                Desc = metadata.Desc,
                Author = metadata.Author,
                ImagePath = File.Exists(metadata.Preview) ? metadata.Preview : metadata.Thumbnail,
            };
        }

        public LivelyInfoModel CreateWallpaperPackage(string filePath, string destDirectory, WallpaperType type, string arguments = null)
        {
            if (type.IsDirectoryProject())
            {
                var folderPath = Path.GetDirectoryName(filePath);
                var metadaPath = WallpaperFormat.GetPath(folderPath, WallpaperFormat.Info);
                if (File.Exists(metadaPath))
                    throw new InvalidOperationException($"A {Path.GetFileName(metadaPath)} file was found in this project folder.\n" +
                        "It looks like this project is already packaged.\n" +
                        $"To create a new project, please remove the existing {Path.GetFileName(metadaPath)} first.");
            }

            var metadata = new LivelyInfoModel()
            {
                Title = type.IsOnlineWallpaper() ? 
                    LinkUtil.GetLastSegmentUrl(filePath) : Path.GetFileNameWithoutExtension(filePath),
                Type = type,
                IsAbsolutePath = true,
                FileName = filePath,
                Contact = type.IsOnlineWallpaper() ? filePath : string.Empty,
                Preview = string.Empty,
                Thumbnail = string.Empty,
                Arguments = arguments,
            };

            Directory.CreateDirectory(destDirectory);
            JsonStorage<LivelyInfoModel>.StoreData(WallpaperFormat.GetPath(destDirectory, WallpaperFormat.Info), metadata);
            return metadata;
        }

        public async Task<LivelyInfoModel> CreateMediaWallpaperPackageAsync(string filePath, string destDirectory, bool copyFileToDest)
        {
            var fileType = FileTypes.GetFileType(filePath);
            if (!fileType.IsMediaWallpaper() || fileType.IsOnlineWallpaper())
                return null;

            var title = Path.GetFileNameWithoutExtension(filePath);
            var thumbnailPath = Path.Combine(destDirectory, Path.GetRandomFileName() + ".jpg");
            var metadata = new LivelyInfoModel()
            {
                Title = title,
                Type = fileType,
                IsAbsolutePath = true,
                FileName = filePath,
                Contact = string.Empty,
                Preview = string.Empty,
                Thumbnail = thumbnailPath,
                Arguments = string.Empty,
            };

            Directory.CreateDirectory(destDirectory);
            // Create thumbnail, 512x512 quality is not guaranteed depending on file format and system codecs.
            using var thumbnail = ThumbnailUtil.GetThumbnail(filePath, 512, 512, ThumbnailUtil.ThumbnailOptions.None);
            thumbnail.Save(thumbnailPath, ImageFormat.Jpeg);
            // Update metadata file.
            JsonStorage<LivelyInfoModel>.StoreData(WallpaperFormat.GetPath(destDirectory, WallpaperFormat.Info), metadata);

            if (copyFileToDest)
                await ConvertAbsoluteToRelativePathAsync(metadata, destDirectory);

            return metadata;
        }

        public async Task ConvertAbsoluteToRelativePathAsync(LivelyInfoModel metadata, string folderPath)
        {
            if (!metadata.IsAbsolutePath)
                return;

            switch (metadata.Type)
            {
                case WallpaperType.video:
                case WallpaperType.gif:
                case WallpaperType.picture:
                    {
                        // Copy media file to destination.
                        var sourcePath = metadata.FileName;
                        var destinationPath = Path.Combine(folderPath, Path.GetFileName(sourcePath));
                        await Task.Run(() => File.Copy(sourcePath, destinationPath, false));
                        // Change fullpath to relative.
                        metadata.FileName = Path.GetFileName(sourcePath);
                    }
                    break;
                case WallpaperType.unityaudio:
                case WallpaperType.app:
                case WallpaperType.web:
                case WallpaperType.webaudio:
                case WallpaperType.bizhawk:
                case WallpaperType.unity:
                case WallpaperType.godot:
                    {
                        // Copy the entire directory containing the file.
                        var sourceDir = Path.GetDirectoryName(metadata.FileName);
                        await Task.Run(() => FileUtil.DirectoryCopy(sourceDir, folderPath, true));
                        // Change fullpath to relative.
                        metadata.FileName = Path.GetFileName(metadata.FileName);
                    }
                    break;
                case WallpaperType.url:
                case WallpaperType.videostream:
                    {
                        // Nothing to do
                    }
                    break;
            }

            // Change fullpath to relative.
            metadata.Thumbnail = File.Exists(metadata.Thumbnail) ? Path.GetFileName(metadata.Thumbnail) : null;
            metadata.Preview = File.Exists(metadata.Preview) ? Path.GetFileName(metadata.Preview) : null;
            metadata.IsAbsolutePath = false;

            // Update wallpaper metadata file.
            JsonStorage<LivelyInfoModel>.StoreData(WallpaperFormat.GetPath(folderPath, WallpaperFormat.Info), metadata);
        }
    }
}