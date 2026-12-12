namespace Content.Client._SS220.Virology.Intelligent;

[RegisterComponent]
public sealed partial class RotOrganAnimationComponent : Component
{
    public string DesiredState = "dormant";
    public bool Complete;
}
