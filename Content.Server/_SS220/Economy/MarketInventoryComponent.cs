// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
using Content.Shared._NF.Market;
using Robust.Shared.Prototypes;

namespace Content.Server._SS220.Economy;

/// <summary>
/// Server-wide resale stock for the current round, independent of station lifetime.
/// This runtime inventory is neither serialized to maps nor persisted in the database.
/// </summary>
[RegisterComponent]
[Access(typeof(MarketInventorySystem))]
public sealed partial class MarketInventoryComponent : Component
{
    public readonly Dictionary<EntProtoId, MarketData> Stock = new();

    /// <summary>Coalesces inventory mutations before notifying open terminals.</summary>
    public bool Changed;

    /// <summary>Earliest time another inventory notification may be sent.</summary>
    public TimeSpan NextNotification;
}
