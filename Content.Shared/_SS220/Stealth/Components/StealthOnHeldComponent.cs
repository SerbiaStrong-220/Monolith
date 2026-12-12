// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: DarkBanOne
namespace Content.Shared._SS220.Stealth.Components;

[RegisterComponent]
public sealed partial class StealthOnHeldComponent : Component
{
    [DataField("stealth")]
    public StealthData Stealth = new();
}
