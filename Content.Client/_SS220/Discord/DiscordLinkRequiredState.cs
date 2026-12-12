// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using System.Threading;
using Content.Client._SS220.UserInterface.DiscordLink;
using Content.Shared._SS220.Discord;
using Robust.Client.State;
using Robust.Client.UserInterface;
using Robust.Shared.Network;
using Timer = Robust.Shared.Timing.Timer;

namespace Content.Client._SS220.Discord;

public sealed partial class DiscordLinkRequiredState : State // SS220: generated dependency injection.
{
    [Dependency] private IUserInterfaceManager _userInterfaceManager = default!; // SS220: generated dependency injection.
    [Dependency] private IClientNetManager _netManager = default!; // SS220: generated dependency injection.

    private DiscordLinkRequiredGui? _linkGui;
    private readonly CancellationTokenSource _timerCancel = new();

    protected override void Startup()
    {
        _linkGui = new DiscordLinkRequiredGui();
        _userInterfaceManager.StateRoot.AddChild(_linkGui);

        Timer.SpawnRepeating(TimeSpan.FromSeconds(10), () =>
        {
            _netManager.ClientSendMessage(new MsgRecheckDiscordLink());
        },
        _timerCancel.Token);
    }

    protected override void Shutdown()
    {
        _timerCancel.Cancel();
        _linkGui!.Dispose();
    }
}
