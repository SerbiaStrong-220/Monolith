// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: DarkBanOne

using Robust.Shared.Serialization;
namespace Content.Shared._SS220.BUIStates;

/// <summary>
/// State of the link between the grappling gun and its target.
/// </summary>
[Serializable, NetSerializable]
public sealed class GrapplingLinkState
{
    public NetEntity Gun;
    public NetEntity Target;

    public GrapplingLinkState(NetEntity gun, NetEntity target)
    {
        Gun = gun;
        Target = target;
    }
}
