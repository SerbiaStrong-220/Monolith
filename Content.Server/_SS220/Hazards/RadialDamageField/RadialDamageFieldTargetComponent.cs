// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

namespace Content.Server._SS220.Hazards.RadialDamageField;

/// <summary>
/// Makes an entity eligible for radial damage fields with a matching profile.
/// </summary>
[RegisterComponent]
public sealed partial class RadialDamageFieldTargetComponent : Component
{
    [DataField(required: true)]
    public HashSet<string> Profiles = new();
}
