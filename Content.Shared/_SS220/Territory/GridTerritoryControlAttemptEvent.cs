using Robust.Shared.Prototypes;

namespace Content.Shared._SS220.Territory;

/// <summary>Raised before a controller change so an active priority source can retain its territory.</summary>
[ByRefEvent]
public record struct GridTerritoryControlAttemptEvent(
    ProtoId<TerritoryFactionPrototype>? Faction,
    EntityUid? Source,
    bool Cancelled = false);
