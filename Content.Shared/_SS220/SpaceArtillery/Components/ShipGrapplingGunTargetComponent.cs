// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: DarkBanOne

using Robust.Shared.GameStates;

namespace Content.Shared._SS220.SpaceArtillery.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ShipGrapplingGunTargetComponent : Component
{
    [DataField, AutoNetworkedField]
    public EntityUid Gun;
}
