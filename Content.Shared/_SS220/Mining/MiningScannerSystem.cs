// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using System.Linq;
using Content.Shared.Inventory;
using Content.Shared.Item.ItemToggle.Components;
using Content.Shared._SS220.Mining.Components;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Containers;
using Robust.Shared.Network;
using Robust.Shared.Timing;

namespace Content.Shared._SS220.Mining;

public sealed partial class MiningScannerSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedContainerSystem _container = default!;
    [Dependency] private InventorySystem _inventory = default!;
    [Dependency] private MiningScannerViewerSystem _viewer = default!;

    /// <inheritdoc/>
    public override void Initialize()
    {
        SubscribeLocalEvent<MiningScannerComponent, EntGotInsertedIntoContainerMessage>(OnInserted);
        SubscribeLocalEvent<MiningScannerComponent, EntGotRemovedFromContainerMessage>(OnRemoved);
        SubscribeLocalEvent<MiningScannerComponent, ItemToggledEvent>(OnToggled);
        SubscribeLocalEvent<MiningScannerComponent, MapInitEvent>(OnScannerMapInit);
        SubscribeLocalEvent<MiningScannerComponent, ComponentShutdown>(OnScannerShutdown);
    }

    private void OnScannerMapInit(Entity<MiningScannerComponent> ent, ref MapInitEvent args)
    {
        if (HasComp<InventoryComponent>(ent))
            UpdateViewerComponent(ent);
    }

    private void OnScannerShutdown(Entity<MiningScannerComponent> ent, ref ComponentShutdown args)
    {
        if (!TerminatingOrDeleted(ent) && HasComp<InventoryComponent>(ent))
            UpdateViewerComponent(ent, ent.Owner);
    }

    private void OnInserted(Entity<MiningScannerComponent> ent, ref EntGotInsertedIntoContainerMessage args)
    {
        UpdateViewerComponent(args.Container.Owner);
    }

    private void OnRemoved(Entity<MiningScannerComponent> ent, ref EntGotRemovedFromContainerMessage args)
    {
        UpdateViewerComponent(args.Container.Owner);
    }

    private void OnToggled(Entity<MiningScannerComponent> ent, ref ItemToggledEvent args)
    {
        if (_container.TryGetContainingContainer((ent.Owner, null, null), out var container))
            UpdateViewerComponent(container.Owner);
    }

    public void UpdateViewerComponent(EntityUid uid, EntityUid? ignoredScanner = null)
    {
        Entity<MiningScannerComponent>? scannerEnt = null;

        var ents = _inventory.GetHandOrInventoryEntities(uid).Append(uid);
        foreach (var ent in ents)
        {
            if (ent == ignoredScanner || !TryComp<MiningScannerComponent>(ent, out var scannerComponent))
                continue;

            // An intrinsic scanner is always active; handheld scanners still require their toggle.
            if (TryComp<ItemToggleComponent>(ent, out var toggle) ? !toggle.Activated : ent != uid)
                continue;

            if (scannerEnt == null || scannerComponent.Range > scannerEnt.Value.Comp.Range)
                scannerEnt = (ent, scannerComponent);
        }

        if (scannerEnt == null)
        {
            if (TryComp<MiningScannerUserComponent>(uid, out var scannerUser))
            {
                scannerUser.QueueRemoval = true;
                Dirty(uid, scannerUser);
            }
        }
        else
        {
            var scannerUser = EnsureComp<MiningScannerUserComponent>(uid);
            scannerUser.ViewRange = scannerEnt.Value.Comp.Range;
            scannerUser.PingSound = scannerEnt.Value.Comp.PingSound;
            scannerUser.PingDelay = scannerEnt.Value.Comp.PingDelay;
            scannerUser.AnimationDuration = scannerEnt.Value.Comp.AnimationDuration;
            scannerUser.QueueRemoval = false;
            scannerUser.NextPingTime = _timing.CurTime + scannerUser.PingDelay;
            Dirty(uid, scannerUser);
        }
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<MiningScannerUserComponent>();
        while (query.MoveNext(out var uid, out var scannerUser))
        {
            if (scannerUser.QueueRemoval)
            {
                RemCompDeferred(uid, scannerUser);
                continue;
            }

            if (_timing.CurTime < scannerUser.NextPingTime)
                continue;

            scannerUser.NextPingTime = _timing.CurTime + scannerUser.PingDelay + TimeSpan.FromSeconds(scannerUser.AnimationDuration);
            _viewer.CreateScan(uid, scannerUser.ViewRange, scannerUser.PingDelay, scannerUser.AnimationDuration);
            _audio.PlayPredicted(scannerUser.PingSound, uid, uid);
        }
    }
}
