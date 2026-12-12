// (c) SS220 Team - MPL-2.0
// Authors: DarkBanOne

using Robust.Shared.Serialization;

namespace Content.Shared._SS220.Research.Visuals;


[Serializable, NetSerializable]
public enum DataFarmVisuals : byte
{
    State
}

[Serializable, NetSerializable]
public enum DataFarmVisualLayers : byte
{
    State,
    Light
}

[Serializable, NetSerializable]
public enum DataFarmState : byte
{
    Off,
    Process,
    Normal,
    Warning,
    Destruct
}
