using Robust.Client.Graphics;

namespace Content.Client._SS220.Virology;

public sealed partial class KeenHearingOverlaySystem : EntitySystem
{
    [Dependency] private IOverlayManager _overlays = default!;

    public override void Initialize()
    {
        _overlays.AddOverlay(new KeenHearingOverlay());
    }

    public override void Shutdown()
    {
        _overlays.RemoveOverlay<KeenHearingOverlay>();
    }
}
