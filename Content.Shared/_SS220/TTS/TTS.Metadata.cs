// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Robust.Shared.Serialization;

namespace Content.Shared._SS220.TTS;

[Serializable, NetSerializable]
public record struct TtsMetadata
{
    public static readonly string NullChannel = string.Empty;

    public TtsKind Kind;
    public string Subkind;

    public TtsMetadata(TtsKind kind, string? subkind)
    {
        Kind = kind;
        Subkind = subkind ?? NullChannel;
    }
}

public enum TtsKind
{
    Default = 0,
    Radio,
    Whisper,
    Announce,
    Telepathy,
}
