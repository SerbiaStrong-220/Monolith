// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Content.Shared._SS220.TTS;
using Robust.Shared.Network;

namespace Content.Client._SS220.TTS;

public sealed partial class TTSManager
{
    [Dependency] private IClientNetManager _netManager = default!;

    public event Action<MsgPlayTts>? PlayTtsReceived;
    public event Action<MsgPlayAnnounceTts>? PlayAnnounceTtsReceived;

    public void Initialize()
    {
        _netManager.RegisterNetMessage<MsgPlayTts>(x => PlayTtsReceived?.Invoke(x));
        _netManager.RegisterNetMessage<MsgPlayAnnounceTts>(x => PlayAnnounceTtsReceived?.Invoke(x));
    }
}
