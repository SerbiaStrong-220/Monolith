// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later

using System.Diagnostics.CodeAnalysis;
using Content.Shared._SS220.Sponsors;
using Robust.Shared.Network;

namespace Content.Client._SS220.Sponsors;

public sealed partial class SponsorsManager
{
    [Dependency] private IClientNetManager _netMgr = default!;

    private SponsorInfo? _info;

    public void Initialize()
    {
        _netMgr.RegisterNetMessage<MsgSponsorInfo>(msg => _info = msg.Info);
    }

    public bool TryGetInfo([NotNullWhen(true)] out SponsorInfo? sponsor)
    {
        sponsor = _info;
        return _info != null;
    }
}
