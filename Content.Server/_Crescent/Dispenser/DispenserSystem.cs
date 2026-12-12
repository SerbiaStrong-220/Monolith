using Content.Server._SS220.Economy; // SS220: marked cargo chutes replenish global stock.
using Content.Shared._Crescent.Dispenser;
using Content.Shared.Interaction;
using Content.Shared.Inventory.VirtualItem;
using Robust.Shared.Audio.Systems;

namespace Content.Server._Crescent.Dispenser;

public sealed partial class DispenserSystem : SharedDispenserSystem
{
    [Dependency] private SharedAudioSystem _audioSystem = default!;
    [Dependency] private SharedVirtualItemSystem _virtualItemSystem = default!;
    [Dependency] private DynamicMarketSystem _dynamicMarket = default!; // SS220: marked exchanges wait for saved market state.

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<DispenserComponent, ActivateInWorldEvent>(OnActivateInWorld);
        SubscribeLocalEvent<DispenserComponent, InteractUsingEvent>(OnInteractUsing);
    }

    private void OnActivateInWorld(EntityUid uid, DispenserComponent component, ActivateInWorldEvent args)
    {
        if (args.Handled || component.Dispensing)
        {
            return;
        }

        if (!string.IsNullOrEmpty(component.DefaultItem))
        {
            args.Handled = true;
            TryDispenseItem(uid, component, component.DefaultItem);
        }
        else
        {
            _audioSystem.PlayPvs(component.DenySound, uid);
        }
    }

    private void OnInteractUsing(EntityUid uid, DispenserComponent component, InteractUsingEvent args)
    {
        if (args.Handled || component.Dispensing)
        {
            return;
        }

        EntityUid used;
        if (TryComp<VirtualItemComponent>(args.Used, out var virtualItem))
        {
            used = virtualItem.BlockingEntity;
        }
        else
        {
            used = args.Used;
        }

        // SS220-begin: another chute may have consumed the item earlier in this tick.
        if (TerminatingOrDeleted(used) || EntityManager.IsQueuedForDeletion(used))
            return;
        // SS220-end

        if (TryPrototype(used, out var prototype)
            && TryGetDispenseItem(component, prototype.ID, out string itemId))
        {
            // SS220-begin: instructions and unmarked exchanges remain usable while quotes load.
            if (HasComp<MarketStockSourceComponent>(uid) && !_dynamicMarket.Ready)
            {
                _audioSystem.PlayPvs(component.DenySound, uid);
                return;
            }
            // SS220-end

            args.Handled = true;
            TryDispenseItem(uid, component, itemId);

            if (virtualItem != null)
            {
                _virtualItemSystem.DeleteVirtualItem((args.Used, virtualItem), args.User);
            }
            // SS220-begin: empty-hand instructions and unmarked dispensers are not goods sales.
            if (HasComp<MarketStockSourceComponent>(uid))
            {
                var stockEvent = new MarketGoodsSoldEvent([used], uid);
                RaiseLocalEvent(ref stockEvent);
            }
            // SS220-end
            QueueDel(used);
        }
        else
        {
            _audioSystem.PlayPvs(component.DenySound, uid);
        }
    }

    public bool TryGetDispenseItem(DispenserComponent component, string itemId, out string dispenseItemId)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            dispenseItemId = string.Empty;
            return false;
        }

        foreach (var kvp in component.Inventory)
        {
            if (kvp.Key == itemId)
            {
                dispenseItemId = kvp.Value;
                return !string.IsNullOrEmpty(dispenseItemId);
            }
        }

        dispenseItemId = string.Empty;
        return false;
    }

    public void TryDispenseItem(EntityUid uid, DispenserComponent component, string itemId)
    {
        component.Dispensing = true;
        component.DispensingItemId = itemId;
        component.DispenseTimer = 0f;

        _audioSystem.PlayPvs(component.DispenseSound, uid);
    }

    public void Dispense(EntityUid uid, DispenserComponent component, string itemId)
    {
        var entity = Spawn(itemId, Transform(uid).Coordinates);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var query = EntityQueryEnumerator<DispenserComponent>();
        while (query.MoveNext(out var uid, out var component))
        {
            if (component.Dispensing)
            {
                component.DispenseTimer += frameTime;
                if (component.DispenseTimer >= component.DispenseTime)
                {
                    component.DispenseTimer = 0f;
                    component.Dispensing = false;

                    Dispense(uid, component, component.DispensingItemId);
                }
            }
        }
    }
}
