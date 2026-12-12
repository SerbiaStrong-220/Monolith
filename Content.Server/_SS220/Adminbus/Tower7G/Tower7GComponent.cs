// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Content.Shared.Damage;

namespace Content.Server._SS220.Adminbus.Tower7G;

[RegisterComponent]
public sealed partial class Tower7GComponent : Component
{
    [DataField]
    public float Range = 512;

    [DataField]
    public float MinDamage = 15f;

    [DataField]
    public float MaxDamage = 40f;

    [DataField]
    public DamageSpecifier BaseDamage = new()
    {
        DamageDict = new()
        {
            {"Heat", 1},
        },
    };

    [DataField]
    public LocId TargetPopup = "tower-7g-target-popup";
}
