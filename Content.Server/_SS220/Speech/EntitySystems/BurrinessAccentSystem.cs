// (c) SS220 Team - MPL-2.0 or AGPL-3.0-or-later
// Authors: Jidort (JunJun)
using Content.Server._SS220.Speech.Components;
using Content.Server.Speech;
using Robust.Shared.Random;

namespace Content.Server._SS220.Speech.EntitySystems;

public sealed class BurrinessAccentSystem : EntitySystem
{
    public override void Initialize()
    {
        SubscribeLocalEvent<BurrinessAccentComponent, AccentGetEvent>(OnAccent);
    }

    private void OnAccent(EntityUid uid, BurrinessAccentComponent component, AccentGetEvent args)
    {
        args.Message = args.Message.Replace("р", "в").Replace("Р", "В");
    }
}
