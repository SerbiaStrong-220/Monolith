// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Lokilife
using Robust.Shared.GameStates;

namespace Content.Shared._SS220.Tailed;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class TailedEntitySegmentComponent : Component
{
    [DataField, AutoNetworkedField]
    public EntityUid HeadEntity;

    [DataField, AutoNetworkedField]
    public int Index;
}
