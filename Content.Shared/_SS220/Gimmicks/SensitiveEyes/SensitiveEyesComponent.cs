using Robust.Shared.GameStates;

namespace Content.Shared._SS220.Gimmicks.SensitiveEyes;

[RegisterComponent, NetworkedComponent]
public sealed partial class SensitiveEyesComponent : Component
{
    [DataField]
    public float DurationModifier = 1.2f;
}
