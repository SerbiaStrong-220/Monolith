// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Content.Shared._SS220.GameTicking.Requirements;

namespace Content.Server._SS220.GameTicking.Requirements;

[RegisterComponent]
public sealed partial class GameRuleRequirementsComponent : Component
{
    [DataField]
    public List<GameRuleRequirement> Requirements = new();
}
