// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._SS220.Economy;

[Serializable, NetSerializable]
public sealed class VendingMachinePriceState(Dictionary<EntProtoId, int?> prices) : BoundUserInterfaceState
{
    /// <summary>
    /// Current server quotes. A null price means the product cannot safely be priced.
    /// </summary>
    public readonly Dictionary<EntProtoId, int?> Prices = prices;
}
