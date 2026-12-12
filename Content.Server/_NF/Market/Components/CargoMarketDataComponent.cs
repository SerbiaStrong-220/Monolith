using Content.Server._SS220.Economy; // SS220: configurable additional stock rules.
using Content.Server._NF.Market.Systems;
using Content.Shared.Whitelist;

namespace Content.Server._NF.Market.Components;

/// <summary>
/// SS220: optional local admission rules for the server-wide market inventory.
/// </summary>
[RegisterComponent]
[Access(typeof(MarketSystem), typeof(MarketStockIntakeSystem))] // SS220: central intake owns admission.
public sealed partial class CargoMarketDataComponent : Component
{
    // SS220: stock belongs to MarketInventoryComponent and is shared by all sale endpoints.

    /// <summary>
    /// Sold items must match this whitelist to enter into this data set.
    /// </summary>
    [DataField]
    public EntityWhitelist? Whitelist;

    /// <summary>
    /// Sold items not must match this blacklist to enter into this data set.
    /// </summary>
    [DataField]
    public EntityWhitelist? Blacklist;

    /// <summary>
    /// Particular items that may override the blacklist.
    /// </summary>
    [DataField]
    public EntityWhitelist? WhitelistOverride;

    // SS220-begin: additional admission paths retain their own blacklist.
    /// <summary>
    /// Additional rules that can admit sold entities when the standard filters reject them.
    /// Each rule must pass its whitelist and blacklist independently.
    /// </summary>
    [DataField]
    public List<MarketStockRule> AdditionalStockRules = [];
    // SS220-end
}
