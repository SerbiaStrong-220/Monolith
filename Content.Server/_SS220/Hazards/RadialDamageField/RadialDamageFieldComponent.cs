// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Robust.Shared.Prototypes;

namespace Content.Server._SS220.Hazards.RadialDamageField;

/// <summary>
/// Periodically damages matching <see cref="RadialDamageFieldTargetComponent"/> entities within range.
/// </summary>
[RegisterComponent]
public sealed partial class RadialDamageFieldComponent : Component
{
    /// <summary>
    /// Configuration used by this field emitter.
    /// </summary>
    [DataField(required: true)]
    public ProtoId<RadialDamageFieldProfilePrototype> Profile;

    /// <summary>
    /// Optional per-emitter range. If unset, the profile range is used.
    /// </summary>
    [DataField]
    public float? RangeOverride;
}
