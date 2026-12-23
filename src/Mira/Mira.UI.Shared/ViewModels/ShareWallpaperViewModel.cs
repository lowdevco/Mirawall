using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mira.Common;
using Mira.Common.Helpers.Files;
using Mira.Common.Services;
using Mira.Models;
using Mira.UI.WinUI.Extensions;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage.Pickers;

namespace Mira.UI.Shared.ViewModels
{
    public partial class ShareWallpaperViewModel : ObservableObject
    {
        private readonly LibraryViewModel libraryVm;
        private readonly IFileService fileService;

        public ShareWallpaperViewModel(LibraryViewModel libraryVm,
            IFileService fileService)
        {
            this.libraryVm = libraryVm;
            this.fileService = fileService;
        }

        [ObservableProperty]
        private LibraryModel model;

        private bool canExportFile = true;
        private RelayCommand _exportFileCommand;
        public RelayCommand ExportFileCommand =>
            _exportFileCommand ??= new RelayCommand(async () => await ExportFile(), () => canExportFile);

        private async Task ExportFile()
        {
            try
            {
                canExportFile = false;
                ExportFileCommand.NotifyCanExecuteChanged();

                var suggestdFileName = Model.Title;
                var file = await fileService.PickSaveFileAsync(suggestdFileName, [("Compressed archive", [".zip"])]);
                if (file != null)
                {
                    await libraryVm.WallpaperExport(Model, file);
                    FileUtil.OpenFolder(file);
                }
            }
            catch (Exception)
            {
                //TODO
            }
            finally
            {
                canExportFile = true;
                ExportFileCommand.NotifyCanExecuteChanged();
            }
        }
    }
}
