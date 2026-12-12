// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Content.Server.Administration;
using Content.Server.Chat.Managers;
using Content.Shared.Administration;
using Robust.Shared.Console;

namespace Content.Server._SS220.TTS.Commands;

[AdminCommand(AdminFlags.Admin)]
public sealed partial class TtsQueueResetCommand : IConsoleCommand
{
    [Dependency] private IEntitySystemManager _entitySystemManager = default!;
    [Dependency] private IChatManager _chat = default!;

    public string Command => "allttsqueuereset";
    public string Description => "Reset TTS queues on all connected clients";
    public string Help => "allttsqueuereset";
    public void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        var ttsSys = _entitySystemManager.GetEntitySystem<TTSSystem>();
        ttsSys.RequestResetAllClientQueues();

        _chat.DispatchServerAnnouncement(Loc.GetString("command-tts-reset-request-dispatch"));
        shell.WriteLine("TTS queue reset request has been sent.");
    }
}
