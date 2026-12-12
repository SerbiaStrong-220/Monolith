// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
namespace Content.Server._SS220.Economy;

/// <summary>Runtime receipt preventing duplicate stock and price impact before the sold entity is deleted.</summary>
[RegisterComponent]
public sealed partial class MarketStockProcessedComponent : Component
{
}
