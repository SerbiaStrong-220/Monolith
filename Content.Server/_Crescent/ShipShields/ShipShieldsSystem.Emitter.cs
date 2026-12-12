using Content.Server._Crescent.ShipShields.Components;
using Content.Server._SS220.ShipShields; // SS220 layered ship shields
using Content.Shared._Crescent.ShipShields;
using Content.Server.Power.Components;
using Content.Shared.Projectiles;
using Robust.Shared.Physics.Components;
using Content.Server.Emp;
using Content.Server.Explosion.EntitySystems;
using Content.Server.Station.Systems;
using Robust.Shared.Audio.Systems;
using Content.Shared.Examine;
using Content.Server.Explosion.Components;
using Content.Shared.Explosion.Components;
using Content.Shared._SS220.ShipShields; // SS220
using System.Diagnostics.CodeAnalysis; // SS220
using Robust.Shared.Prototypes;

namespace Content.Server._Crescent.ShipShields;

public partial class ShipShieldsSystem
{
    private const float MAX_EMP_DAMAGE = 10000f;
    [Dependency] private TriggerSystem _trigger = default!;
    [Dependency] private StationSystem _station = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private IPrototypeManager _prototypeManager = default!;
    [Dependency] private EntityLookupSystem _lookup = default!; // SS220
    public void InitializeEmitters()
    {
        SubscribeLocalEvent<ShipShieldEmitterComponent, ShieldDeflectedEvent>(OnShieldDeflected);
        SubscribeLocalEvent<ShipShieldEmitterComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<ShipShieldEmitterComponent, MapInitEvent>(OnEmitterMapInit); // SS220 fire-control event-driven UI updates
        SubscribeLocalEvent<ShipShieldEmitterComponent, ComponentRemove>(OnRemoved);
    }

    // SS220-begin fire-control event-driven UI updates
    private void OnEmitterMapInit(Entity<ShipShieldEmitterComponent> owner, ref MapInitEvent args)
    {
        RaiseShieldStateChanged(Transform(owner).GridUid);
    }
    // SS220-end

    private void OnRemoved(Entity<ShipShieldEmitterComponent> owner, ref ComponentRemove remove)
    {
        var parent = Transform(owner.Owner).GridUid;
        if (parent is null)
            return;
        UnshieldEntity(parent.Value, null);
        RaiseShieldStateChanged(parent); // SS220 fire-control event-driven UI updates
    }

    // SS220-begin shield deflection damage handling
    private void OnShieldDeflected(Entity<ShipShieldEmitterComponent> ent, ref ShieldDeflectedEvent args)
    {
        // SS220-begin notify recovery modifiers before nested projectile effects
        var hit = new ShipShieldHitEvent();
        RaiseLocalEvent(ent.Owner, ref hit);
        // SS220-end

        // SS220-begin layered shield recovery
        _layeredShieldQuery.TryGetComponent(ent, out var layered);
        if (layered is not null && layered.ActiveLayerCount < Math.Max(1, layered.LayerCount))
            layered.RecoveryAccumulator = TimeSpan.Zero;
        // SS220-end

        var addedDamage = 0f;

        if (TryComp<EmpOnTriggerComponent>(args.Deflected, out var emp))
        {
            addedDamage += Math.Clamp(emp.EnergyConsumption, 0f, MAX_EMP_DAMAGE);
            _trigger.Trigger(args.Deflected);
        }

        if (TryComp<ExplosiveComponent>(args.Deflected, out var exp) && _prototypeManager.TryIndex(exp.ExplosionType, out var type))
        {
            addedDamage += exp.TotalIntensity * (float)type.DamagePerIntensity.GetTotal();
        }

        addedDamage += (float)args.Projectile.Damage.GetTotal();
        // SS220-begin layered shield deflection tuning
        var deflectionModifier = GetDeflectionDamageModifier(ent, layered);
        ent.Comp.Damage += addedDamage * deflectionModifier;
        // SS220-end
        args.Projectile.ProjectileSpent = true;

        RaiseShieldStateChanged(Transform(ent).GridUid); // SS220 fire-control event-driven UI updates

        QueueDel(args.Deflected);
    }
    // SS220-end

