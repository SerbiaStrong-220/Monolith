// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Robust.Shared.Prototypes;

namespace Content.Shared._SS220.GameTicking.Requirements;

[ImplicitDataDefinitionForInheritors]
public abstract partial class GameRuleRequirement
{
    public abstract bool Check(IEntityManager entityManager, IPrototypeManager prototypeManager);
}
