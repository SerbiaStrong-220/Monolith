namespace Content.Server._SS220.Power.Components;

[RegisterComponent]
public sealed partial class PressurePowerGeneratorComponent : Component
{
    [DataField]
    public float MinimumPressure = 75f;

    [ViewVariables]
    public bool Running;
}
