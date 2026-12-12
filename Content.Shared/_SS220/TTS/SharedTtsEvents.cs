// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Content.Shared.Radio;
using Content.Shared._SS220.Telepathy;
using Robust.Shared.Prototypes;

namespace Content.Shared._SS220.TTS;

public sealed class TelepathySpokeEvent(EntityUid source, string message, EntityUid[] receivers, ProtoId<TelepathyChannelPrototype>? channel) : EntityEventArgs
{
    public readonly EntityUid Source = source;
    public readonly string Message = message;
    public readonly EntityUid[] Receivers = receivers;
    public readonly ProtoId<TelepathyChannelPrototype>? Channel = channel;
}

public sealed class TelepathyTtsSendAttemptEvent(EntityUid user, ProtoId<TelepathyChannelPrototype>? channel) : CancellableEntityEventArgs
{
    public EntityUid User = user;
    public readonly ProtoId<TelepathyChannelPrototype>? Channel = channel;
}

public sealed partial class RadioTtsSendAttemptEvent : CancellableEntityEventArgs
{
    public readonly RadioChannelPrototype Channel;

    public RadioTtsSendAttemptEvent(RadioChannelPrototype channel)
    {
        Channel = channel;
    }
}
