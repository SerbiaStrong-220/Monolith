namespace Content.Shared.NodeContainer.NodeGroups;

public enum NodeGroupID : byte
{
    Default,
    HVPower,
    MVPower,
    Apc,
    AMEngine,
    Pipe,
    WireNet,

    /// <summary>
    /// Group used by the TEG.
    /// </summary>
    /// <seealso cref="Content.Server.Power.Generation.Teg.TegSystem"/>
    /// <seealso cref="Content.Server.Power.Generation.Teg.TegNodeGroup"/>
    Teg,

    // SS220-begin
    /// <summary>
    /// Ship mining material pipes (ore duct under machines).
    /// </summary>
    SS220MiningPipe,

    /// <summary>
    /// Gas pipes with armored fittings, isolated from ordinary atmospheric plumbing.
    /// </summary>
    SS220ArmoredGasPipe,
    // SS220-end
}
