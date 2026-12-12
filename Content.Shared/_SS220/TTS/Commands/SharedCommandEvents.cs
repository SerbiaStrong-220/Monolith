// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Robust.Shared.Serialization;

namespace Content.Shared._SS220.TTS.Commands;

[Serializable, NetSerializable]
public sealed class TtsQueueResetMessage : EntityEventArgs
{
}

[Serializable, NetSerializable]
public sealed class SessionSendTTSMessage(bool value) : EntityEventArgs
{
    public bool Value { get; init; } = value;
}
