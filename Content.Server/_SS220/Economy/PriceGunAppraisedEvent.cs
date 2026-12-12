// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
namespace Content.Server._SS220.Economy;

/// <summary>
/// Raised on a price gun after a successful scan so consumers can reuse its displayed price.
/// </summary>
[ByRefEvent]
public readonly record struct PriceGunAppraisedEvent(EntityUid Target, double Price);
