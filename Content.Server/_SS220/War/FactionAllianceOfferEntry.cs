using Content.Shared._SS220.Territory;
using Robust.Shared.Prototypes;

namespace Content.Server._SS220.War;

[DataDefinition]
public sealed partial class FactionAllianceOfferEntry
{
    [DataField(required: true)]
    public ProtoId<TerritoryFactionPrototype> FirstFaction;

    [DataField(required: true)]
    public ProtoId<TerritoryFactionPrototype> SecondFaction;

    [DataField]
    public FactionAllianceOffer? Offer;

    [DataField]
    public TimeSpan NextOfferAtRoundTime;
}
