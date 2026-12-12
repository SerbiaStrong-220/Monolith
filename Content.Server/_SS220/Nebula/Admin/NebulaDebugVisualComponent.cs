namespace Content.Server._SS220.Nebula.Admin;

/// <summary>
/// Temporary debug marker for SS220 nebula visualization.
/// </summary>
[RegisterComponent]
public sealed partial class NebulaDebugVisualComponent : Component
{
    [ViewVariables]
    public int NebulaIndex = -1;

    [ViewVariables]
    public string Kind = string.Empty;
}
