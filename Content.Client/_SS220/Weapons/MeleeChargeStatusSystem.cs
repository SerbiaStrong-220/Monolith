using Content.Client.Items;
using Content.Shared._SS220.Weapons.Melee;

namespace Content.Client._SS220.Weapons;

public sealed class MeleeChargeStatusSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        Subs.ItemStatus<MeleeChargeComponent>(ent => new MeleeChargeStatusControl(ent, EntityManager));
    }
}
