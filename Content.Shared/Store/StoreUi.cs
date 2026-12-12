using Content.Shared.FixedPoint;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared.Store;

[Serializable, NetSerializable]
public enum StoreUiKey : byte
{
    Key
}

[Serializable, NetSerializable]
public sealed class StoreUpdateState : BoundUserInterfaceState
{
    public readonly HashSet<ListingDataWithCostModifiers> Listings;

    public readonly Dictionary<ProtoId<CurrencyPrototype>, FixedPoint2> Balance;

    public readonly bool ShowFooter;

    public readonly bool AllowRefund;

    // SS220
    public readonly StoreUiMode Mode;

    // SS220
    public readonly bool HasPriceModifier;

    // SS220
    public readonly float PriceMultiplier;

    // SS220
    public readonly float SummoningPriceMultiplier;

    // SS220
    public readonly StoreSummoningUiData? ActiveSummoning;

    // SS220: reserve is visible even when no summon is active.
    public readonly TimeSpan StoredSummoningTime;

    public StoreUpdateState(
        HashSet<ListingDataWithCostModifiers> listings,
        Dictionary<ProtoId<CurrencyPrototype>, FixedPoint2> balance,
        bool showFooter,
        bool allowRefund,
        StoreUiMode mode = StoreUiMode.Default,
        bool hasPriceModifier = false,
        float priceMultiplier = 0f,
        float summoningPriceMultiplier = 1f,
        StoreSummoningUiData? activeSummoning = null,
        TimeSpan storedSummoningTime = default) // SS220 summoning time reserve
    {
        Listings = listings;
        Balance = balance;
        ShowFooter = showFooter;
        AllowRefund = allowRefund;
        Mode = mode;
        HasPriceModifier = hasPriceModifier;
        PriceMultiplier = priceMultiplier;
        SummoningPriceMultiplier = summoningPriceMultiplier;
        ActiveSummoning = activeSummoning;
        StoredSummoningTime = storedSummoningTime; // SS220 summoning time reserve
    }
}

// SS220
[Serializable, NetSerializable]
public enum StoreUiMode : byte
{
    Default,
    Summoning
}

// SS220
[Serializable, NetSerializable]
public sealed class StoreSummoningUiData(
    ProtoId<ListingPrototype> listingId,
    TimeSpan duration,
    TimeSpan remaining,
    bool paused)
{
    public ProtoId<ListingPrototype> ListingId = listingId;
    public TimeSpan Duration = duration;
    public TimeSpan Remaining = remaining;
    public bool Paused = paused;
}

[Serializable, NetSerializable]
public sealed class StoreRequestUpdateInterfaceMessage : BoundUserInterfaceMessage
{

}

[Serializable, NetSerializable]
public sealed class StoreBuyListingMessage(ProtoId<ListingPrototype> listing) : BoundUserInterfaceMessage
{
    public ProtoId<ListingPrototype> Listing = listing;
}

[Serializable, NetSerializable]
public sealed class StoreRequestWithdrawMessage : BoundUserInterfaceMessage
{
    public string Currency;

    public int Amount;

    public StoreRequestWithdrawMessage(string currency, int amount)
    {
        Currency = currency;
        Amount = amount;
    }
}

/// <summary>
///     Used when the refund button is pressed
/// </summary>
[Serializable, NetSerializable]
public sealed class StoreRequestRefundMessage : BoundUserInterfaceMessage
{

}
