// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._SS220.Gimmicks.Bioluminescence;

[RegisterComponent, NetworkedComponent]
public sealed partial class BioluminescenceComponent : Component
{
    [DataField]
    public EntProtoId ToggleActionPrototype = "ActionToggleBioluminescence";

    [DataField]
    public EntityUid? ActionEntity;

    [DataField]
    public Color Color = Color.Yellow;
}
