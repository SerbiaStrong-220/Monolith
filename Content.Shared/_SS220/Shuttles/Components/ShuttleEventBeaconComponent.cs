using Content.Shared._SS220.Territory;
using Robust.Shared.Prototypes;

namespace Content.Shared._SS220.Shuttles.Components;

[RegisterComponent]
public sealed partial class ShuttleEventBeaconComponent : Component
{
    [DataField(required: true)]
    public EntProtoId Rule = string.Empty;

    [DataField]
    public bool ConsumeOnSuccess = true;

    /// <summary>
    /// Optional IFF display faction for grids summoned by this beacon.
    /// Does not change randomly spawned versions of the same event, NPC factions or ship ownership.
    /// </summary>
    [DataField]
    public ProtoId<TerritoryFactionPrototype>? ShuttleFaction;

    [DataField]
    public LocId SuccessPopup = "ss220-shuttle-event-beacon-success";

    [DataField]
    public LocId FailurePopup = "ss220-shuttle-event-beacon-failure";
}
