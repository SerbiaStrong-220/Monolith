// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
using Content.Server.Cargo.Systems;

namespace Content.Server._SS220.Economy;

public sealed class MarketReceiptSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<MarketReceiptComponent, PriceCalculationEvent>(OnPrice);
    }

    private void OnPrice(Entity<MarketReceiptComponent> ent, ref PriceCalculationEvent args)
    {
        args.Price = 0;
        args.Handled = true;
    }
}
