using Mira.UI.Shared.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using System;

namespace Mira.UI.WinUI.Views.Pages.Settings
{
    public sealed partial class SettingsScreensaverView : Page
    {
        public SettingsScreensaverView()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetRequiredService<SettingsScreensaverViewModel>();
        }
    }
}
