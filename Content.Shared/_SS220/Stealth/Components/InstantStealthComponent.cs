// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: DarkBanOne
using Content.Shared._SS220.Stealth;

namespace Content.Shared._SS220.Stealth.Components;

[RegisterComponent]
public sealed partial class InstantStealthComponent : Component
{
    [DataField("stealth")]
    public StealthData Stealth = new();

    [DataField("enabled")]
    public bool Enabled = true;
}
