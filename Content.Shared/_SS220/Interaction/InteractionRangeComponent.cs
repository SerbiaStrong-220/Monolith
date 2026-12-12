// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Robust.Shared.GameStates;

namespace Content.Shared._SS220.Interaction;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class InteractionRangeComponent : Component
{
    [AutoNetworkedField]
    [DataField]
    public float Range = 1.5f;
}
