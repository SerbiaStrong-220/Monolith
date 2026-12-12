using Content.Shared._SS220.Mining.Pipes;
using Robust.Shared.Prototypes;

namespace Content.Server._SS220.Mining.Pipes.Components;

[RegisterComponent]
public sealed partial class MiningPipePlacerComponent : Component
{
    [DataField(required: true)]
    public EntProtoId? PipePrototypeId;

    [DataField]
    public MiningPipeType BlockingPipeType = MiningPipeType.Ore;
}
