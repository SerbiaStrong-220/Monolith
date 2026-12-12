// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: DarkBanOne

namespace Content.Server._SS220.SpaceArtillery.Components;

[RegisterComponent]
public sealed partial class ShipGrapplingTargetGridComponent : Component
{
    [DataField]
    public EntityUid Gun;
}
