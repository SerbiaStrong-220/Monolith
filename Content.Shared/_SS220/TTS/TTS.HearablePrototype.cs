// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Robust.Shared.Prototypes;

namespace Content.Shared._SS220.TTS;

public interface IHearableChannelPrototype : IPrototype
{
    string ID { get; }
    string LocalizedName { get; }
    Color Color { get; }
}