    private void OnExamined(EntityUid uid, ShipShieldEmitterComponent component, ExaminedEvent args)
    {
        if (!args.IsInDetailsRange)
            return;

        args.PushMarkup(Loc.GetString("shield-emitter-examine", ("basedraw", component.BaseDraw), ("additional", CalculateLoadDamage(component))));
        if (HasComp<ShipShieldDisabledGridComponent>(Transform(uid).GridUid))
            args.PushMarkup(Loc.GetString("shield-emitter-examine-invalid-grid"));
    }

    public static float CalculateLoadDamage(ShipShieldEmitterComponent emitter) // SS220: make public
    {
        return (float)Math.Clamp(Math.Pow(emitter.Damage, emitter.DamageExp) * emitter.PowerModifier, 0f, emitter.MaxDraw);
    }

    private void AdjustEmitterLoad(EntityUid uid, ShipShieldEmitterComponent? emitter = null, ApcPowerReceiverComponent? receiver = null)
    {
        if (!Resolve(uid, ref emitter, ref receiver))
            return;

        receiver.Load = emitter.BaseDraw + CalculateLoadDamage(emitter);
    }

    // SS220-Start | add friendly public api
    public bool TryGetShieldEmitter(EntityUid grid, [NotNullWhen(true)] out EntityUid? emitter, [NotNullWhen(true)] out ShipShieldEmitterComponent? emitterComp)
    {
        emitter = null;
        emitterComp = null;

        if (TryComp<ShipShieldedComponent>(grid, out var shielded)
            && shielded.Source != null
            && TryComp(shielded.Source, out emitterComp))
        {
            emitter = shielded.Source.Value;
            return true;
        }

        // if ship isn't shielded it doesn't means that ship doesn't have shield emitter
        var ents = new HashSet<Entity<ShipShieldEmitterComponent>>();
        _lookup.GetGridEntities(grid, ents);

        if (ents.Count < 1)
            return false;

        // SS220-shield-swap-fix-start: report the most representative shield.
        // Prefer the overloaded shield (it carries the recovery timer), then the most loaded one, so
        // the gunnery console can't show an idle spare generator as "online" while the real shield is
        // overloaded and down.
        Entity<ShipShieldEmitterComponent>? best = null;
        foreach (var ent in ents)
        {
            if (best is not { } current
                || ent.Comp.OverloadAccumulator > current.Comp.OverloadAccumulator
                || (ent.Comp.OverloadAccumulator == current.Comp.OverloadAccumulator
                    && CalculateLoadDamage(ent.Comp) > CalculateLoadDamage(current.Comp)))
            {
                best = ent;
            }
        }

        emitter = best!.Value.Owner;
        emitterComp = best.Value.Comp;
        // SS220-shield-swap-fix-end
        return true;
    }

    public ShipShieldState? GetShieldState(EntityUid ship)
    {
        if (!TryGetShieldEmitter(ship, out var emitterUid, out var emitter))
            return null;

        var powered = TryComp<ApcPowerReceiverComponent>(emitterUid.Value, out var power) && power.Powered;

        return new(
            emitter.BaseDraw,
            CalculateLoadDamage(emitter),
            emitter.MaxDraw,
            emitter.Recharging,
            emitter.OverloadAccumulator,
            CalculateShieldHealth(emitter),
            emitter.Shield is not null,
            powered);
    }

    /// <summary>
    /// Returns the remaining operational health of the shield. The effective capacity is the first
    /// damage-induced shutdown threshold: either the hard damage limit or the maximum extra draw.
    /// </summary>
    private static float CalculateShieldHealth(ShipShieldEmitterComponent emitter)
    {
        if (emitter.DamageLimit <= 0f || emitter.MaxDraw <= 0f)
            return 0f;

        var effectiveDamageLimit = emitter.DamageLimit;
        if (emitter.PowerModifier > 0f && emitter.DamageExp > 0f)
        {
            var maxDrawDamage = MathF.Pow(emitter.MaxDraw / emitter.PowerModifier, 1f / emitter.DamageExp);
            effectiveDamageLimit = MathF.Min(effectiveDamageLimit, maxDrawDamage);
        }

        return Math.Clamp(1f - emitter.Damage / effectiveDamageLimit, 0f, 1f);
    }
    // SS220-End
}
