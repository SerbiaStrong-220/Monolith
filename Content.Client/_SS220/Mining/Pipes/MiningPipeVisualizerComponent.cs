namespace Content.Client._SS220.Mining.Pipes;

[RegisterComponent]
public sealed partial class MiningPipeVisualizerComponent : Component
{
    [DataField]
    public string IdlePrefix = "idle_";

    [DataField]
    public string FlowPrefix = "flow_";
}
