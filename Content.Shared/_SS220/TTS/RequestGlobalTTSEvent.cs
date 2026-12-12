// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Robust.Shared.Serialization;

namespace Content.Shared._SS220.TTS;

// ReSharper disable once InconsistentNaming
[Serializable, NetSerializable]
public sealed class RequestGlobalTTSEvent : EntityEventArgs
{
    public string Text { get; }
    public string VoiceId { get; }

    public RequestGlobalTTSEvent(string text, string voiceId)
    {
        Text = text;
        VoiceId = voiceId;
    }
}
