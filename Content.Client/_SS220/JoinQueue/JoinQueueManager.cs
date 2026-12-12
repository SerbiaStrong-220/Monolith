// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Content.Shared._SS220.JoinQueue;
using Robust.Client.State;
using Robust.Shared.Network;

namespace Content.Client._SS220.JoinQueue;

public sealed partial class JoinQueueManager
{
    [Dependency] private IClientNetManager _netManager = default!;
    [Dependency] private IStateManager _stateManager = default!;

    public void Initialize()
    {
        _netManager.RegisterNetMessage<MsgQueueUpdate>(OnQueueUpdate);
    }

    private void OnQueueUpdate(MsgQueueUpdate msg)
    {
        if (_stateManager.CurrentState is not QueueState)
        {
            _stateManager.RequestStateChange<QueueState>();
        }

        ((QueueState)_stateManager.CurrentState).OnQueueUpdate(msg);
    }
}
