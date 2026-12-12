// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
using Content.Shared.Chemistry.Reagent;
using Robust.Shared.Prototypes;

namespace Content.Server._SS220.Economy;

public sealed partial class DynamicMarketSystem
{
    public static string ReagentKey(ProtoId<ReagentPrototype> reagent)
    {
        return $"reagent:{reagent.Id}";
    }

    public static bool IsReagentKey(string key)
    {
        return key.StartsWith("reagent:", StringComparison.Ordinal);
    }
}
