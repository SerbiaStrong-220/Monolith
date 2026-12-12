namespace Content.Client._SS220.Stances;

[RegisterComponent]
public sealed partial class LocomotionStanceVisualsComponent : Component
{
    [DataField]
    public string Layer = "body";

    public string? CurrentState;
}
