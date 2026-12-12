// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Content.Shared._SS220.GhostHearing;

namespace Content.Client._SS220.GhostHearing;

public sealed partial class GhostHearingSystem : SharedGhostHearingSystem
{
    [Dependency] private SharedUserInterfaceSystem _ui = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeNetworkEvent<GhostHearingSetListEvent>(OnSetList);
    }

    private void OnSetList(GhostHearingSetListEvent args)
    {
        var owner = GetEntity(args.Owner);

        var state = new GhostHearingBoundUIState(args.ChannelList);
        _ui.SetUiState(owner, GhostHearingKey.Key, state);
    }
}
