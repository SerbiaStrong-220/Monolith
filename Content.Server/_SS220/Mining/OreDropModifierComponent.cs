namespace Content.Server._SS220.Mining;

[RegisterComponent]
public sealed partial class OreDropModifierComponent : Component
{
    [DataField(required: true)]
    public float Modifier = 1;
}
