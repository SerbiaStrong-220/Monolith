// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
namespace Content.Server._SS220.Economy;

/// <summary>Raised outside inventory mutations so interface refreshes cannot reenter a purchase.</summary>
[ByRefEvent]
public readonly record struct MarketInventoryChangedEvent;
