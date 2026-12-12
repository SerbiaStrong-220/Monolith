using Robust.Shared.Configuration;

namespace Content.Shared._SS220.CCVar;

public partial class EXCVars
{
    public static readonly CVarDef<int> EmergencyShuttleCountdown =
        CVarDef.Create("shuttle.auto_call_countdown", 25, CVar.SERVERONLY);
}
