// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Robust.Shared.Prototypes;

namespace Content.Server._SS220.GameTicking.Requirements;

// TODO: this system should probably be implemented via observer pattern but I'm too lazy currently
public sealed partial class GameRuleRequirementsSystem : EntitySystem
{
    [Dependency] private IPrototypeManager _prototype = default!;

    public bool CheckRule(EntityUid uid)
    {
        if (!TryComp<GameRuleRequirementsComponent>(uid, out var requirements))
            return true;

        foreach (var requirement in requirements.Requirements)
            if (!requirement.Check(EntityManager, _prototype))
                return false;

        // all requirements passed
        return true;
    }
}
