// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Content.Shared.Actions;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._SS220.Telepathy;

/// <summary>
/// This is used for giving telepathy ability
/// </summary>
[RegisterComponent]
[NetworkedComponent]
public sealed partial class TelepathyComponent : Component
{
    [DataField(required: true)]
    public bool CanSend;

    [DataField]
    public ProtoId<TelepathyChannelPrototype>? TelepathyChannelPrototype;

    [DataField]
    public bool ReceiveAllChannels;
}

public sealed partial class TelepathySendEvent : InstantActionEvent
{
    public string Message { get; init; }

    public TelepathySendEvent(string message)
    {
        Message = message;
    }
}

public sealed partial class TelepathyAnnouncementSendEvent : InstantActionEvent
{
    public string Message { get; init; }
    public string TelepathyChannel { get; init; }

    public TelepathyAnnouncementSendEvent(string message, string telepathyChannel)
    {
        Message = message;
        TelepathyChannel = telepathyChannel;
    }
}

[ByRefEvent]
public record struct TelepathySendAttemptEvent(EntityUid Sender, bool Cancelled);
