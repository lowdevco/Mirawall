using Mira.Models.Services;
using System;

namespace Mira.Models.Message
{
    [Serializable]
    public class LivelySystemNowPlaying : IpcMessage
    {
        public NowPlayingEventArgs Info { get; set; }
        public LivelySystemNowPlaying() : base(MessageType.lsp_nowplaying)
        {
        }
    }
}
