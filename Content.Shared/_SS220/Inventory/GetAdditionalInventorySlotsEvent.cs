using Content.Shared.Inventory;
using Robust.Shared.Prototypes;

namespace Content.Shared._SS220.Inventory;

/// <summary>Independent sources may contribute slots without replacing the body's inventory template.</summary>
[ByRefEvent]
public record struct GetAdditionalInventorySlotsEvent
{
    public List<ProtoId<InventoryTemplatePrototype>>? Templates;
}
