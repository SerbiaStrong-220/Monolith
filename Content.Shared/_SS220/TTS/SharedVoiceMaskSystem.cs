// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Robust.Shared.Serialization;

namespace Content.Shared.VoiceMask;

[Serializable, NetSerializable]
public sealed class VoiceMaskChangeVoiceMessage : BoundUserInterfaceMessage
{
    public string Voice { get; }

    public VoiceMaskChangeVoiceMessage(string voice)
    {
        Voice = voice;
    }
}
