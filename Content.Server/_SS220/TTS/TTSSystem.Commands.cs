// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Content.Shared._SS220.TTS.Commands;

namespace Content.Server._SS220.TTS;

// ReSharper disable once InconsistentNaming
public sealed partial class TTSSystem
{
    public void RequestResetAllClientQueues()
    {
        var ev = new TtsQueueResetMessage();
        RaiseNetworkEvent(ev);
    }
}
