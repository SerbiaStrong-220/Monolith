using Robust.Shared.Prototypes;

namespace Content.Shared._SS220.Silicons.Borgs.Components;

[RegisterComponent]
public sealed partial class BorgModulePrototypeDuplicateWhitelistComponent : Component
{
    [DataField(required: true)]
    public List<EntProtoId> ModulePrototypes = new();
}
