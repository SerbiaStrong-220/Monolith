using Content.Shared.Roles;

namespace Content.Shared._SS220.Roles;

/// <summary>
/// SS220: shared mind-role marker for nuke operatives so shared systems
/// such as biocode and whitelists can validate the role on both client and server.
/// </summary>
[RegisterComponent]
public sealed partial class NukeopsRoleComponent : BaseMindRoleComponent
{
}
