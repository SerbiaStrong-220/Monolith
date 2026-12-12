// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using Robust.Shared.Console;

namespace Content.Client._SS220.TTS.Commands;

public sealed partial class TtsQueueResetCommand : IConsoleCommand
{
    [Dependency] private IEntitySystemManager _entitySystemManager = default!;

    public string Command => "ttsqueuereset";
    public string Description => "Reset local TTS queue";
    public string Help => "ttsqueuereset";
    public void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        var ttsSys = _entitySystemManager.GetEntitySystem<TTSSystem>();
        ttsSys.ResetQueuesAndEndStreams();

        shell.WriteLine("Local TTS queue has been reset.");
    }
}
