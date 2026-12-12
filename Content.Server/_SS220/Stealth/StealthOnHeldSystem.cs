// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: DarkBanOne
using Content.Shared._SS220.Stealth.Components;
using Content.Shared._SS220.Stealth.Systems;
using Content.Shared.Hands;

namespace Content.Server._SS220.Stealth;

public sealed partial class StealthOnHeldSystem : EntitySystem
{
    [Dependency] private SharedStealthSystem _stealthSystem = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<StealthOnHeldComponent, GotEquippedHandEvent>(OnEquipped);
        SubscribeLocalEvent<StealthOnHeldComponent, GotUnequippedHandEvent>(OnUnequipped);
    }

    private void OnEquipped(EntityUid uid, StealthOnHeldComponent comp, GotEquippedHandEvent args)
    {
        if (args.Handled)
            return;

        _stealthSystem.RequestStealth(args.User, nameof(StealthOnHeldSystem), comp.Stealth);
    }

    private void OnUnequipped(EntityUid uid, StealthOnHeldComponent comp, GotUnequippedHandEvent args)
    {
        if (args.Handled)
            return;

        _stealthSystem.RemoveRequest(nameof(StealthOnHeldSystem), args.User);
    }
}
