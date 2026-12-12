// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: DarkBanOne, Lokilife
using Content.Shared._SS220.Stealth.Components;
using Content.Shared.Mobs;

namespace Content.Shared._SS220.Stealth.Systems;

public sealed partial class InstantStealthSystem : EntitySystem
{
    [Dependency] private SharedStealthSystem _stealthSystem = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<InstantStealthComponent, MapInitEvent>(OnMapInit);
        SubscribeLocalEvent<InstantStealthComponent, ComponentShutdown>(OnShutdown);
        SubscribeLocalEvent<InstantStealthComponent, MobStateChangedEvent>(OnMobStateChanged);
    }

    private void OnMapInit(EntityUid uid, InstantStealthComponent comp, MapInitEvent args)
    {
        if (!comp.Enabled)
            return;

        if (!_stealthSystem.RequestStealth(uid, nameof(InstantStealthSystem), comp.Stealth))
            return;
    }

    private void OnShutdown(EntityUid uid, InstantStealthComponent comp, ComponentShutdown args)
    {
        if (!_stealthSystem.RemoveRequest(nameof(InstantStealthSystem), uid))
            return;
    }

    private void OnMobStateChanged(EntityUid uid, InstantStealthComponent comp, MobStateChangedEvent args)
    {
        if (args.NewMobState == MobState.Critical && !comp.Stealth.EnabledOnCrit)
        {
            _stealthSystem.RemoveRequest(nameof(InstantStealthSystem), uid);
        }
        else if (args.NewMobState == MobState.Dead && !comp.Stealth.EnabledOnDeath)
        {
            _stealthSystem.RemoveRequest(nameof(InstantStealthSystem), uid);
        }
        else if (args.NewMobState == MobState.Alive && comp.Enabled)
        {
            _stealthSystem.RequestStealth(uid, nameof(InstantStealthSystem), comp.Stealth);
        }
    }

    public void SetEnabled(EntityUid uid, bool value, InstantStealthComponent? comp = null)
    {
        if (!Resolve(uid, ref comp))
            return;

        if (comp.Enabled == value)
            return;

        comp.Enabled = value;

        if (value)
            _stealthSystem.RequestStealth(uid, nameof(InstantStealthSystem), comp.Stealth);
        else
            _stealthSystem.RemoveRequest(nameof(InstantStealthSystem), uid);
    }

}
