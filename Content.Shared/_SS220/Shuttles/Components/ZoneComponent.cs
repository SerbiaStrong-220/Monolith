// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: DarkBanOne

using Robust.Shared.GameStates;

namespace Content.Shared._SS220.Shuttles.Components;

[RegisterComponent, NetworkedComponent]
public sealed partial class ZoneComponent : Component
{
    [DataField]
    public float Radius = 256;

    [DataField]
    public LocId Text = "zone-component-safe-zone";

    [DataField]
    public Color Color = Color.LightGreen;

    [DataField]
    public Color TextColor = Color.OrangeRed;

    [DataField]
    public bool ShouldShowText = true;
}
