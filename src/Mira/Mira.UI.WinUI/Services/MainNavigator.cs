using Mira.Common.Services;
using Mira.Models.Enums;
using Mira.UI.WinUI.Views.Pages;
using Mira.UI.WinUI.Views.Pages.Settings;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using System;

namespace Mira.UI.WinUI.Services
{
    public class MainNavigator : IMainNavigator
    {
        /// <inheritdoc/>
        public event EventHandler<ContentPageType>? ContentPageChanged;

        public object? RootFrame { get; set; }

        /// <inheritdoc/>
        public object? Frame { get; set; }

        public ContentPageType? CurrentPage { get; private set; } = null;

        public void NavigateTo(ContentPageType contentPage, object navArgs = null)
        {
            if (CurrentPage == contentPage)
                return;

            InternalNavigateTo(contentPage, new DrillInNavigationTransitionInfo(), navArgs);
        }

        public void Reload()
        {
            if (CurrentPage == null)
                return;

            InternalNavigateTo(CurrentPage.Value, new EntranceNavigationTransitionInfo());
        }

        private void InternalNavigateTo(ContentPageType contentPage, NavigationTransitionInfo transition, object navArgs = null)
        {
            Type pageType = contentPage switch
            {
                ContentPageType.library => typeof(LibraryView),
                ContentPageType.settingsGeneral => typeof(SettingsGeneralView),
                ContentPageType.settingsPerformance => typeof(SettingsPerformanceView),
                ContentPageType.settingsScreensaver => typeof(SettingsScreensaverView),
                ContentPageType.settingsWallpaper => typeof(SettingsWallpaperView),
                _ => throw new NotImplementedException(),
            };

            if (Frame is Frame f)
            {
                f.Navigate(pageType, navArgs, transition);

                CurrentPage = contentPage;
                ContentPageChanged?.Invoke(this, contentPage);
            }
        }
    }
}
