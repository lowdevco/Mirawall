using System;

namespace Mira.Common.Services
{
    public interface IRunnerService : IDisposable
    {
        IntPtr HwndUI { get; }
        void ShowUI();
        void CloseUI();
        void RestartUI(string startArgs = null);
        void SetBusyUI(bool isBusy);
        void ShowCustomisWallpaperePanel();
        bool IsVisibleUI { get; }
        void SaveRectUI();
    }
}