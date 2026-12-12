using Robust.Shared.Serialization;
using Robust.Shared.Prototypes;
using Content.Shared.Stacks;

namespace Content.Shared._NF.Market;

[Virtual, NetSerializable, Serializable]
public class MarketData
{
    [ViewVariables]
    public EntProtoId Prototype { get; set; }

    [ViewVariables]
    public ProtoId<StackPrototype>? StackPrototype { get; set; }

    [ViewVariables]
    public int Quantity { get; set; }

    [ViewVariables]
    public double Price { get; set; }

    public bool Available { get; set; } = true; // SS220: false if no safe purchase quote exists.

    /// <summary>
    /// SS220: server-quoted total for this cart line, including the console modifier and rounding.
    /// </summary>
    [ViewVariables]
    public int? LineTotal { get; set; } // SS220 exact cart quote

    /// <summary>
    /// SS220: recent sector price movement for UI arrows (positive = rising).
    /// </summary>
    [ViewVariables]
    public float Trend { get; set; } // SS220 dynamic market

    /// <summary>
    /// SS220: percent change vs base factor 1.0 for UI (e.g. +12.5).
    /// </summary>
    [ViewVariables]
    public double ChangePercent { get; set; } // SS220 dynamic market

    public MarketData(EntProtoId prototype, ProtoId<StackPrototype>? stackPrototype, int quantity, double price)
    {
        Prototype = prototype;
        StackPrototype = stackPrototype;
        Quantity = quantity;
        Price = price;
    }
}
