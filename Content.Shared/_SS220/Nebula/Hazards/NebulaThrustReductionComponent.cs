namespace Content.Shared._SS220.Nebula.Hazards;

/// <summary>
/// Multiplies the thrust of any shuttle currently within this nebula.
/// </summary>
[RegisterComponent]
public sealed partial class NebulaThrustReductionComponent : Component
{
    [DataField]
    public float Multiplier = 0.5f;
}
