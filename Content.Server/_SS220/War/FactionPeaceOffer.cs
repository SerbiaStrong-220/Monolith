using Content.Shared._SS220.Territory;
using Content.Shared._SS220.War;
using Robust.Shared.Prototypes;

namespace Content.Server._SS220.War;

[DataDefinition]
public sealed partial class FactionPeaceOffer
{
    /// <summary>
    /// Unique offer number within the sector's current round.
    /// </summary>
    [DataField(required: true)]
    public int Id;

    /// <summary>
    /// Faction that may withdraw the offer; only its opponent may accept it.
    /// </summary>
    [DataField(required: true)]
    public ProtoId<TerritoryFactionPrototype> OfferingFaction;
}

[DataDefinition]
public sealed partial class FactionWarCooldown
{
    [DataField(required: true)]
    public ProtoId<TerritoryFactionPrototype> FirstFaction;

    [DataField(required: true)]
    public ProtoId<TerritoryFactionPrototype> SecondFaction;

    /// <summary>
    /// Earliest round time when either faction may declare war on the other.
    /// </summary>
    [DataField]
    public TimeSpan AvailableAtRoundTime;

    [DataField]
    public WarLockReason Reason = WarLockReason.PostWar;
}

public enum PeaceOfferResult : byte
{
    Success,
    StateUnavailable,
    RoundNotRunning,
    InvalidFaction,
    NotAtWar,
    AlreadyPending,
    Cooldown,
    OfferUnavailable,
    NotOfferSender,
    NotOfferRecipient,
}

/// <summary>
/// Refreshes diplomacy consoles without reporting a change to the active wars.
/// </summary>
[ByRefEvent]
public readonly record struct PeaceOfferChangedEvent;
