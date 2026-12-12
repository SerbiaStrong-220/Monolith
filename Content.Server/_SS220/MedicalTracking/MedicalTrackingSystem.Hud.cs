using Content.Shared._SS220.MedicalTracking;

namespace Content.Server._SS220.MedicalTracking;

public sealed partial class MedicalTrackingSystem
{
    private void UpdateHudBorder(Entity<MedicalTrackingImplantComponent> implant, EntityUid body)
    {
        if (implant.Comp.HudBorder == null)
        {
            RemCompDeferred<MedicalTrackingHudComponent>(body);
            return;
        }

        var hud = EnsureComp<MedicalTrackingHudComponent>(body);
        hud.Border = implant.Comp.HudBorder;
        Dirty(body, hud);
    }
}
