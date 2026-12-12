using Content.Shared.Examine;
using Content.Shared.Weapons.Ranged.Events;
using Robust.Shared.Map.Components;

namespace Content.Shared._SS220.Weapons.Hardpoints;

public sealed partial class SS220HardpointSystem : EntitySystem
{
    [Dependency] private SharedMapSystem _map = default!;

    private EntityQuery<SS220HardpointComponent> _hardpointQuery;
    private EntityQuery<TransformComponent> _transformQuery;
    private EntityQuery<MapGridComponent> _gridQuery;

    public override void Initialize()
    {
        base.Initialize();
        _hardpointQuery = GetEntityQuery<SS220HardpointComponent>();
        _transformQuery = GetEntityQuery<TransformComponent>();
        _gridQuery = GetEntityQuery<MapGridComponent>();

        SubscribeLocalEvent<SS220HardpointComponent, ExaminedEvent>(OnExamined);
        SubscribeLocalEvent<SS220HardpointWeaponComponent, ExaminedEvent>(OnWeaponExamined);
        SubscribeLocalEvent<SS220HardpointWeaponComponent, QueryFireRateMultiplierEvent>(OnQueryFireRate);
        SubscribeLocalEvent<SS220HardpointWeaponComponent, QueryGunReloadCooldownMultiplierEvent>(OnQueryBurstCooldown);
    }

    /// <summary>
    /// Returns the best compatible mount's firing rate fraction, or the configured minimum without a mount.
    /// </summary>
    public float GetFireRateMultiplier(Entity<SS220HardpointWeaponComponent> ent)
    {
        var minimumRate = ent.Comp.MinimumFireRateMultiplier;
        if (!(minimumRate > 0f && minimumRate <= 1f))
            minimumRate = 0.5f;

        if (!_transformQuery.TryGetComponent(ent, out var xform) || !xform.Anchored ||
            xform.GridUid is not { } gridUid || xform.ParentUid != gridUid ||
            !_gridQuery.TryGetComponent(gridUid, out var grid))
            return minimumRate;

        var oversizePenalty = ent.Comp.OversizeFireRatePenalty;
        if (!(oversizePenalty >= 0f && oversizePenalty <= 1f))
            oversizePenalty = 0.25f;

        // Query only this gun's tile when it fires. Re-checking live components prevents
        // stale compatibility after unanchoring, deletion, grid splitting or snapshot restoration.
        var tile = _map.LocalToTile(gridUid, grid, xform.Coordinates);
        var enumerator = _map.GetAnchoredEntitiesEnumerator(gridUid, grid, tile);
        var multiplier = minimumRate;
        while (enumerator.MoveNext(out var uid))
        {
            if (!_hardpointQuery.TryGetComponent(uid, out var hardpoint) ||
                hardpoint.LifeStage >= ComponentLifeStage.Stopping ||
                !_transformQuery.TryGetComponent(uid, out var mountTransform) ||
                !mountTransform.Anchored || mountTransform.ParentUid != gridUid)
                continue;

            if (hardpoint.Class != SS220HardpointClass.Universal &&
                ent.Comp.Class != SS220HardpointClass.Universal && hardpoint.Class != ent.Comp.Class)
                continue;

            var sizeDifference = Math.Max(0, (int) ent.Comp.Size - (int) hardpoint.Size);
            var rate = 1f - sizeDifference * oversizePenalty;
            if (rate >= 1f)
                return 1f;

            // Overlapping mounts provide only the best rate, never a cumulative modifier.
            multiplier = MathF.Max(multiplier, rate);
        }

        return multiplier;
    }

    private void OnQueryFireRate(Entity<SS220HardpointWeaponComponent> ent, ref QueryFireRateMultiplierEvent args)
    {
        args.ReloadTimeMul /= GetFireRateMultiplier(ent);
    }

    private void OnQueryBurstCooldown(Entity<SS220HardpointWeaponComponent> ent, ref QueryGunReloadCooldownMultiplierEvent args)
    {
        args.ReloadCooldownMultiplier /= GetFireRateMultiplier(ent);
    }

    private void OnExamined(Entity<SS220HardpointComponent> ent, ref ExaminedEvent args)
    {
        if (!args.IsInDetailsRange)
            return;

        args.PushMarkup(Loc.GetString("ss220-hardpoint-examine",
            ("class", Loc.GetString("ss220-hardpoint-class", ("class", ent.Comp.Class.ToString()))),
            ("size", Loc.GetString("ss220-hardpoint-size", ("size", ent.Comp.Size.ToString())))));
    }

    private void OnWeaponExamined(Entity<SS220HardpointWeaponComponent> ent, ref ExaminedEvent args)
    {
        if (!args.IsInDetailsRange)
            return;

        args.PushMarkup(Loc.GetString("ss220-hardpoint-weapon-examine",
            ("class", Loc.GetString("ss220-hardpoint-class", ("class", ent.Comp.Class.ToString()))),
            ("size", Loc.GetString("ss220-hardpoint-size", ("size", ent.Comp.Size.ToString()))),
            ("percent", GetFireRateMultiplier(ent) * 100f)));
    }
}
